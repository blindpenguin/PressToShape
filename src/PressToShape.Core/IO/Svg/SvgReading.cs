using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml.Linq;
using PressToShape.Core.Documents;
using PressToShape.Core.Geometry;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.IO.Svg;

/// <summary>Where an element is read: the transform into the document, the style above it, and how deep it is.</summary>
internal readonly record struct SvgScope(SvgMatrix Matrix, SvgStyle Style, double ViewWidth, double ViewHeight, int Depth);

/// <summary>One run of reading a document.</summary>
internal sealed partial class SvgReading
{
    public const string SvgNamespace = "http://www.w3.org/2000/svg";
    private const string InkscapeNamespace = "http://www.inkscape.org/namespaces/inkscape";
    private const string SodipodiNamespace = "http://sodipodi.sourceforge.net/DTD/sodipodi-0.0.dtd";
    private const string XlinkNamespace = "http://www.w3.org/1999/xlink";

    private static readonly string[] MarkerProperties = ["marker", "marker-start", "marker-mid", "marker-end"];

    private readonly SvgImportOptions _options;
    private readonly XElement _root;
    private readonly SvgStyleSheet _sheet = new();
    private readonly Dictionary<string, XElement> _ids = new(StringComparer.Ordinal);
    private readonly Dictionary<SvgNoteType, (int Count, List<string> Details)> _notes = [];

    // The elements that are being read through a reference, so that one cannot hold itself.
    private readonly HashSet<XElement> _open = [];

    private int _objects;
    private int _nodes;
    private int _visits;

    public SvgReading(SvgImportOptions options, XElement root)
    {
        _options = options;
        _root = root;
        foreach (var element in root.DescendantsAndSelf())
        {
            if (element.Attribute("id")?.Value is { } id)
            {
                _ids.TryAdd(id, element);
            }

            if (element.Name.LocalName == "style")
            {
                _sheet.Add(element.Value);
            }
        }
    }

    public SvgImportResult Read()
    {
        try
        {
            return ReadRoot();
        }
        catch (SvgLimitException ex)
        {
            return SvgImportResult.Failure(ex.Error);
        }
    }

    private SvgImportResult ReadRoot()
    {
        var declared = SvgStyle.Empty.Child(_sheet.Declared(_root));
        var viewBox = ViewBox(_root);
        var width = SvgLength.Parse(Value(_root, "width"), viewBox?.Width ?? 0);
        var height = SvgLength.Parse(Value(_root, "height"), viewBox?.Height ?? 0);
        width = width > 0 ? width : null;
        height = height > 0 ? height : null;
        var hasPage = viewBox is not null || (width is not null && height is not null);
        var pageWidth = width ?? (viewBox is { } w ? height is { } h ? h * w.Width / w.Height : w.Width : 0);
        var pageHeight = height ?? (viewBox is { } v ? width is { } x ? x * v.Height / v.Width : v.Height : 0);
        if (hasPage && (pageWidth > _options.MaxPageSide || pageHeight > _options.MaxPageSide))
        {
            return SvgImportResult.Failure(SvgImportError.PageTooLarge);
        }

        var matrix = viewBox is { } box ? Fit(box, 0, 0, pageWidth, pageHeight, Value(_root, "preserveAspectRatio")) : SvgMatrix.Identity;
        var scope = new SvgScope(matrix, declared, viewBox?.Width ?? pageWidth, viewBox?.Height ?? pageHeight, 0);

        var layers = new List<Layer>();
        var loose = new List<Shape>();
        foreach (var element in _root.Elements())
        {
            if (IsLayer(element))
            {
                AddLoose(layers, loose);
                layers.Add(ReadLayer(element, scope));
            }
            else
            {
                loose.AddRange(ReadElement(element, scope));
            }
        }

        AddLoose(layers, loose);
        if (_sheet.Ignored > 0)
        {
            Note(SvgNoteType.StyleRule, count: _sheet.Ignored);
        }

        var page = hasPage ? new Bounds(0, 0, pageWidth, pageHeight) : Around(layers);
        if (page.Width > _options.MaxPageSide || page.Height > _options.MaxPageSide)
        {
            return SvgImportResult.Failure(SvgImportError.PageTooLarge);
        }

        var notes = _notes.OrderBy(pair => pair.Key)
            .Select(pair => new SvgNote(pair.Key, pair.Value.Count, [.. pair.Value.Details.Distinct().Take(20)]))
            .ToImmutableArray();
        return new SvgImportResult(page, [.. layers], notes, null);
    }

    private void AddLoose(List<Layer> layers, List<Shape> loose)
    {
        if (loose.Count > 0)
        {
            layers.Add(new Layer { Name = _options.LayerName, Shapes = [.. loose] });
            loose.Clear();
        }
    }

    private static bool IsLayer(XElement element) =>
        element.Name.LocalName == "g" && element.Attribute(XName.Get("groupmode", InkscapeNamespace))?.Value == "layer";

    private Layer ReadLayer(XElement element, SvgScope scope)
    {
        var declared = _sheet.Declared(element);
        var style = scope.Style.Child(declared);
        var inner = scope with { Style = style, Matrix = scope.Matrix.Times(SvgMatrix.Parse(Value(element, "transform"))), Depth = 1 };
        var shapes = element.Elements().SelectMany(child => ReadElement(child, inner)).ToList();

        // A clip or mask of a whole layer goes to its content, which is then one group.
        if (shapes.Count > 0 && (style["clip-path"] is not null || style["mask"] is not null))
        {
            var group = Count(new GroupShape { Children = [.. shapes] });
            shapes = [Masked(group, element, style, inner)];
        }

        return new Layer
        {
            Name = element.Attribute(XName.Get("label", InkscapeNamespace))?.Value ?? Value(element, "id") ?? _options.LayerName,
            IsVisible = style["display"] != "none",
            IsLocked = element.Attribute(XName.Get("insensitive", SodipodiNamespace))?.Value == "true",
            Opacity = Alpha(style["opacity"]),
            Shapes = [.. shapes],
        };
    }

    /// <summary>The shapes of an element: none, or one.</summary>
    private IEnumerable<Shape> ReadElement(XElement element, SvgScope scope)
    {
        if (element.Name.NamespaceName is not ("" or SvgNamespace))
        {
            return [];
        }

        // Every visit counts, so that references that multiply each other end.
        if (++_visits > SvgImport.MaxObjects * 4)
        {
            throw new SvgLimitException(SvgImportError.TooManyObjects);
        }

        if (scope.Depth >= SvgImport.MaxDepth)
        {
            throw new SvgLimitException(SvgImportError.TooDeep);
        }

        var type = element.Name.LocalName;
        if (type is "defs" or "symbol" or "clipPath" or "mask" or "marker" or "linearGradient" or "radialGradient" or "pattern" or "filter"
            or "style" or "title" or "desc" or "metadata")
        {
            return [];
        }

        var style = scope.Style.Child(_sheet.Declared(element));
        var inner = new SvgScope(
            scope.Matrix.Times(SvgMatrix.Parse(Value(element, "transform"))), style, scope.ViewWidth, scope.ViewHeight, scope.Depth + 1);
        if (!inner.Matrix.IsFinite)
        {
            Note(SvgNoteType.DamagedElement);
            return [];
        }

        Shape? shape;
        try
        {
            shape = type switch
            {
                "g" when WrappedPicture(element) is { } wrapped => Unwrapped(wrapped, inner),
                "g" or "a" => Group(element.Elements(), element, inner),
                "switch" => Group(Chosen(element), element, inner),
                "svg" => Viewport(element, element, inner),
                "use" => Use(element, inner),
                "rect" => Rectangle(element, inner),
                "circle" or "ellipse" => Ellipse(element, inner),
                "line" or "polyline" or "polygon" or "path" => Path(element, inner),
                "text" => Text(element, inner),
                "image" => Image(element, inner),
                _ => Unsupported(type),
            };
        }
        catch (ArgumentException)
        {
            // A number outside what a shape can hold.
            Note(SvgNoteType.DamagedElement);
            return [];
        }

        if (shape is null)
        {
            return [];
        }

        if (style["filter"] is { } filter && filter != "none")
        {
            Note(SvgNoteType.Filter);
        }

        if (shape is not GroupShape && MarkerProperties.Any(name => style[name] is { } marker && marker != "none"))
        {
            Note(SvgNoteType.Marker);
        }

        shape = Masked(shape, element, style, inner);
        var hidden = style["display"] == "none" || (shape is not GroupShape && style["visibility"] is "hidden" or "collapse");
        return [hidden ? shape with { IsVisible = false } : shape];
    }

    private Shape? Unsupported(string type)
    {
        Note(SvgNoteType.UnsupportedElement, type);
        return null;
    }

    private GroupShape? Group(IEnumerable<XElement> elements, XElement element, SvgScope scope)
    {
        var children = elements.SelectMany(child => ReadElement(child, scope)).ToImmutableArray();
        if (children.IsEmpty)
        {
            return null;
        }

        var group = new GroupShape { Children = children, Name = element.Attribute(XName.Get("label", InkscapeNamespace))?.Value ?? string.Empty };
        var opacity = Alpha(scope.Style["opacity"]);
        return Count(opacity < 1 ? group with { Appearance = group.Appearance with { Opacity = opacity } } : group);
    }

    // A switch shows the first of its children whose demands are met. No extension is supported.
    private static IEnumerable<XElement> Chosen(XElement element) =>
        element.Elements().Where(child => child.Attribute("requiredExtensions") is null).Take(1);

    private Shape? Viewport(XElement element, XElement sized, SvgScope scope)
    {
        var x = Length(element, "x", scope.ViewWidth);
        var y = Length(element, "y", scope.ViewHeight);
        var width = SvgLength.Parse(Value(sized, "width") ?? "100%", scope.ViewWidth) ?? scope.ViewWidth;
        var height = SvgLength.Parse(Value(sized, "height") ?? "100%", scope.ViewHeight) ?? scope.ViewHeight;
        var viewBox = ViewBox(element);
        var matrix = scope.Matrix.Times(viewBox is { } box
            ? Fit(box, x, y, width, height, Value(element, "preserveAspectRatio"))
            : SvgMatrix.Translate(x, y));
        var inner = scope with { Matrix = matrix, ViewWidth = viewBox?.Width ?? width, ViewHeight = viewBox?.Height ?? height };

        // A viewport around one picture is how a cropped picture is written.
        if (viewBox is { } view && SinglePicture(element) is { } picture)
        {
            return Cropped(picture, view, x, y, width, height, Value(element, "preserveAspectRatio"), scope);
        }

        return Group(element.Elements(), element, inner);
    }

    // Our export writes a picture as a group around a viewport around it. That is one object again.
    private XElement? WrappedPicture(XElement group)
    {
        var children = group.Elements().Take(2).ToList();
        return group.Attribute(XName.Get("label", InkscapeNamespace)) is null && children is [{ Name.LocalName: "svg" } viewport]
            && viewport.Attribute("viewBox") is not null && SinglePicture(viewport) is not null
                ? viewport
                : null;
    }

    private Shape? Unwrapped(XElement viewport, SvgScope scope) =>
        ReadElement(viewport, scope).FirstOrDefault() is { } shape
            ? shape with { Appearance = shape.Appearance with { Opacity = shape.Appearance.Opacity * Alpha(scope.Style["opacity"]) } }
            : null;

    private Shape? Use(XElement element, SvgScope scope)
    {
        if (Referenced(Href(element)) is not { } target)
        {
            Note(SvgNoteType.DamagedElement);
            return null;
        }

        if (!_open.Add(target))
        {
            Note(SvgNoteType.DamagedElement);
            return null;
        }

        try
        {
            var moved = scope with { Matrix = scope.Matrix.Times(SvgMatrix.Translate(Length(element, "x", scope.ViewWidth), Length(element, "y", scope.ViewHeight))) };
            if (target.Name.LocalName is "symbol" or "svg")
            {
                // The size comes from the use element, else from what it shows.
                var sized = new XElement("size");
                sized.SetAttributeValue("width", Value(element, "width") ?? Value(target, "width"));
                sized.SetAttributeValue("height", Value(element, "height") ?? Value(target, "height"));
                return Viewport(target, sized, moved with { Style = scope.Style.Child(_sheet.Declared(target)) });
            }

            var shapes = ReadElement(target, moved).ToList();
            return shapes.Count == 0 ? null : shapes[0];
        }
        finally
        {
            _open.Remove(target);
        }
    }

    private T Count<T>(T shape)
        where T : Shape
    {
        if (++_objects > SvgImport.MaxObjects)
        {
            throw new SvgLimitException(SvgImportError.TooManyObjects);
        }

        return shape;
    }

    private void CountNodes(int nodes)
    {
        _nodes += nodes;
        if (_nodes > SvgImport.MaxNodes)
        {
            throw new SvgLimitException(SvgImportError.TooManyNodes);
        }
    }

    private void Note(SvgNoteType type, string? detail = null, int count = 1)
    {
        var (total, details) = _notes.TryGetValue(type, out var entry) ? entry : (0, []);
        if (detail is not null && details.Count < 100)
        {
            details.Add(detail);
        }

        _notes[type] = (total + count, details);
    }

    private XElement? Referenced(string? reference) =>
        reference?.Trim() is ['#', .. var id] && _ids.TryGetValue(id, out var element) ? element : null;

    // The element a "url(#id)" value points to.
    private XElement? ByUrl(string? value)
    {
        if (value is null || !value.StartsWith("url(", StringComparison.Ordinal) || value.IndexOf(')', StringComparison.Ordinal) is var end && end < 0)
        {
            return null;
        }

        return Referenced(value[4..end].Trim(' ', '"', '\''));
    }

    private static string? Href(XElement element) => element.Attribute("href")?.Value ?? element.Attribute(XName.Get("href", XlinkNamespace))?.Value;

    private static string? Value(XElement element, string name) => element.Attribute(name)?.Value;

    private static double Length(XElement element, string name, double percentOf, double fallback = 0) =>
        SvgLength.Parse(Value(element, name), percentOf) ?? fallback;

    private static double Alpha(string? value) =>
        SvgLength.Parse(value, percentOf: 1) is { } number ? Math.Clamp(number, 0, 1) : 1;

    private static Bounds? ViewBox(XElement element)
    {
        var scanner = new SvgScanner(Value(element, "viewBox") ?? string.Empty);
        Span<double> n = stackalloc double[4];
        return scanner.TryNumbers(n) && n[2] > 0 && n[3] > 0 ? new Bounds(n[0], n[1], n[2], n[3]) : null;
    }

    // The transform from the units of a view box into a viewport.
    private static SvgMatrix Fit(Bounds box, double x, double y, double width, double height, string? preserve)
    {
        var scaleX = width / box.Width;
        var scaleY = height / box.Height;
        var words = (preserve ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries).SkipWhile(word => word == "defer").ToArray();
        var align = words.Length > 0 ? words[0] : "xMidYMid";
        if (align != "none")
        {
            scaleX = scaleY = words.Length > 1 && words[1] == "slice" ? Math.Max(scaleX, scaleY) : Math.Min(scaleX, scaleY);
        }

        var spareX = width - box.Width * scaleX;
        var spareY = height - box.Height * scaleY;
        var atX = align.Contains("xMin", StringComparison.Ordinal) ? 0 : align.Contains("xMax", StringComparison.Ordinal) ? spareX : spareX / 2;
        var atY = align.Contains("YMin", StringComparison.Ordinal) ? 0 : align.Contains("YMax", StringComparison.Ordinal) ? spareY : spareY / 2;
        return new SvgMatrix(scaleX, 0, 0, scaleY, x + atX - box.X * scaleX, y + atY - box.Y * scaleY);
    }

    private static Bounds Around(List<Layer> layers)
    {
        var boxes = layers.SelectMany(layer => layer.Shapes).Select(shape => shape.RotatedBounds).ToList();
        if (boxes.Count == 0)
        {
            return new Bounds(0, 0, 1, 1);
        }

        var left = boxes.Min(box => box.X);
        var top = boxes.Min(box => box.Y);
        return new Bounds(left, top, Math.Max(1, boxes.Max(box => box.X + box.Width) - left), Math.Max(1, boxes.Max(box => box.Y + box.Height) - top));
    }

    private sealed class SvgLimitException(SvgImportError error) : Exception
    {
        public SvgImportError Error { get; } = error;
    }
}
