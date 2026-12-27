using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>The registration that opens drawings with this app on a double-click, for the current user only.</summary>
internal interface IFileAssociation
{
    bool IsRegistered { get; }

    /// <summary>Registers this program. On failure nothing is left half done and the result is <c>false</c>.</summary>
    Task<bool> RegisterAsync();

    /// <summary>Removes what was registered. Returns whether that worked.</summary>
    Task<bool> UnregisterAsync();

    /// <summary>Registers again if the app is registered for another place or file name than the running one.</summary>
    Task RefreshAsync();
}
