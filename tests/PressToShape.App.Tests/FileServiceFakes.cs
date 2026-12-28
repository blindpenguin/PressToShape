using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.Core.Tests;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Editor;

namespace PressToShape.App.Tests;

/// <summary>An in-memory file system. Can be told to fail on write or read.</summary>
internal sealed class FakeFileStore : IFileStore
{
    public Dictionary<string, byte[]> Files { get; } = new();

    public Exception? WriteFailure { get; set; }

    public Exception? ReadFailure { get; set; }

    public int WriteCount { get; private set; }

    /// <summary>The paths that the service said it will not use again.</summary>
    public List<string> Released { get; } = [];

    public void Release(string path) => Released.Add(path);

    public Task<byte[]> ReadAllBytesAsync(string path, long maxBytes, CancellationToken cancellationToken = default)
    {
        if (ReadFailure is not null)
        {
            return Task.FromException<byte[]>(ReadFailure);
        }

        if (!Files.TryGetValue(path, out var bytes))
        {
            return Task.FromException<byte[]>(new FileNotFoundException("Missing", path));
        }

        return bytes.Length > maxBytes ? Task.FromException<byte[]>(new InvalidDataException("Too large")) : Task.FromResult(bytes);
    }

    public Task WriteAllBytesAtomicAsync(string path, byte[] bytes, CancellationToken cancellationToken = default)
    {
        WriteCount++;
        if (WriteFailure is not null)
        {
            return Task.FromException(WriteFailure); // Like the real store: the old file is untouched.
        }

        Files[path] = bytes;
        return Task.CompletedTask;
    }
}

/// <summary>Returns queued answers instead of showing pickers, and records what it was asked.</summary>
internal sealed class FakeFileDialogs : IFileDialogs
{
    public Queue<string?> OpenAnswers { get; } = new();

    public Queue<string?> SaveAnswers { get; } = new();

    public Queue<string?> ExportAnswers { get; } = new();

    public List<string> SuggestedSaveNames { get; } = [];

    public List<string> SuggestedExportNames { get; } = [];

    public int OpenCount { get; private set; }

    public Exception? Failure { get; set; }

    public Queue<string[]> ImageAnswers { get; } = new();

    public Task<IReadOnlyList<string>> PickImagesAsync() =>
        Task.FromResult<IReadOnlyList<string>>(ImageAnswers.Count > 0 ? ImageAnswers.Dequeue() : []);

    /// <summary>Takes the image answers too: in the drawing both pickers stand for "choose files".</summary>
    public Task<IReadOnlyList<string>> PickForDrawingAsync() => PickImagesAsync();

    /// <summary>For an import of several files. Without one, the next open answer is the one file that is picked.</summary>
    public Queue<string[]> ImportAnswers { get; } = new();

    public async Task<IReadOnlyList<string>> PickImportAsync() =>
        ImportAnswers.Count > 0 ? ImportAnswers.Dequeue() : await PickProjectToOpenAsync() is { } path ? [path] : [];

    public Task<string?> PickProjectToOpenAsync()
    {
        OpenCount++;
        return Next(OpenAnswers);
    }

    public Task<string?> PickProjectToSaveAsync(string suggestedFileName)
    {
        SuggestedSaveNames.Add(suggestedFileName);
        return Next(SaveAnswers);
    }

    public List<ExportFormat> AskedFormats { get; } = [];

    public Task<string?> PickExportAsync(string suggestedFileName, ExportFormat format)
    {
        SuggestedExportNames.Add(suggestedFileName);
        AskedFormats.Add(format);
        return Next(ExportAnswers);
    }

    public Queue<string?> PaletteOpenAnswers { get; } = new();

    public Queue<PickedPaletteTarget?> PaletteSaveAnswers { get; } = new();

    public List<string> SuggestedPaletteNames { get; } = [];

    public Task<string?> PickPaletteToOpenAsync() => Next(PaletteOpenAnswers);

    public Task<PickedPaletteTarget?> PickPaletteToSaveAsync(string baseName)
    {
        SuggestedPaletteNames.Add(baseName);
        return Failure is not null ? throw Failure : Task.FromResult(PaletteSaveAnswers.Count > 0 ? PaletteSaveAnswers.Dequeue() : null);
    }

    private Task<string?> Next(Queue<string?> answers) =>
        Failure is not null ? throw Failure : Task.FromResult(answers.Count > 0 ? answers.Dequeue() : null);
}

/// <summary>Chooses a format in the export dialog and confirms it, or cancels.</summary>
internal sealed class FakeExportDialogs : IExportDialogs
{
    public ExportFormat Format { get; set; } = ExportFormat.Svg;

    public bool Transparent { get; set; } = true;

    public bool Confirms { get; set; } = true;

    public Task ShowAsync(ExportViewModel viewModel)
    {
        viewModel.FormatIndex = (int)Format;
        viewModel.Transparent = Transparent;
        (Confirms ? viewModel.ExportCommand : (System.Windows.Input.ICommand)viewModel.CancelCommand).Execute(null);
        return Task.CompletedTask;
    }

    /// <summary>Services that export through the real exporter, which needs no window for SVG.</summary>
    public ExportServices Services(ISettingsStore? settings = null) =>
        new(this, new DocumentExporter(new PressToShape.Core.Tests.FakeTextMeasurer()), settings ?? new MemorySettingsStore());
}

/// <summary>Answers the unsaved-changes question with a fixed or queued choice, and records questions and errors.</summary>
internal sealed class FakeMessageDialogs : IMessageDialogs
{
    public UnsavedChoice Answer { get; set; } = UnsavedChoice.Cancel;

    public List<string> Questions { get; } = [];

    public List<string> Errors { get; } = [];

    /// <summary>Thrown by the unsaved-changes question, to test the flows that ask it.</summary>
    public Exception? AskFailure { get; set; }

    /// <summary>Thrown by the error message, to test a dialog that cannot be shown.</summary>
    public Exception? ErrorFailure { get; set; }

    public Task<UnsavedChoice> AskUnsavedChangesAsync(string documentName)
    {
        Questions.Add(documentName);
        return AskFailure is null ? Task.FromResult(Answer) : Task.FromException<UnsavedChoice>(AskFailure);
    }

    public int? ReferenceAnswer { get; set; }

    public List<IReadOnlyList<string>> ReferenceQuestions { get; } = [];

    public Task<int?> AskReferenceAsync(IReadOnlyList<string> layerNames)
    {
        ReferenceQuestions.Add(layerNames);
        return Task.FromResult(ReferenceAnswer);
    }

    public PenOnlyChoice PenOnlyAnswer { get; set; } = PenOnlyChoice.Dismissed;

    public int PenOnlyQuestions { get; private set; }

    public Task<PenOnlyChoice> AskPenOnlyAsync()
    {
        PenOnlyQuestions++;
        return Task.FromResult(PenOnlyAnswer);
    }

    public OverwriteChoice OverwriteAnswer { get; set; } = OverwriteChoice.Cancel;

    public List<string> OverwriteQuestions { get; } = [];

    public Task<OverwriteChoice> AskOverwriteChangedAsync(string documentName)
    {
        OverwriteQuestions.Add(documentName);
        return Task.FromResult(OverwriteAnswer);
    }

    public PaletteImportChoice PaletteAnswer { get; set; } = PaletteImportChoice.Cancel;

    public int PaletteQuestionCount { get; private set; }

    public string? PaletteQuestionTitle { get; private set; }

    public Task<PaletteImportChoice> AskPaletteImportAsync(string? title = null)
    {
        PaletteQuestionCount++;
        PaletteQuestionTitle = title;
        return Task.FromResult(PaletteAnswer);
    }

    /// <summary>The names typed into the name question, in order. None left, or <c>null</c>, means cancel.</summary>
    public Queue<string?> NameAnswers { get; } = new();

    public List<string> SuggestedPaletteNames { get; } = [];

    public PaletteClashChoice ClashAnswer { get; set; } = PaletteClashChoice.Cancel;

    public List<(string Name, bool CanReplace)> ClashQuestions { get; } = [];

    public Task<string?> AskPaletteNameAsync(string title, string suggested)
    {
        SuggestedPaletteNames.Add(suggested);
        return Task.FromResult(NameAnswers.TryDequeue(out var name) ? name : null);
    }

    public Task<PaletteClashChoice> AskPaletteClashAsync(string name, bool canReplace)
    {
        ClashQuestions.Add((name, canReplace));
        return Task.FromResult(ClashAnswer);
    }

    public Task ShowErrorAsync(string message)
    {
        Errors.Add(message);
        return ErrorFailure is null ? Task.CompletedTask : Task.FromException(ErrorFailure);
    }
}

/// <summary>Settings kept in memory.</summary>
internal sealed class MemorySettingsStore : ISettingsStore
{
    public AppSettings Current { get; set; } = new();

    /// <summary>How many times <see cref="Save"/> was called.</summary>
    public int SaveCount { get; private set; }

    public AppSettings Load() => Current;

    public void Save(AppSettings settings)
    {
        SaveCount++;
        Current = settings;
    }
}

/// <summary>Creates the file services of the shell from fakes.</summary>
internal static class TestFileServices
{
    public static FileServices Create(
        FakeFileStore? files = null,
        FakeFileDialogs? dialogs = null,
        FakeMessageDialogs? messages = null,
        ISettingsStore? settings = null,
        ISettingsDialogs? settingsDialogs = null,
        IRecoveryStore? recovery = null,
        IRecoveryDialogs? recoveryDialogs = null,
        IExportDialogs? exportDialogs = null,
        IPaletteStore? palettes = null) =>
        new(
            settings ?? new MemorySettingsStore(),
            files ?? new FakeFileStore(),
            dialogs ?? new FakeFileDialogs(),
            messages ?? new FakeMessageDialogs(),
            SettingsDialogs: settingsDialogs,
            TextMeasurer: new FakeTextMeasurer(),
            TextOutliner: new FakeTextOutliner(),
            Recovery: recovery,
            Palettes: palettes,
            RecoveryDialogs: recoveryDialogs,
            ExportDialogs: exportDialogs);
}

/// <summary>A settings window that stays open until the test closes it.</summary>
internal sealed class FakeSettingsDialogs : ISettingsDialogs
{
    private TaskCompletionSource? _open;

    public int ShowCount { get; private set; }

    public SettingsViewModel? Shown { get; private set; }

    /// <summary>Makes the next <see cref="ShowAsync"/> throw.</summary>
    public bool Throws { get; set; }

    public Task ShowAsync(SettingsViewModel viewModel)
    {
        ShowCount++;
        Shown = viewModel;
        if (Throws)
        {
            throw new InvalidOperationException("The window could not be shown.");
        }

        _open = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        return _open.Task;
    }

    /// <summary>Closes the window the way OK or Cancel does: the view model says so, then the window goes away.</summary>
    public void Close(bool ok)
    {
        if (ok)
        {
            Shown!.OkCommand.Execute(null);
        }
        else
        {
            Shown!.CancelCommand.Execute(null);
        }

        _open!.SetResult();
    }

    /// <summary>Closes the window without any choice, like the close button of the window.</summary>
    public void CloseWithoutChoice() => _open!.SetResult();
}
