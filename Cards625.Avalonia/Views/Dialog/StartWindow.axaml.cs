using System;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class StartWindow : ReactiveWindow<StartViewModel>
{
    public StartWindow()
    {
        InitializeComponent();
        this.WhenActivated(x => x(ViewModel!.StartCommand.Subscribe(Close!)));
    }
}
