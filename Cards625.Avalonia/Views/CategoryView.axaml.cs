using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class CategoryView : ReactiveUserControl<CategoryViewModel>
{
    public CategoryView()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(this.Register<PromptWindow, PromptViewModel, string?>(ViewModel!.PromptInteraction)));
        this.WhenActivated(disposables => disposables.Add(this.Register<ConfirmWindow, ConfirmViewModel, bool?>(ViewModel!.ConfirmInteraction)));

        this.WhenActivated(disposables => disposables.Add(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
    }
}
