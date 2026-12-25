using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using PressToShape.Core.Generators;
using PressToShape.Core.PathOperations;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

public static partial class GeneratorOperations
{
    /// <summary>
    /// Replaces a generator with a normal group of ordinary shapes that look like its copies: one shape for each copy, or a group for a copy of
    /// several shapes. The group keeps the id, name and flags of the generator. A group has no opacity, so the opacity of the generator is
    /// multiplied into each shape. Without a copy the failure is <see cref="PathOperationFailure.Empty"/>.
    /// </summary>
    public static PathOperationResult Expand(Document document, Guid generatorId, Func<Guid> newId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(newId);
        return ContainerOperations.Expand(document, generatorId, Type, newId, (generator, ordinary) =>
        {
            var copies = ImmutableArray.CreateBuilder<Shape>();
            foreach (var copy in GeneratorCopies.Complete(generator, cancellationToken).Copies)
            {
                var shapes = copy.Select(ordinary).ToImmutableArray();
                if (shapes.Length > 0)
                {
                    copies.Add(shapes.Length == 1 ? shapes[0] : new GroupShape { Id = newId(), Children = shapes });
                }
            }

            return copies.ToImmutable();
        });
    }

    /// <summary>Replaces a generator with its sources, unchanged, at the same place.</summary>
    public static PathOperationResult Release(Document document, Guid generatorId)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ContainerOperations.Release(document, generatorId, Type);
    }
}
