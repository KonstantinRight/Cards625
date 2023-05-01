using System.Reactive;
using System.Windows.Input;
using ReactiveUI;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class AlertViewModel : ViewModelBase
{
    public AlertViewModel(string text)
    {
        Text = text;

        OkCommand = ReactiveCommand.Create(() => { });
    }
    public string Text { get; }

    public ReactiveCommand<Unit, Unit> OkCommand { get; }
}