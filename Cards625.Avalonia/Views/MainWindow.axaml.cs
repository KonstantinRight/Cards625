using Avalonia.Controls;
using Cards625.Core.Models;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.DialogParameters;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DialogRequest<Card?, AddCardParameters>
            .Register<AddCardWindow, AddCardViewModel>(this, (i) => new AddCardViewModel(i.IsOnline, i.Categories, i.CurrentCategory));
        DialogRequest<Category?, ChangeCategoryParameters>
            .Register<ChangeCategoryWindow, ChangeCategoryViewModel>(this, (i) => new ChangeCategoryViewModel(i.Categories, i.LastCategory));

        DialogRequest<string?, PromptParameters>
            .Register<PromptWindow, PromptViewModel>(this, (i) => new PromptViewModel(i.Header, i.Placeholder, i.ButtonText, i.InitialValue));
        DialogRequest<bool?, ConfirmParameters>
            .Register<ConfirmWindow, ConfirmViewModel>(this, (i) => new ConfirmViewModel(i.Text));
        DialogRequest<object?, AlertParameters>
            .Register<AlertWindow, AlertViewModel>(this, (i) => new AlertViewModel(i.Text));
    }
}