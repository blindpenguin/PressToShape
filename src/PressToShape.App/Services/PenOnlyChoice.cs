namespace PressToShape.App.Services;

/// <summary>The user's answer to the question whether only the pen shall draw.</summary>
internal enum PenOnlyChoice
{
    /// <summary>The question was closed without an answer.</summary>
    Dismissed,

    /// <summary>Only the pen draws.</summary>
    Yes,

    /// <summary>Fingers draw too.</summary>
    No,
}
