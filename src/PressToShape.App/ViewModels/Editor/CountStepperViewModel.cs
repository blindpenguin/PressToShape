using PressToShape.App.Workspace;

namespace PressToShape.App.ViewModels.Editor;

/// <summary>One count stepper on the canvas. <see cref="CountSteppersViewModel"/> fills it.</summary>
internal sealed class CountStepperViewModel : ViewModelBase
{
    private readonly CountSteppersViewModel _owner;

    internal CountStepperViewModel(CountSteppersViewModel owner, bool isVertical)
    {
        _owner = owner;
        IsVertical = isVertical;
    }

    /// <summary>Whether the arrows are above and below the number: up adds, down removes.</summary>
    public bool IsVertical { get; }

    public bool IsVisible { get; private set; }

    public CountType Type { get; private set; }

    /// <summary>The center in screen pixels of the canvas area.</summary>
    public double X { get; private set; }

    public double Y { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public bool CanDecrease { get; private set; }

    public bool CanIncrease { get; private set; }

    public string DecreaseName { get; private set; } = string.Empty;

    public string IncreaseName { get; private set; } = string.Empty;

    /// <summary>One click of an arrow, or one repeat while it is held.</summary>
    public void Step(bool increase, bool shift) => _owner.Step(Type, increase ? 1 : -1, shift);

    internal void Show(CountStepper stepper, string text, string decreaseName, string increaseName)
    {
        IsVisible = true;
        (Type, X, Y, Text) = (stepper.Type, stepper.X, stepper.Y, text);
        (CanDecrease, CanIncrease) = (stepper.CanDecrease, stepper.CanIncrease);
        (DecreaseName, IncreaseName) = (decreaseName, increaseName);
        OnPropertyChanged(string.Empty);
    }

    internal void Hide()
    {
        if (IsVisible)
        {
            IsVisible = false;
            OnPropertyChanged(string.Empty);
        }
    }
}
