using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>Gives every object of a document a number that tells it apart from the others of its type.</summary>
public static class ObjectNumbering
{
    /// <summary>
    /// Numbers <paramref name="after"/>, the document that follows <paramref name="before"/>. An object of <paramref name="before"/> keeps its
    /// number as long as its type stays. Any other object keeps the number it has, unless another object of its type has it. An object
    /// without a number gets the highest of its type plus one, bottom first. Returns <paramref name="after"/> itself if nothing changes.
    /// </summary>
    public static Document Apply(Document? before, Document after)
    {
        ArgumentNullException.ThrowIfNull(after);
        if (before is not null && before.Layers == after.Layers)
        {
            return after;
        }

        var known = new Dictionary<Guid, (ObjectType Type, int Number)>();
        foreach (var shape in before?.Layers.SelectMany(layer => All(layer.Shapes)) ?? [])
        {
            known[shape.Id] = (ObjectTypes.Of(shape), shape.Number);
        }

        var shapes = after.Layers.SelectMany(layer => All(layer.Shapes)).ToList();
        var types = shapes.Select(ObjectTypes.Of).ToList();
        var numbers = new int[shapes.Count];
        var taken = new HashSet<(ObjectType, int)>();

        // The objects that were there before come first, so that a new object never takes a number from one of them.
        var isKept = new bool[shapes.Count];
        for (var i = 0; i < shapes.Count; i++)
        {
            if (known.TryGetValue(shapes[i].Id, out var old) && (old.Type != types[i] || old.Number > 0))
            {
                isKept[i] = true;
                numbers[i] = old.Type == types[i] ? old.Number : 0;
                taken.Add((types[i], numbers[i]));
            }
        }

        for (var i = 0; i < shapes.Count; i++)
        {
            if (!isKept[i] && shapes[i].Number > 0 && taken.Add((types[i], shapes[i].Number)))
            {
                numbers[i] = shapes[i].Number;
            }
        }

        var highest = new Dictionary<ObjectType, int>();
        for (var i = 0; i < shapes.Count; i++)
        {
            highest[types[i]] = Math.Max(highest.GetValueOrDefault(types[i]), numbers[i]);
        }

        var changed = false;
        for (var i = 0; i < shapes.Count; i++)
        {
            if (numbers[i] == 0)
            {
                numbers[i] = ++highest[types[i]];
            }

            changed |= numbers[i] != shapes[i].Number;
        }

        if (!changed)
        {
            return after;
        }

        var next = 0;
        return after with { Layers = [.. after.Layers.Select(layer => layer with { Shapes = Renumbered(layer.Shapes, numbers, ref next) })] };
    }

    // Every shape, a group before its children.
    private static IEnumerable<Shape> All(ImmutableArray<Shape> shapes)
    {
        foreach (var shape in shapes)
        {
            yield return shape;
            if (shape is GroupShape group)
            {
                foreach (var child in All(group.Children))
                {
                    yield return child;
                }
            }
        }
    }

    // The same shapes in the order of All, each with its number. Unchanged shapes stay the same instances.
    private static ImmutableArray<Shape> Renumbered(ImmutableArray<Shape> shapes, int[] numbers, ref int next)
    {
        var result = shapes.ToBuilder();
        var changed = false;
        for (var i = 0; i < shapes.Length; i++)
        {
            var shape = shapes[i];
            var number = numbers[next++];
            var renumbered = shape.Number == number ? shape : shape with { Number = number };
            if (renumbered is GroupShape group)
            {
                var children = Renumbered(group.Children, numbers, ref next);
                if (children != group.Children)
                {
                    renumbered = group with { Children = children };
                }
            }

            result[i] = renumbered;
            changed |= !ReferenceEquals(renumbered, shape);
        }

        return changed ? result.ToImmutable() : shapes;
    }
}
