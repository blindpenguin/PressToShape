using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace PressToShape.Core.IO.Svg;

/// <summary>The values of the style properties that hold for one element.</summary>
internal sealed class SvgStyle
{
    // The properties a child takes over from its parent. The others hold for their own element only.
    private static readonly HashSet<string> Inherited = new(StringComparer.Ordinal)
    {
        "clip-rule", "color", "fill", "fill-opacity", "fill-rule", "font-family", "font-size", "font-style", "font-weight", "letter-spacing",
        "line-height", "marker", "marker-end", "marker-mid", "marker-start", "stroke", "stroke-dasharray", "stroke-linecap", "stroke-linejoin",
        "stroke-opacity", "stroke-width", "text-anchor", "visibility", "white-space",
    };

    private readonly Dictionary<string, string> _values;

    private SvgStyle(Dictionary<string, string> values) => _values = values;

    public static SvgStyle Empty { get; } = new([]);

    public string? this[string property] => _values.GetValueOrDefault(property);

    /// <summary>The style of an element below this one, from the declarations that apply to it.</summary>
    public SvgStyle Child(IReadOnlyDictionary<string, string> declared)
    {
        var values = _values.Where(pair => Inherited.Contains(pair.Key)).ToDictionary(StringComparer.Ordinal);
        foreach (var (property, value) in declared)
        {
            if (value != "inherit")
            {
                values[property] = value;
            }
            else if (_values.TryGetValue(property, out var parent))
            {
                values[property] = parent;
            }
        }

        return new SvgStyle(values);
    }
}

/// <summary>
/// The rules of the <c>&lt;style&gt;</c> elements, and what they, the presentation attributes and the <c>style</c> attribute declare for an element.
/// Selectors by type, class and id are understood, also in lists. Other selectors and at-rules are left out and counted.
/// </summary>
internal sealed class SvgStyleSheet
{
    private static readonly HashSet<string> Attributes = new(StringComparer.Ordinal)
    {
        "clip-path", "clip-rule", "color", "display", "fill", "fill-opacity", "fill-rule", "filter", "font-family", "font-size", "font-style",
        "font-weight", "letter-spacing", "marker-end", "marker-mid", "marker-start", "mask", "opacity", "stop-color", "stop-opacity", "stroke",
        "stroke-dasharray", "stroke-linecap", "stroke-linejoin", "stroke-opacity", "stroke-width", "text-anchor", "visibility",
    };

    private readonly List<Rule> _rules = [];

    /// <summary>How many rules were left out because they are not understood.</summary>
    public int Ignored { get; private set; }

    public void Add(string css)
    {
        ArgumentNullException.ThrowIfNull(css);

        var text = WithoutComments(css);
        var at = 0;
        while (at < text.Length)
        {
            var open = text.IndexOf('{', at);
            var semicolon = text.IndexOf(';', at);

            // An at-rule without a block, such as @import.
            if (text.AsSpan(at).TrimStart().StartsWith("@") && semicolon >= 0 && (open < 0 || semicolon < open))
            {
                Ignored++;
                at = semicolon + 1;
                continue;
            }

            if (open < 0)
            {
                break;
            }

            var close = EndOfBlock(text, open);
            var selectors = text[at..open].Trim();
            if (selectors.StartsWith('@'))
            {
                Ignored++;
            }
            else
            {
                var declarations = Declarations(text[(open + 1)..close]).ToList();
                foreach (var selector in selectors.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (Rule.Parse(selector, declarations) is { } rule)
                    {
                        _rules.Add(rule);
                    }
                    else
                    {
                        Ignored++;
                    }
                }
            }

            at = close + 1;
        }
    }

    /// <summary>What holds for the element: attributes, then rules by weight and order, then <c>style</c>, then what is marked important.</summary>
    public Dictionary<string, string> Declared(XElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var attribute in element.Attributes())
        {
            if (attribute.Name.NamespaceName.Length == 0 && Attributes.Contains(attribute.Name.LocalName))
            {
                values[attribute.Name.LocalName] = attribute.Value.Trim();
            }
        }

        var classes = element.Attribute("class")?.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries) ?? [];
        var id = element.Attribute("id")?.Value;
        var matching = _rules.Where(rule => rule.Matches(element.Name.LocalName, id, classes)).OrderBy(rule => rule.Weight).SelectMany(rule => rule.Declarations);
        var own = Declarations(element.Attribute("style")?.Value ?? string.Empty);
        var all = matching.Concat(own).ToList();
        foreach (var declaration in all.Where(d => !d.IsImportant).Concat(all.Where(d => d.IsImportant)))
        {
            values[declaration.Property] = declaration.Value;
        }

        return values;
    }

    private static IEnumerable<Declaration> Declarations(string block)
    {
        foreach (var part in block.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var colon = part.IndexOf(':', StringComparison.Ordinal);
            if (colon <= 0)
            {
                continue;
            }

            var value = part[(colon + 1)..].Trim();
            var important = value.EndsWith("!important", StringComparison.OrdinalIgnoreCase);
            if (important)
            {
                value = value[..^"!important".Length].Trim();
            }

            yield return new Declaration(part[..colon].Trim().ToLowerInvariant(), value, important);
        }
    }

    private static string WithoutComments(string css)
    {
        var result = new StringBuilder(css.Length);
        var at = 0;
        while (at < css.Length)
        {
            var open = css.IndexOf("/*", at, StringComparison.Ordinal);
            if (open < 0)
            {
                result.Append(css, at, css.Length - at);
                break;
            }

            result.Append(css, at, open - at).Append(' ');
            var close = css.IndexOf("*/", open + 2, StringComparison.Ordinal);
            at = close < 0 ? css.Length : close + 2;
        }

        return result.ToString();
    }

    // The closing brace of the block, or the end of the text if it is missing. Blocks of at-rules hold blocks of their own.
    private static int EndOfBlock(string text, int open)
    {
        var depth = 0;
        for (var i = open; i < text.Length; i++)
        {
            depth += text[i] switch { '{' => 1, '}' => -1, _ => 0 };
            if (depth == 0)
            {
                return i;
            }
        }

        return text.Length;
    }

    private readonly record struct Declaration(string Property, string Value, bool IsImportant);

    private sealed record Rule(string? Type, string? Id, string[] Classes, int Weight, List<Declaration> Declarations)
    {
        public bool Matches(string type, string? id, string[] classes) =>
            (Type is null || Type == type) && (Id is null || Id == id) && Classes.All(classes.Contains);

        public static Rule? Parse(string selector, List<Declaration> declarations)
        {
            // A blank, a combinator, a pseudo class or an attribute test: not understood.
            if (selector.Any(c => !(char.IsLetterOrDigit(c) || c is '-' or '_' or '.' or '#' or '*')))
            {
                return null;
            }

            var names = selector.Split(['.', '#']);
            var type = names[0] is "" or "*" ? null : names[0];
            string? id = null;
            var classes = new List<string>();
            var at = names[0].Length;
            foreach (var name in names.Skip(1))
            {
                if (name.Length == 0)
                {
                    return null;
                }

                if (selector[at] == '#')
                {
                    id = name;
                }
                else
                {
                    classes.Add(name);
                }

                at += name.Length + 1;
            }

            var weight = (id is null ? 0 : 10_000) + classes.Count * 100 + (type is null ? 0 : 1);
            return new Rule(type, id, [.. classes], weight, declarations);
        }
    }
}
