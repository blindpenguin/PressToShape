using System;
using System.Threading.Tasks;
using PressToShape.App.Services;
using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>Asks at the first pen touch whether only the pen shall draw, at most once per run and only while nothing was chosen.</summary>
internal sealed class PenQuestion
{
    private readonly PenPreferences _pen;
    private readonly IMessageDialogs _messages;
    private bool _asked;

    public PenQuestion(PenPreferences pen, IMessageDialogs messages)
    {
        _pen = pen ?? throw new ArgumentNullException(nameof(pen));
        _messages = messages ?? throw new ArgumentNullException(nameof(messages));
    }

    /// <summary>Whether the next pen press raises the question.</summary>
    public bool WouldAsk => !_asked && !_pen.IsDecided;

    /// <summary>The question that is open or was last asked, for tests to wait on.</summary>
    public Task Asking { get; private set; } = Task.CompletedTask;

    /// <summary>A pen touched the canvas.</summary>
    /// <returns>Whether the question takes this press, so that it does nothing else.</returns>
    public bool TakesPenPress()
    {
        if (!WouldAsk)
        {
            return false;
        }

        _asked = true;
        Asking = AskAsync();
        return true;
    }

    private async Task AskAsync()
    {
        // The dialog opens after the press was handled, not inside it.
        await Task.Yield();
        var answer = await _messages.AskPenOnlyAsync();
        if (answer != PenOnlyChoice.Dismissed && !_pen.IsDecided)
        {
            _pen.Decide(answer == PenOnlyChoice.Yes);
        }
    }
}
