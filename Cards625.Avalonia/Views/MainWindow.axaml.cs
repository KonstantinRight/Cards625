using System;
using Avalonia.ReactiveUI;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();

        this.WhenActivated(x => x(DialogRequest.Register<AddCardWindow, AddCardViewModel, Card?>(this, ViewModel!.AddCardInteraction)));
        this.WhenActivated(x => x(DialogRequest.Register<PromptWindow, PromptViewModel, string?>(this, ViewModel!.PromptInteraction)));
        this.WhenActivated(x => x(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
    }
    public static MainWindow Get()
    {
        var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var window = lifetime?.MainWindow as MainWindow;
        if (lifetime == null || window == null)
            throw new InvalidOperationException("Main window is null");

        return window;
    }
}