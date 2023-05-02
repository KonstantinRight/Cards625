using Avalonia.ReactiveUI;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia.Views;
public partial class CardView : ReactiveUserControl<CardViewModel>
{
    public CardView()
    {
        InitializeComponent();
    }
}
