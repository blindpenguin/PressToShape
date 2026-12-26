using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.ViewModels.Editor;
using PressToShape.App.Workspace;
using Xunit;

namespace PressToShape.App.Tests;

public class PenQuestionTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task TakesPenPress_Answered_StoresTheChoiceAndAsksNoMore(bool yes)
    {
        var pen = PenPreferences.InMemory();
        var messages = new FakeMessageDialogs { PenOnlyAnswer = yes ? PenOnlyChoice.Yes : PenOnlyChoice.No };
        var question = new PenQuestion(pen, messages);

        var taken = question.TakesPenPress();
        await question.Asking;

        Assert.True(taken);
        Assert.True(pen.IsDecided);
        Assert.Equal(yes, pen.PenOnly);
        Assert.False(question.TakesPenPress());
        Assert.Equal(1, messages.PenOnlyQuestions);
    }

    [Fact]
    public async Task TakesPenPress_Dismissed_AsksAgainOnlyInTheNextRun()
    {
        var pen = PenPreferences.InMemory();
        var messages = new FakeMessageDialogs { PenOnlyAnswer = PenOnlyChoice.Dismissed };
        var question = new PenQuestion(pen, messages);

        question.TakesPenPress();
        await question.Asking;

        Assert.False(pen.IsDecided);
        Assert.False(question.TakesPenPress());
        Assert.True(new PenQuestion(pen, messages).WouldAsk);
    }

    [Fact]
    public void TakesPenPress_AfterTheSwitchWasUsed_DoesNotAsk()
    {
        var pen = PenPreferences.InMemory();
        pen.PenOnly = true;

        Assert.False(new PenQuestion(pen, new FakeMessageDialogs()).TakesPenPress());
    }
}
