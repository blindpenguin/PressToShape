using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Generators;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>
/// The commands on generators (see <see cref="GroupShape.Generator"/>). Every method checks the shapes first and returns a failure without
/// changing anything if they cannot be used. The result is a new document, the input is never changed.
/// </summary>
public static partial class GeneratorOperations
{
    // The distance between two copies of a new generator, as a factor of the largest source, so that copies do not overlap.
    private const double DefaultSpacing = 1.2;

    private static readonly ContainerType Type = new(group => group.Generator is not null, DocumentValidation.GeneratorSourcesProblem);

    /// <summary>
    /// Replaces the shapes with one generator that has them as its sources, lowest first, at the place of the lowest one. It is a 3 by 3 grid
    /// without variation around the middle of the shapes. The shapes must be visible and not locked, none may be a generator or hold one, or
    /// be inside a live shape or a generator.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="ids">The ids of the sources, at least one.</param>
    /// <param name="newId">The id of the generator.</param>
    /// <param name="seed">The seed of its random values.</param>
    public static PathOperationResult Make(Document document, IReadOnlyList<Guid> ids, Guid newId, int seed)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        if (ContainerOperations.Sources(document, ids) is not { } sources)
        {
            return ContainerOperations.Invalid();
        }

        var shapes = ContainerOperations.AsChildren(sources);
        var boxes = shapes.Select(shape => shape.RotatedBounds).ToList();
        var spacingX = Spacing(boxes.Max(box => box.Width));
        var spacingY = Spacing(boxes.Max(box => box.Height));
        var settings = new GeneratorSettings
        {
            OriginX = (boxes.Min(box => box.X) + boxes.Max(box => box.X + box.Width)) / 2,
            OriginY = (boxes.Min(box => box.Y) + boxes.Max(box => box.Y + box.Height)) / 2,
            SpacingX = spacingX,
            SpacingY = spacingY,
            Seed = seed,
        };
        var generator = new GroupShape { Id = newId, Children = shapes, Generator = settings };
        return DocumentValidation.GeneratorSourcesProblem(generator) is null
            ? ContainerOperations.Make(document, sources, generator)
            : ContainerOperations.Invalid();
    }

    /// <summary>Moves shapes into a generator as its top sources, in their stacking order. The shapes follow the rules of <see cref="Make"/>.</summary>
    public static PathOperationResult Add(Document document, Guid generatorId, IReadOnlyList<Guid> ids)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(ids);
        return ContainerOperations.Add(document, generatorId, ids, Type);
    }

    /// <summary>Takes a source out of its generator. It goes directly above the generator. With the last source the generator goes.</summary>
    public static PathOperationResult Remove(Document document, Guid sourceId)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ContainerOperations.Remove(document, sourceId, Type);
    }

    /// <summary>Gives a generator new settings. The same settings give the same document.</summary>
    public static PathOperationResult SetSettings(Document document, Guid generatorId, GeneratorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(settings);
        return ContainerOperations.Change(
            document, generatorId, Type, generator => generator.Generator == settings ? generator : generator with { Generator = settings });
    }

    /// <summary>Gives a generator another seed.</summary>
    public static PathOperationResult Shuffle(Document document, Guid generatorId, int seed)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ContainerOperations.Find(document, generatorId, Type) is { Shape: GroupShape { Generator: { } settings } }
            ? SetSettings(document, generatorId, settings with { Seed = seed })
            : ContainerOperations.Invalid();
    }

    private static double Spacing(double size) => size > 0 ? Math.Min(size * DefaultSpacing, GeneratorSettings.MaxLength) : 100;
}
