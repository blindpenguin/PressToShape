using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public sealed class NewDocumentViewModelTests
{
    private sealed class Fixture
    {
        public Fixture(string language = "en", params string[] recent)
        {
            Recent = new RecentFiles(new MemorySettingsStore(), persist: false);
            foreach (var path in recent.Reverse())
            {
                Recent.Add(path);
            }

            ViewModel = new NewDocumentViewModel(
                FakeLocalizer.Create(language),
                Recent,
                () => Task.FromResult(OpenFileResult),
                path =>
                {
                    OpenedPaths.Add(path);
                    return Task.FromResult(OpenRecentResult);
                });
        }

        public RecentFiles Recent { get; }

        public NewDocumentViewModel ViewModel { get; }

        public bool OpenFileResult { get; set; }

        public bool OpenRecentResult { get; set; }

        public List<string> OpenedPaths { get; } = [];

        public int Closed { get; private set; }

        public Fixture Watch()
        {
            ViewModel.CloseRequested += (_, _) => Closed++;
            return this;
        }
    }

    private static NewDocumentPresetViewModel Preset(Fixture f, string name) =>
        f.ViewModel.Groups.SelectMany(g => g.Presets).Single(p => p.Preset.Name == name);

    [Fact]
    public void Constructor_Start_HasNoChoiceAndCannotCreate()
    {
        var f = new Fixture();

        Assert.Null(f.ViewModel.SelectedPreset);
        Assert.False(f.ViewModel.CanCreate);
        Assert.False(f.ViewModel.CreateCommand.CanExecute(null));
        Assert.Equal(NewDocumentOutcome.Cancelled, f.ViewModel.Outcome);
        Assert.Null(f.ViewModel.WidthError);
        Assert.False(f.ViewModel.IsLandscape);
        Assert.False(f.ViewModel.IsPortrait);
    }

    [Fact]
    public void SelectPreset_Preset_FillsTheFieldsAndEnablesCreate()
    {
        var f = new Fixture();

        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        Assert.Equal("794", f.ViewModel.WidthText);
        Assert.Equal("1123", f.ViewModel.HeightText);
        Assert.Same(Preset(f, "A4"), f.ViewModel.SelectedPreset);
        Assert.True(Preset(f, "A4").IsSelected);
        Assert.True(f.ViewModel.CanCreate);
        Assert.True(f.ViewModel.IsPortrait);
    }

    [Fact]
    public void SelectedGroup_AtStart_IsThePaperCategory()
    {
        var f = new Fixture();

        Assert.Equal("Paper", f.ViewModel.SelectedGroup.Name);
        Assert.Same(f.ViewModel.Groups[0], f.ViewModel.SelectedGroup);
    }

    [Fact]
    public void SelectedGroup_Changed_KeepsThePresetAndTheFields()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.SelectedGroup = f.ViewModel.Groups[1];

        Assert.Same(Preset(f, "A4"), f.ViewModel.SelectedPreset);
        Assert.True(Preset(f, "A4").IsSelected);
        Assert.Equal("794", f.ViewModel.WidthText);
        Assert.Equal("1123", f.ViewModel.HeightText);
    }

    [Fact]
    public void CreateFromPreset_Preset_SelectsItAndCreates()
    {
        var f = new Fixture().Watch();

        f.ViewModel.CreateFromPresetCommand.Execute(Preset(f, "Full HD"));

        Assert.Equal(NewDocumentOutcome.Created, f.ViewModel.Outcome);
        Assert.Equal(1920, f.ViewModel.CreatedWidth);
        Assert.Equal(1080, f.ViewModel.CreatedHeight);
        Assert.Equal(1, f.Closed);
    }

    [Fact]
    public void CreateFromPreset_NullPreset_DoesNothing()
    {
        var f = new Fixture().Watch();

        f.ViewModel.CreateFromPresetCommand.Execute(null);

        Assert.Equal(0, f.Closed);
    }

    [Fact]
    public void CreateFromPreset_OtherPresetSelected_CreatesTheDoubleClickedOne()
    {
        var f = new Fixture().Watch();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.CreateFromPresetCommand.Execute(Preset(f, "Phone"));

        Assert.Equal(1080, f.ViewModel.CreatedWidth);
        Assert.Equal(1920, f.ViewModel.CreatedHeight);
    }

    [Fact]
    public void SelectPreset_OtherPreset_MovesTheSelection()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "Full HD"));

        Assert.False(Preset(f, "A4").IsSelected);
        Assert.True(Preset(f, "Full HD").IsSelected);
        Assert.True(f.ViewModel.IsLandscape);
    }

    [Fact]
    public void WidthText_Edited_ClearsThePreset()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.WidthText = "800";

        Assert.Null(f.ViewModel.SelectedPreset);
        Assert.False(Preset(f, "A4").IsSelected);
    }

    [Fact]
    public void SelectedUnitIndex_ChangedWithCustomSize_KeepsTheSize()
    {
        var f = new Fixture();
        f.ViewModel.WidthText = "96";
        f.ViewModel.HeightText = "192";

        f.ViewModel.SelectedUnitIndex = 2;

        Assert.Equal("1", f.ViewModel.WidthText);
        Assert.Equal("2", f.ViewModel.HeightText);
        f.ViewModel.SelectedUnitIndex = 1;
        Assert.Equal("25.4", f.ViewModel.WidthText);
        Assert.Equal("50.8", f.ViewModel.HeightText);
    }

    [Fact]
    public void SelectedUnitIndex_ChangedWithPreset_KeepsThePresetAndItsSize()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.SelectedUnitIndex = 1;

        Assert.Equal("210.08", f.ViewModel.WidthText);
        Assert.Same(Preset(f, "A4"), f.ViewModel.SelectedPreset);
        f.ViewModel.CreateCommand.Execute(null);
        Assert.Equal(794, f.ViewModel.CreatedWidth, 0);
        Assert.Equal(1123, f.ViewModel.CreatedHeight, 0);
    }

    [Fact]
    public void SelectedUnitIndex_ChangedWithInvalidText_LeavesTheText()
    {
        var f = new Fixture();
        f.ViewModel.WidthText = "abc";

        f.ViewModel.SelectedUnitIndex = 1;

        Assert.Equal("abc", f.ViewModel.WidthText);
    }

    [Fact]
    public void SetOrientation_Portrait_SwapsAndClearsThePreset()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.SetOrientationCommand.Execute(true);

        Assert.Equal("1123", f.ViewModel.WidthText);
        Assert.Equal("794", f.ViewModel.HeightText);
        Assert.True(f.ViewModel.IsLandscape);
        Assert.Null(f.ViewModel.SelectedPreset);
    }

    [Fact]
    public void SetOrientation_AlreadyThatOrientation_ChangesNothing()
    {
        var f = new Fixture();
        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        f.ViewModel.SetOrientationCommand.Execute(false);

        Assert.Equal("794", f.ViewModel.WidthText);
        Assert.Same(Preset(f, "A4"), f.ViewModel.SelectedPreset);
    }

    [Fact]
    public void SetOrientation_SquareOrInvalid_ChangesNothing()
    {
        var f = new Fixture();
        f.ViewModel.WidthText = "100";
        f.ViewModel.HeightText = "100";

        f.ViewModel.SetOrientationCommand.Execute(true);
        f.ViewModel.SetOrientationCommand.Execute(false);

        Assert.Equal("100", f.ViewModel.WidthText);
        Assert.False(f.ViewModel.IsLandscape);
        Assert.False(f.ViewModel.IsPortrait);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0.5")]
    [InlineData("16385")]
    [InlineData("abc")]
    [InlineData("-3")]
    [InlineData("NaN")]
    public void WidthText_Invalid_ShowsAnErrorAndDisablesCreate(string text)
    {
        var f = new Fixture();
        f.ViewModel.HeightText = "100";

        f.ViewModel.WidthText = text;

        Assert.NotNull(f.ViewModel.WidthError);
        Assert.True(f.ViewModel.HasWidthError);
        Assert.False(f.ViewModel.CanCreate);
        Assert.False(f.ViewModel.CreateCommand.CanExecute(null));
    }

    [Fact]
    public void WidthText_LimitsInclusive_AreValid()
    {
        var f = new Fixture();
        f.ViewModel.WidthText = "1";
        f.ViewModel.HeightText = "16384";

        Assert.True(f.ViewModel.CanCreate);
        Assert.Null(f.ViewModel.WidthError);
        Assert.Null(f.ViewModel.HeightError);
    }

    [Fact]
    public void WidthText_LimitIsCheckedInPxAfterConversion()
    {
        var f = new Fixture();
        f.ViewModel.SelectedUnitIndex = 2;
        f.ViewModel.HeightText = "1";

        f.ViewModel.WidthText = "170";
        Assert.False(f.ViewModel.HasWidthError);
        f.ViewModel.WidthText = "171";
        Assert.True(f.ViewModel.HasWidthError);
        Assert.Equal("Enter a size from 1 to 16384 px.", f.ViewModel.WidthError);
    }

    [Fact]
    public void WidthText_GermanComma_IsParsed()
    {
        var f = new Fixture("de");
        f.ViewModel.SelectedUnitIndex = 1;

        f.ViewModel.WidthText = "21,5";
        f.ViewModel.HeightText = "29,7";
        f.ViewModel.CreateCommand.Execute(null);

        Assert.Equal(21.5 * 96 / 25.4, f.ViewModel.CreatedWidth, 6);
        Assert.Equal(29.7 * 96 / 25.4, f.ViewModel.CreatedHeight, 6);
    }

    [Fact]
    public void SelectPreset_German_FormatsWithTheCulture()
    {
        var f = new Fixture("de");
        f.ViewModel.SelectedUnitIndex = 1;

        f.ViewModel.SelectPresetCommand.Execute(Preset(f, "A4"));

        Assert.Equal("210,08", f.ViewModel.WidthText);
    }

    [Fact]
    public void Create_ValidSize_ClosesWithTheSizeInPx()
    {
        var f = new Fixture().Watch();
        f.ViewModel.WidthText = "640";
        f.ViewModel.HeightText = "480";

        f.ViewModel.CreateCommand.Execute(null);

        Assert.Equal(NewDocumentOutcome.Created, f.ViewModel.Outcome);
        Assert.Equal(640, f.ViewModel.CreatedWidth);
        Assert.Equal(480, f.ViewModel.CreatedHeight);
        Assert.Equal(1, f.Closed);
    }

    [Fact]
    public void Create_InvalidSize_DoesNothing()
    {
        var f = new Fixture().Watch();
        f.ViewModel.WidthText = "640";

        f.ViewModel.CreateCommand.Execute(null);

        Assert.Equal(0, f.Closed);
        Assert.Equal(NewDocumentOutcome.Cancelled, f.ViewModel.Outcome);
    }

    [Fact]
    public void Cancel_Always_ClosesAsCancelledOnce()
    {
        var f = new Fixture().Watch();
        f.ViewModel.WidthText = "640";
        f.ViewModel.HeightText = "480";

        f.ViewModel.CancelCommand.Execute(null);
        f.ViewModel.CreateCommand.Execute(null);

        Assert.Equal(NewDocumentOutcome.Cancelled, f.ViewModel.Outcome);
        Assert.Equal(1, f.Closed);
    }

    [Fact]
    public async Task OpenFile_Loaded_ClosesAsOpened()
    {
        var f = new Fixture().Watch();
        f.OpenFileResult = true;

        await f.ViewModel.OpenFileCommand.ExecuteAsync(null);

        Assert.Equal(NewDocumentOutcome.Opened, f.ViewModel.Outcome);
        Assert.Equal(1, f.Closed);
    }

    [Fact]
    public async Task OpenFile_NotLoaded_StaysOpen()
    {
        var f = new Fixture().Watch();

        await f.ViewModel.OpenFileCommand.ExecuteAsync(null);

        Assert.Equal(0, f.Closed);
        Assert.False(f.ViewModel.IsBusy);
    }

    [Fact]
    public void Constructor_RecentFiles_AreListedMostRecentFirstWithNames()
    {
        var f = new Fixture("en", "/home/a/one.p2s", "C:\\work\\two.p2s");

        Assert.True(f.ViewModel.HasRecent);
        Assert.False(f.ViewModel.HasNoRecent);
        Assert.Equal(["one.p2s", "two.p2s"], f.ViewModel.RecentEntries.Select(e => e.Name));
        Assert.Equal("/home/a", f.ViewModel.RecentEntries[0].Folder);
    }

    [Fact]
    public void Constructor_NoRecentFiles_ShowsTheEmptyState()
    {
        var f = new Fixture();

        Assert.True(f.ViewModel.HasNoRecent);
        Assert.False(f.ViewModel.HasRecent);
    }

    [Fact]
    public async Task OpenRecent_Loaded_ClosesAsOpened()
    {
        var f = new Fixture("en", "/a.p2s").Watch();
        f.OpenRecentResult = true;

        await f.ViewModel.OpenRecentCommand.ExecuteAsync("/a.p2s");

        Assert.Equal(["/a.p2s"], f.OpenedPaths);
        Assert.Equal(NewDocumentOutcome.Opened, f.ViewModel.Outcome);
        Assert.Equal(1, f.Closed);
        Assert.Equal(["/a.p2s"], f.Recent.Paths);
    }

    [Fact]
    public async Task OpenRecent_Failed_RemovesTheEntryAndStaysOpen()
    {
        var f = new Fixture("en", "/a.p2s", "/b.p2s").Watch();

        await f.ViewModel.OpenRecentCommand.ExecuteAsync("/a.p2s");

        Assert.Equal(0, f.Closed);
        Assert.Equal(["/b.p2s"], f.Recent.Paths);
        Assert.Equal(["/b.p2s"], f.ViewModel.RecentEntries.Select(e => e.Path));
    }

    [Fact]
    public async Task OpenRecent_LastEntryFailed_ShowsTheEmptyState()
    {
        var f = new Fixture("en", "/a.p2s");

        await f.ViewModel.OpenRecentCommand.ExecuteAsync("/a.p2s");

        Assert.True(f.ViewModel.HasNoRecent);
    }
}
