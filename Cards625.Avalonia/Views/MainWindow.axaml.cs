using System.Reactive;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();

        this.WhenActivated(x => x(DialogRequest.Register<AddCardWindow, AddCardViewModel, Card?>(this, ViewModel!.AddCardInteraction)));
        this.WhenActivated(x => x(DialogRequest.Register<PromptWindow, PromptViewModel, string?>(this, ViewModel!.PromptInteraction)));
        this.WhenActivated(x => x(DialogRequest.Register<AlertWindow, AlertViewModel, Unit>(this, MainWindowViewModel.AlertInteraction)));
    }
}