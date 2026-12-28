using System;
using System.Collections.Immutable;
using PressToShape.Core.Documents;

namespace PressToShape.Core.Cutting;

/// <summary>A type of object that is not cut.</summary>
public enum CutSkippedType
{
    Text,
    Picture,
    LiveShape,
    Generator,
}

/// <summary>What a cut did.</summary>
/// <param name="Document">The new document, or the given one if nothing was cut.</param>
/// <param name="PieceIds">The objects that were cut and the new ones made from them.</param>
/// <param name="Skipped">The types of the objects the tool reached but does not cut, each once.</param>
/// <param name="IsFailed">Whether the cut could not be computed or would pass a limit. Nothing is changed then.</param>
public sealed record CutResult(Document Document, ImmutableArray<Guid> PieceIds, ImmutableArray<CutSkippedType> Skipped, bool IsFailed = false);
