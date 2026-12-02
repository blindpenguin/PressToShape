using System.Collections.Generic;
using PressToShape.Core.Documents;

namespace PressToShape.Core.Shapes;

/// <summary>
/// What a live shape (see <see cref="GroupShape.IsLive"/>) looks like: the outline made from its visible children, or the reason
/// there is none. Made by <see cref="LiveShapeGeometry"/>. Immutable.
/// </summary>
public sealed class LiveResult
{
    private LiveResult(IReadOnlyList<DocumentSubPath> subPaths, PathShape? path, PathOperationFailure? failure)
    {
        SubPaths = subPaths;
        Path = path;
        Failure = failure;
    }

    /// <summary>The closed sub-paths of the result in document coordinates. Empty if there is no result.</summary>
    public IReadOnlyList<DocumentSubPath> SubPaths { get; }

    /// <summary>
    /// The result as one path with the even-odd fill rule, no rotation, and the id, name, flags and appearance of the live shape, or
    /// <c>null</c> if there is no result.
    /// </summary>
    public PathShape? Path { get; }

    /// <summary>
    /// <see cref="PathOperationFailure.Empty"/> if the children cover no area, <see cref="PathOperationFailure.Invalid"/> if the result could
    /// not be computed (a number is not finite or the engine failed), or <c>null</c> if there is a result.
    /// </summary>
    public PathOperationFailure? Failure { get; }

    internal static LiveResult Success(IReadOnlyList<DocumentSubPath> subPaths, PathShape path) => new(subPaths, path, null);

    internal static LiveResult Failed(PathOperationFailure failure) => new([], null, failure);
}
