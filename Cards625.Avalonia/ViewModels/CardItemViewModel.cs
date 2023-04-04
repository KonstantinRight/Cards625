using System.IO;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cards625.Core.Models;

namespace Cards625.Avalonia.ViewModels;
public partial class CardItemViewModel : ViewModelBase
{
    public CardItemViewModel(Card card, IAsyncRelayCommand<CardItemViewModel> rename, IAsyncRelayCommand<CardItemViewModel> delete, IAsyncRelayCommand<CardItemViewModel> changeCategory, IRelayCommand<CardItemViewModel> openCard)
    {
        Card = card;
        _name = card.Name;

        using var imageStream = new MemoryStream(Card.Image);
        Image = Bitmap.DecodeToHeight(imageStream, 300);

        RenameCommand = rename;
        DeleteCommand = delete;
        ChangeCategoryCommand = changeCategory;
        OpenCardCommand = openCard;
    }
    public Card Card { get; }
    private string _name;
    public string Name { get => _name; set { SetProperty(ref _name, value, nameof(Name)); Card.Name = value; } }

    [ObservableProperty]
    public Bitmap? image = null;

    public IAsyncRelayCommand<CardItemViewModel> RenameCommand { get; }
    public IAsyncRelayCommand<CardItemViewModel> DeleteCommand { get; }
    public IAsyncRelayCommand<CardItemViewModel> ChangeCategoryCommand { get; }
    public IRelayCommand<CardItemViewModel> OpenCardCommand { get; }

    public CardItemViewModel This { get => this; }
}
