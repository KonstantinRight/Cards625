using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views;
public partial class CategoryView : ReactiveUserControl<CategoryViewModel>
{
    public CategoryView()
    {
        InitializeComponent();

        this.WhenActivated(x => x(DialogRequest.Register<PromptWindow, PromptViewModel, string?>(ViewModel!.PromptInteraction)));
        this.WhenActivated(x => x(DialogRequest.Register<ConfirmWindow, ConfirmViewModel, bool?>(ViewModel!.ConfirmInteraction)));

        this.WhenActivated(x => x(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
    }
}