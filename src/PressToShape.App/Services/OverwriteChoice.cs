namespace PressToShape.App.Services;

/// <summary>The user's answer to the question what to do when the file to save to has changed.</summary>
internal enum OverwriteChoice
{
    /// <summary>Replace the file.</summary>
    Overwrite,

    /// <summary>Choose another file.</summary>
    SaveAs,

    /// <summary>Do not save.</summary>
    Cancel,
}
