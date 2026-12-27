namespace PressToShape.Core.Shapes;

/// <summary>Where the node that <see cref="PathMerge"/> makes sits.</summary>
public enum MergeTargetType
{
    /// <summary>Where the node picked first is.</summary>
    First,

    /// <summary>At the average of the merged nodes.</summary>
    Middle,

    /// <summary>Where the node picked last is.</summary>
    Last,
}
