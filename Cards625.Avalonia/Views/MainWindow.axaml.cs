using System;
using ReactiveUI.Avalonia.Reactive;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Cards625.Avalonia.ViewModels;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(this.Register<StartWindow, StartViewModel, ViewModelBase?>(ViewModel!.StartInteraction)));
        this.WhenActivated(disposables => disposables.Add(this.Register<StartWindow, StartViewModel, ViewModelBase?>(ViewModel!.QuizInteraction)));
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
