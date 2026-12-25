using PressToShape.App.Localization;
using PressToShape.Core.IO;

namespace PressToShape.App.Workspace;

/// <summary>Why a project file cannot be opened, in the words of the user.</summary>
internal static class ProjectFileReasons
{
    public static string Of(ILocalizer localizer, ProjectFileError? error) => error switch
    {
        ProjectFileError.UnsupportedFormat => localizer.T("The file stores its pictures in an old format that is no longer supported."),
        ProjectFileError.NewerVersion => localizer.T("The file was made by a newer version of PressToShape."),
        ProjectFileError.TooLarge => localizer.T("The file is too large."),
        ProjectFileError.UnknownShapeType => localizer.T("The file contains a shape type that this version does not know."),
        ProjectFileError.InvalidValue => localizer.T("The file contains invalid data."),
        _ => localizer.T("This is not a PressToShape file."),
    };
}
