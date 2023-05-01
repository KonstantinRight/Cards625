using System;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AlertWindow : ReactiveWindow<AlertViewModel>
{
    public AlertWindow()
    {
        InitializeComponent();

        this.WhenActivated(x => x(ViewModel!.OkCommand.Subscribe(_ => { Close(); })));
    }
}
