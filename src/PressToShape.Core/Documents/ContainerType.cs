using System;
using PressToShape.Core.Shapes;

namespace PressToShape.Core.Documents;

/// <summary>What tells one type of container object apart for <see cref="ContainerOperations"/>.</summary>
/// <param name="Matches">Whether a group is a container of this type.</param>
/// <param name="SourcesProblem">Why the children of a group cannot be the sources of such a container, or <c>null</c>.</param>
internal sealed record ContainerType(Func<GroupShape, bool> Matches, Func<GroupShape, string?> SourcesProblem);
