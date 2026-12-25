using System;

namespace PressToShape.App.Services;

/// <summary>The only web addresses the app opens. None is ever taken from a document or a settings file.</summary>
internal static class AppLinks
{
    public static Uri Manual { get; } = new("https://blindpenguin.github.io/PressToShape/");

    public static Uri Shortcuts { get; } = new("https://blindpenguin.github.io/PressToShape/shortcuts/");

    public static Uri Repository { get; } = new("https://github.com/blindpenguin/PressToShape");

    public static Uri ThirdPartyNotices { get; } = new("https://github.com/blindpenguin/PressToShape/blob/master/THIRD-PARTY-NOTICES.md");
}
