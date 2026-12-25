using System;
using System.Collections.Generic;

namespace PressToShape.App.Workspace;

/// <summary>The names of the drawings in the gallery. They are unique without regard to case.</summary>
internal static class DrawingNames
{
    /// <summary><paramref name="wanted"/> if no drawing has it, otherwise with the next free number: "Logo 2", "Logo 3".</summary>
    public static string Unique(string wanted, IEnumerable<string> taken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(wanted);
        ArgumentNullException.ThrowIfNull(taken);

        var used = new HashSet<string>(taken, StringComparer.OrdinalIgnoreCase);
        var name = wanted.Trim();
        for (var number = 2; used.Contains(name); number++)
        {
            name = $"{wanted.Trim()} {number}";
        }

        return name;
    }
}
