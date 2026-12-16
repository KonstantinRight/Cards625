using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class ExplorerView : ReactiveUserControl<ExplorerViewModel>
{
    public ExplorerView()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(this.Register<AddCardWindow, AddCardViewModel, Card?>(ViewModel!.AddCardInteraction)));
        this.WhenActivated(disposables => disposables.Add(this.Register<PromptWindow, PromptViewModel, string?>(ViewModel!.PromptInteraction)));
        this.WhenActivated(disposables => disposables.Add(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));

        Loaded += (s, e) => Focus();
    }
}
