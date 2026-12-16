using System;
using System.Reactive;
using Avalonia.Media;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels.Quiz;

public abstract class AnswerViewModelBase : ViewModelBase, IDisposable
{
    public ReactiveCommand<Unit, Unit> ClickCommand { get; }
    public bool Correct { get; }
    public bool IsActive { get; set; } = true;
    public AnswerViewModelBase(bool isCorrect)
    {
        Correct = isCorrect;
        ClickCommand = ReactiveCommand.Create(() =>
        {
            if (IsActive)
                if (isCorrect)
                    Color = Brushes.Green;
                else
                    Color = Brushes.Red;
        });

        _color = Brushes.White;
    }
    public IBrush Color { get => _color; set => this.RaiseAndSetIfChanged(ref _color, value); }
    protected IBrush _color;

    public virtual void Dispose()
    {
        ClickCommand.Dispose();
    }
}
