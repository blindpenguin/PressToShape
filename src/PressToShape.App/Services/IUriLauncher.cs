using System;
using System.Threading.Tasks;

namespace PressToShape.App.Services;

/// <summary>Opens an address in the system's browser.</summary>
internal interface IUriLauncher
{
    /// <summary>Returns <c>false</c> when the system could not open the address. It does not throw.</summary>
    Task<bool> OpenAsync(Uri uri);
}
