using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.Services;
using Xunit;

namespace PressToShape.App.Tests;

public class LinuxFileAssociationTests
{
    private sealed class FakeUserFiles : IUserFiles
    {
        public Dictionary<string, byte[]> Files { get; } = new();

        public string? FailsOn { get; set; }

        public int WriteCount { get; private set; }

        public bool Exists(string path) => Files.ContainsKey(path);

        public byte[] Read(string path) => Files[path];

        public void Write(string path, byte[] bytes)
        {
            if (FailsOn is { } failing && path.EndsWith(failing, System.StringComparison.Ordinal))
            {
                throw new IOException("read only");
            }

            WriteCount++;
            Files[path] = bytes;
        }

        public void Delete(string path) => Files.Remove(path);
    }

    private sealed class FakeProcesses : IProcessRunner
    {
        public List<string> Started { get; } = [];

        public string? Missing { get; set; }

        public bool Run(string program, IReadOnlyList<string> arguments)
        {
            Started.Add(program);
            return program != Missing;
        }
    }

    private const string Launcher = "/data/applications/de.limeonfire.presstoshape.desktop";

    private readonly FakeUserFiles _files = new();
    private readonly FakeProcesses _processes = new();

    private LinuxFileAssociation Association(string program = "/opt/p2s/PressToShape.Desktop") => new(_files, _processes, "/data", program);

    private string Text(string path) => Encoding.UTF8.GetString(_files.Files[Path.Combine(path)]);

    [Fact]
    public async Task Register_WritesTheLauncherTheTypeAndTheIcons()
    {
        var association = Association();

        Assert.True(await association.RegisterAsync());

        Assert.True(association.IsRegistered);
        Assert.Equal(
            [
                Launcher,
                "/data/icons/hicolor/256x256/apps/presstoshape.png",
                "/data/icons/hicolor/256x256/mimetypes/application-x-presstoshape.png",
                "/data/mime/packages/de.limeonfire.presstoshape.xml",
            ],
            _files.Files.Keys.Order(System.StringComparer.Ordinal));
        Assert.Contains("\nExec=\"/opt/p2s/PressToShape.Desktop\" %F\n", Text(Launcher), System.StringComparison.Ordinal);
        Assert.Contains("\nMimeType=application/x-presstoshape;\n", Text(Launcher), System.StringComparison.Ordinal);
        Assert.Contains("*.p2s", Text("/data/mime/packages/de.limeonfire.presstoshape.xml"), System.StringComparison.Ordinal);
        Assert.Equal(["update-mime-database", "update-desktop-database"], _processes.Started);
    }

    [Theory]
    [InlineData("/a b/app", "Exec=\"/a b/app\" %F")]
    [InlineData("/a$b/app", "Exec=\"/a\\\\$b/app\" %F")]
    [InlineData("/a%b/app", "Exec=\"/a%%b/app\" %F")]
    public async Task Register_PathWithSpecialCharacters_IsQuoted(string program, string expected)
    {
        await Association(program).RegisterAsync();

        Assert.Contains(expected, Text(Launcher).Split('\n'));
    }

    [Theory]
    [InlineData("apps/presstoshape.png", null)]
    [InlineData(null, "update-mime-database")]
    public async Task Register_Fails_LeavesNothingBehind(string? failingFile, string? missingTool)
    {
        _files.FailsOn = failingFile;
        _processes.Missing = missingTool;

        Assert.False(await Association().RegisterAsync());

        Assert.Empty(_files.Files);
    }

    [Fact]
    public async Task Unregister_RemovesEverything()
    {
        var association = Association();
        await association.RegisterAsync();

        Assert.True(await association.UnregisterAsync());

        Assert.False(association.IsRegistered);
        Assert.Empty(_files.Files);
    }

    [Fact]
    public async Task Refresh_AnotherProgramPath_RegistersAgain()
    {
        await Association("/old/app").RegisterAsync();

        await Association("/new/app").RefreshAsync();

        Assert.Contains("Exec=\"/new/app\" %F", Text(Launcher).Split('\n'));
    }

    [Fact]
    public async Task Refresh_SamePathOrNotRegistered_WritesNothing()
    {
        await Association().RefreshAsync();
        Assert.Empty(_files.Files);
        await Association().RegisterAsync();
        var writes = _files.WriteCount;

        await Association().RefreshAsync();

        Assert.Equal(writes, _files.WriteCount);
    }

    [Theory]
    [InlineData("/x/data", "/x/data")]
    [InlineData(null, "/home/u/.local/share")]
    [InlineData("relative", "/home/u/.local/share")]
    public void DataFolder_FollowsXdgDataHome(string? value, string expected) =>
        Assert.Equal(expected, LinuxFileAssociation.DataFolder(_ => value, "/home/u"));

    private LinuxFileAssociation Svg() => new(_files, _processes, "/data", "/opt/p2s/PressToShape.Desktop", forSvg: true);

    private const string SvgLauncher = "/data/applications/de.limeonfire.presstoshape.svg.desktop";

    private const string AppIcon = "/data/icons/hicolor/256x256/apps/presstoshape.png";

    [Fact]
    public async Task RegisterSvg_WritesAHiddenLauncherForSvgAndNoType()
    {
        Assert.True(await Svg().RegisterAsync());

        Assert.Equal([SvgLauncher, AppIcon], _files.Files.Keys.Order(System.StringComparer.Ordinal));
        var text = Text(SvgLauncher);
        Assert.Contains("\nMimeType=image/svg+xml;image/svg+xml-compressed;\n", text, System.StringComparison.Ordinal);
        Assert.Contains("\nNoDisplay=true\n", text, System.StringComparison.Ordinal);
        Assert.Equal(["update-desktop-database"], _processes.Started);
    }

    [Fact]
    public async Task UnregisterOne_LeavesTheOtherWithItsIcon()
    {
        await Association().RegisterAsync();
        await Svg().RegisterAsync();

        await Svg().UnregisterAsync();

        Assert.True(Association().IsRegistered);
        Assert.False(Svg().IsRegistered);
        Assert.Contains(AppIcon, _files.Files.Keys);

        await Svg().RegisterAsync();
        await Association().UnregisterAsync();

        Assert.True(Svg().IsRegistered);
        Assert.Equal([SvgLauncher, AppIcon], _files.Files.Keys.Order(System.StringComparer.Ordinal));
    }
}
