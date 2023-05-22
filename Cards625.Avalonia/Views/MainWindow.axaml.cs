using System;
using Avalonia.ReactiveUI;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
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