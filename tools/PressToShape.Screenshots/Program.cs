using System;
using System.IO;
using PressToShape.Screenshots;

// Usage: dotnet run --project tools/PressToShape.Screenshots -- generate
if (args is not ["generate"])
{
    Console.Error.WriteLine("Usage: PressToShape.Screenshots generate");
    return 2;
}

var manual = ManualFolder.Find(Environment.CurrentDirectory) ?? ManualFolder.Find(AppContext.BaseDirectory);
if (manual is null)
{
    Console.Error.WriteLine("docs/manual was not found. Run the tool inside the repository.");
    return 1;
}

ScreenshotRenderer.Start();
try
{
    ShotRenderer.Generate(Shots.All, Path.Combine(manual, "samples"), Path.Combine(manual, "images"));
}
catch (InvalidDataException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}

Console.WriteLine($"Rendered {Shots.All.Count} images.");
return 0;
