using System.Collections.Generic;

namespace PressToShape.App.Services;

/// <summary>Runs a tool of the system to its end.</summary>
internal interface IProcessRunner
{
    /// <summary>Returns whether the tool was found and ended with success.</summary>
    bool Run(string program, IReadOnlyList<string> arguments);
}
