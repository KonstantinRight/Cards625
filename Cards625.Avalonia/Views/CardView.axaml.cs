using System.Reactive;
using Avalonia.Input.Platform;
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class CardView : ReactiveUserControl<CardViewModel>
{
    public CardView()
    {
        InitializeComponent();

        this.WhenActivated(disposables => disposables.Add(ViewModel!.CopyInteraction.RegisterHandler(interaction =>
        {
            MainWindow.Get().Clipboard!.SetTextAsync(interaction.Input);
            interaction.SetOutput(Unit.Default);
        })));
    }
}
