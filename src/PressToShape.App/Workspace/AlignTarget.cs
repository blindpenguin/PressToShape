namespace PressToShape.App.Workspace;

/// <summary>What the Align commands line the objects up to.</summary>
internal enum AlignTarget
{
    /// <summary>The box around the selected objects. Needs two or more objects.</summary>
    Selection,

    /// <summary>The artboard.</summary>
    Artboard,

    /// <summary>The object that was selected first. It stays in place. Needs two or more objects.</summary>
    FirstSelected,

    /// <summary>The object that was selected last. It stays in place. Needs two or more objects.</summary>
    LastSelected,

    /// <summary>The object with the largest visible bounds (area), the lowest in the stack on a tie. It stays in place. Needs two or more objects.</summary>
    Largest,

    /// <summary>The object with the smallest visible bounds (area), the lowest in the stack on a tie. It stays in place. Needs two or more objects.</summary>
    Smallest,
}
