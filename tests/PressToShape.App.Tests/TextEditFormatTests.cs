using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using PressToShape.Core.Shapes;
using Xunit;

namespace PressToShape.App.Tests;

[Collection(HeadlessUi.CollectionName)]
public sealed class TextEditFormatTests
{
    private static readonly Color Red = new(255, 0, 0, 255);

    private static TextShape Edit(TestShell shell, bool isNew)
    {
        var text = new TextShape { X = 10, Y = 10, Width = 40, Height = 20, Text = "a" };
        // Before the edit starts, since another tool ends it.
        shell.State.ActiveTool = Tool.Text;
        if (isNew)
        {
            shell.State.TextEdit = new TextEditSession(text, isNew: true);
        }
        else
        {
            shell.State.ReplaceDocument(shell.State.Document.AddShape(shell.State.Document.Layers[0].Id, text));
            shell.State.TextEdit = new TextEditSession(text, isNew: false);
            shell.State.SelectOnly(text.Id);
        }

        return text;
    }

    private static void Restyle(PropertiesViewModel properties)
    {
        properties.IsBold = true;
        properties.IsItalic = true;
        properties.SetTextAlignmentCommand.Execute(TextAlignType.Right);
        properties.BeginSliderDrag(SliderTargetType.FontSize);
        properties.PreviewSlider(60);
        properties.EndSliderDrag();
        properties.Fill.BeginEdit();
        properties.Fill.Update(Red);
        properties.Fill.EndEdit();
    }

    private static (bool, bool, TextAlignType, double, Paint?) Style(TextShape text) =>
        (text.IsBold, text.IsItalic, text.Alignment, text.FontSize, text.Appearance.Fill);

    private static (bool, bool, TextAlignType, double, Paint?) Expected => (true, true, TextAlignType.Right, 60, new SolidPaint(Red));

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Settings_WhileATextIsEdited_ChangeTheDraftAndShowIt(bool isNew)
    {
        var shell = new TestShell();
        Edit(shell, isNew);
        var document = shell.State.Document;

        Restyle(shell.Inspector.Properties);

        Assert.Equal(Expected, Style(shell.State.TextEdit!.Text));
        Assert.Same(document, shell.State.Document);
        Assert.True(shell.Inspector.Properties.IsBold);
        Assert.Equal("60", shell.Inspector.Properties.FontSize.Text);
        Assert.Equal(new SolidPaint(Red), shell.Inspector.Properties.Fill.Paint);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void CommitTextEdit_AfterRestyling_RecordsOneStepWithTheSettings(bool isNew)
    {
        var shell = new TestShell();
        var text = Edit(shell, isNew);
        var steps = shell.State.History.CurrentIndex;
        Restyle(shell.Inspector.Properties);

        shell.Canvas.CommitTextEditCommand.Execute(null);

        Assert.Equal(steps + 1, shell.State.History.CurrentIndex);
        Assert.Equal(Expected, Style((TextShape)shell.State.Document.FindShape(text.Id)!.Shape));
    }

    [Fact]
    public void Outcome_WithTheFormatChangedAndChangedBack_IsNone()
    {
        var shell = new TestShell();
        Edit(shell, isNew: false);

        shell.Inspector.Properties.IsBold = true;
        var changed = shell.State.TextEdit!.Outcome;
        shell.Inspector.Properties.IsBold = false;

        Assert.Equal(TextEditOutcome.Update, changed);
        Assert.Equal(TextEditOutcome.None, shell.State.TextEdit!.Outcome);
    }

    [Fact]
    public void FontSize_OnAPointText_MeasuresTheDraftAgain() => HeadlessUi.Run(() =>
    {
        var shell = new TestShell();
        shell.State.ActiveTool = Tool.Text;

        // The bundled font is not registered in the test application, so a name that gets the fallback font.
        shell.State.TextEdit = new TextEditSession(new TextShape { Text = "abc", FontSize = 20, FontFamily = "Test Font", Width = 30, Height = 24 }, isNew: true);

        shell.Inspector.Properties.BeginSliderDrag(SliderTargetType.FontSize);
        shell.Inspector.Properties.PreviewSlider(80);

        Assert.True(shell.State.TextEdit!.Text.Height > 60, $"height {shell.State.TextEdit.Text.Height}");
    });

    [Fact]
    public void Snapshot_DuringARestyledEdit_HasTheSettings()
    {
        var shell = new TestShell();
        var text = Edit(shell, isNew: false);

        shell.Inspector.Properties.IsBold = true;
        var copy = TextEditResult.Snapshot(shell.State, measurer: null);

        Assert.True(((TextShape)copy.FindShape(text.Id)!.Shape).IsBold);
        Assert.False(((TextShape)shell.State.Document.FindShape(text.Id)!.Shape).IsBold);
    }
}
