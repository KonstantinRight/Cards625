using System.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class ConfirmViewModel : ViewModelBase
{
    public ConfirmViewModel(string text)
    {
        Text = text;

        OkCommand = ReactiveCommand.Create(() => true);
        CancelCommand = ReactiveCommand.Create(() => false);
    }
    public string Text { get; }

    public ReactiveCommand<Unit, bool> OkCommand { get; }
    public ReactiveCommand<Unit, bool> CancelCommand { get; }
}
