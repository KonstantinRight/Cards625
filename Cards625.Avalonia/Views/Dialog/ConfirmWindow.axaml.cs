using System;
using ReactiveUI.Avalonia.Reactive;
using Avalonia.Input;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class ConfirmWindow : ReactiveWindow<ConfirmViewModel>
{
    public ConfirmWindow()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(ViewModel!.OkCommand.Subscribe(Send)));
        this.WhenActivated(disposables => disposables.Add(ViewModel!.CancelCommand.Subscribe(Send)));
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
            Send(true);
        if (e.Key == Key.Escape)
            Send(false);

        base.OnKeyDown(e);
    }
    private void Send(bool res)
    {
        Close(res);
    }
}
