using System.Reactive;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class CardView : ReactiveUserControl<CardViewModel>
{
    public CardView()
    {
        InitializeComponent();

        this.WhenActivated(x => x(ViewModel!.CopyInteraction.RegisterHandler(interaction =>
        {
            MainWindow.Get().Clipboard!.SetTextAsync(interaction.Input);
            interaction.SetOutput(Unit.Default);
        })));
    }
}
