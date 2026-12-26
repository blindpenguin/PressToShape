using System.IO;
using Microsoft.CodeAnalysis.CSharp;
using PressToShape.CodeIndex.Extraction;
using Xunit;

namespace PressToShape.CodeIndex.Tests;

public class SourcePathsTests
{
    private static string Of(params string[] parts)
    {
        var tree = CSharpSyntaxTree.ParseText("class C;", path: Path.Combine([TestCompilation.RepoRoot, .. parts]));
        return SourcePaths.Of(TestCompilation.Project(), tree, TestCompilation.RepoRoot);
    }

    [Fact]
    public void Of_FileOfTheRepository_IsRelativeToIt() =>
        Assert.Equal("src/App/Objects.cs", Of("src", "App", "Objects.cs"));

    // Where a package lies, seen from the repository, differs from machine to machine.
    [Fact]
    public void Of_FileOutsideTheRepository_KeepsOnlyItsName() =>
        Assert.Equal("generated/Program.cs", Of("..", ".nuget", "packages", "sdk", "Program.cs"));

    // The build puts such a file into another folder when the project was not built before.
    [Theory]
    [InlineData("Debug", "net10.0-android")]
    [InlineData("Debug", "net10.0-android", "designtime")]
    public void Of_FileMadeByTheBuild_KeepsOnlyItsName(params string[] folders) =>
        Assert.Equal("generated/Resource.cs", Of(["src", "App", "obj", .. folders, "Resource.cs"]));
}
