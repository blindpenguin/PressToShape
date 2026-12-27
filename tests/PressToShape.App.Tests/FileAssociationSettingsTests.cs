using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Desktop;
using PressToShape.App.ViewModels.Editor;
using Xunit;

namespace PressToShape.App.Tests;

public class FileAssociationSettingsTests
{
    private sealed class FakeAssociation : IFileAssociation
    {
        public bool IsRegistered { get; set; }

        public bool Works { get; set; } = true;

        public int Refreshed { get; private set; }

        public Task<bool> RegisterAsync() => Set(true);

        public Task<bool> UnregisterAsync() => Set(false);

        public Task RefreshAsync()
        {
            Refreshed++;
            return Task.CompletedTask;
        }

        private Task<bool> Set(bool registered)
        {
            if (Works)
            {
                IsRegistered = registered;
            }

            return Task.FromResult(Works);
        }
    }

    private readonly FakeAssociation _association = new();
    private readonly FakeSettingsDialogs _settings = new();
    private readonly FakeMessageDialogs _messages = new();

    private DesktopShellViewModel Shell(IFileAssociation? association) => new(
        new FakeShutdown(),
        FakeLocalizer.Create(),
        TestFileServices.Create(messages: _messages, settingsDialogs: _settings) with { FileAssociation = association });

    private async Task Change(DesktopShellViewModel shell, System.Action<SettingsViewModel> change, bool accept)
    {
        var open = shell.OpenSettingsCommand.ExecuteAsync(null);
        change(_settings.Shown!);
        (accept ? _settings.Shown!.OkCommand : _settings.Shown!.CancelCommand).Execute(null);
        _settings.Close(accept);
        await open;
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public async Task Settings_SwitchTurnedOn_RegistersOnlyAfterOk(bool accept, bool registered)
    {
        await Change(Shell(_association), settings => settings.OpenDrawingFiles = true, accept);

        Assert.Equal(registered, _association.IsRegistered);
    }

    [Fact]
    public async Task Settings_RestoreDefaults_Unregisters()
    {
        _association.IsRegistered = true;

        await Change(Shell(_association), settings =>
        {
            Assert.True(settings.OpenDrawingFiles);
            settings.RestoreDefaultsCommand.Execute(null);
        }, accept: true);

        Assert.False(_association.IsRegistered);
    }

    [Fact]
    public async Task Settings_RegisteringFails_TellsIt()
    {
        _association.Works = false;

        await Change(Shell(_association), settings => settings.OpenDrawingFiles = true, accept: true);

        Assert.Single(_messages.Errors);
    }

    [Fact]
    public async Task Settings_WithoutAssociation_DoesNotOfferTheSwitch()
    {
        var offered = true;

        await Change(Shell(null), settings => offered = settings.OffersFileAssociation, accept: true);

        Assert.False(offered);
    }

    [Fact]
    public async Task Start_RefreshesTheRegistration()
    {
        await Shell(_association).TryStartAsync();

        Assert.Equal(1, _association.Refreshed);
    }
}
