using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class CardItemView : ReactiveUserControl<CardItemViewModel>
{
    public CardItemView()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(this.Register<ConfirmWindow, ConfirmViewModel, bool?>(ViewModel!.ConfirmInteraction)));
        this.WhenActivated(disposables => disposables.Add(this.Register<PromptWindow, PromptViewModel, string?>(ViewModel!.PromptInteraction)));
        this.WhenActivated(disposables => disposables.Add(this.Register<ChangeCategoryWindow, ChangeCategoryViewModel, Category?>(ViewModel!.ChangeCategoryInteraction)));

        this.WhenActivated(disposables => disposables.Add(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
        this.WhenActivated(disposables => disposables.Add(ViewModel!.FileInteraction.RegisterHandler(this.ShowCardDialog)));
    }
}
