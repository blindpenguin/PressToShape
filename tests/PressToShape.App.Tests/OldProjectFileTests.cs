using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Tablet;
using Xunit;

namespace PressToShape.App.Tests;

public class OldProjectFileTests
{
    private static byte[] Plain(int version) => Encoding.UTF8.GetBytes(
        "{\"format\":\"PressToShape\",\"version\":" + version + ",\"artboard\":{\"width\":10,\"height\":10},\"layers\":[" +
        "{\"id\":\"6f9619ff-8b86-d011-b42d-00cf4fc964ff\",\"name\":\"L\",\"visible\":true,\"locked\":false,\"shapes\":[]}]}");

    private static async Task<(TabletShellViewModel Shell, FakeDrawingLibrary Library, FakeMessageDialogs Messages, Guid Id)> OpenAsync(int version)
    {
        var library = new FakeDrawingLibrary();
        library.Add("Old", Plain(version));
        var messages = new FakeMessageDialogs();
        var shell = new TabletShellViewModel(
            new FakeShutdown(), FakeLocalizer.Create(), TestFileServices.Create() with { Messages = messages, DocumentExporter = new FakeThumbnails() }, new MessageDialogHost(), library);
        await shell.TryStartAsync();
        var item = shell.Gallery.Items.Single();
        await item.OpenCommand.ExecuteAsync(null);
        return (shell, library, messages, item.Id);
    }

    [Fact]
    public async Task Open_PlainDrawing_IsNotRewrittenBeforeAChange()
    {
        var (shell, library, _, id) = await OpenAsync(2);

        shell.FlushAutosave();
        Assert.Equal(Plain(2), library.Read(id));

        shell.State.Edit(Core.History.HistoryStepType.ImportImage, document => document.WithArtboardSize(20, 20));
        shell.FlushAutosave();
        Assert.Equal("PK"u8.ToArray(), library.Read(id).AsSpan(0, 2).ToArray());
    }

    [Fact]
    public async Task Open_PictureInTheJson_IsRefusedAndKept()
    {
        var (shell, library, _, id) = await OpenAsync(3);

        Assert.True(shell.Gallery.IsOpen);
        Assert.Equal(Plain(3), library.Read(id));
    }
}
