using System.Linq;
using PressToShape.App.Localization;
using PressToShape.App.Settings;
using PressToShape.App.ViewModels.Editor;
using Xunit;

namespace PressToShape.App.Tests;

public class DocumentSettingsViewModelTests
{
    private readonly ISettingsStore _settings = new MemorySettingsStore();

    private DocumentSettingsViewModel Make(double width = 1000, double height = 500) =>
        new(FakeLocalizer.Create(), _settings, width, height);

    private static void Apply(DocumentSettingsViewModel dialog) => dialog.ApplyCommand.Execute(null);

    [Fact]
    public void New_ShowsTheSizeInPx_WithTheCenterAnchor()
    {
        var dialog = Make();

        Assert.Equal(("1000", "500", 0), (dialog.WidthText, dialog.HeightText, dialog.SelectedUnitIndex));
        Assert.Equal((0.5, 0.5), (dialog.Anchor.X, dialog.Anchor.Y));
        Assert.Equal(9, dialog.Anchors.Count);
        Assert.True(dialog.IsLandscape);
        Assert.False(dialog.IsConfirmed);
    }

    [Fact]
    public void Apply_UntouchedValuesInAnotherUnit_StayExact()
    {
        var dialog = Make(1000, 500);
        dialog.SelectedUnitIndex = 1;

        Apply(dialog);

        Assert.True(dialog.IsConfirmed);
        Assert.Equal((1000d, 500d), (dialog.Width, dialog.Height));
    }

    [Fact]
    public void Apply_TypedValue_IsConvertedFromTheUnit_AndTheOtherStaysExact()
    {
        var dialog = Make(1000, 500);
        dialog.SelectedUnitIndex = 2;

        dialog.WidthText = "2";
        Apply(dialog);

        Assert.Equal((192d, 500d), (dialog.Width, dialog.Height));
    }

    [Fact]
    public void UnitChange_ConvertsATypedValue()
    {
        var dialog = Make();
        dialog.WidthText = "192";

        dialog.SelectedUnitIndex = 2;

        Assert.Equal("2", dialog.WidthText);
    }

    [Fact]
    public void SetOrientation_SwapsTheExactSizes()
    {
        var dialog = Make(1000.123, 500);
        dialog.SelectedUnitIndex = 1;

        dialog.SetOrientationCommand.Execute(false);
        Apply(dialog);

        Assert.Equal((500d, 1000.123), (dialog.Width, dialog.Height));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("abc")]
    [InlineData("")]
    public void InvalidWidth_DisablesApply(string text)
    {
        var dialog = Make();

        dialog.WidthText = text;

        Assert.False(dialog.ApplyCommand.CanExecute(null));
    }

    [Fact]
    public void SizeOfTheDocumentOutsideTheLimits_CanStillBeApplied()
    {
        var dialog = Make(100_000, 500);

        Assert.False(dialog.HasWidthError);
        Assert.True(dialog.ApplyCommand.CanExecute(null));
    }

    [Fact]
    public void Apply_RemembersTheUnit_AndCancelDoesNot()
    {
        var first = Make();
        first.SelectedUnitIndex = 1;
        Apply(first);
        var second = Make();
        second.SelectedUnitIndex = 2;
        second.CancelCommand.Execute(null);

        Assert.False(second.IsConfirmed);
        Assert.Equal(1, Make().SelectedUnitIndex);
    }

    [Fact]
    public void Anchor_IsTheSelectedOne()
    {
        var dialog = Make();

        dialog.Anchors[4].IsSelected = false;
        dialog.Anchors.Last().IsSelected = true;

        Assert.Equal((1d, 1d), (dialog.Anchor.X, dialog.Anchor.Y));
    }
}
