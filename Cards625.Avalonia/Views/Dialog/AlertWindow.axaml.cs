using System;
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels.Dialog;
using Avalonia.Input;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AlertWindow : ReactiveWindow<AlertViewModel>
{
    public AlertWindow()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(ViewModel!.OkCommand.Subscribe(_ => { Close(); })));
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape || e.Key == Key.Enter)
            Close();

        base.OnKeyDown(e);
    }
}
