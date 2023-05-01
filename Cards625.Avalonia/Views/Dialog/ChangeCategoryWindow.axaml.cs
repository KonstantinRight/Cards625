using System;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.Framework;
using Cards625.Core.Models;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class ChangeCategoryWindow : ReactiveWindow<ChangeCategoryViewModel>
{
    public ChangeCategoryWindow()
    {
        InitializeComponent();

        this.WhenActivated(x => x(ViewModel!.ChangeCategoryCommand.Subscribe(Close)));
    }
}
