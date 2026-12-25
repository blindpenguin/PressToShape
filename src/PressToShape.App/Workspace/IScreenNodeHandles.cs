namespace PressToShape.App.Workspace;

/// <summary>A node on the screen with the handles that are shown for it.</summary>
internal interface IScreenNodeHandles
{
    double X { get; }

    double Y { get; }

    double? InX { get; }

    double? InY { get; }

    double? OutX { get; }

    double? OutY { get; }

    bool HasIn { get; }

    bool HasOut { get; }
}
