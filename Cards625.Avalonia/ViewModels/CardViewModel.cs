using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Input;
using DynamicData;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.DependencyInjection;

namespace Cards625.Avalonia.ViewModels;
public class CardViewModel : ViewModelBase
{
    [Inject]
    private readonly ApplicationSettings _applicationSettings = null!;
    public enum ShuffleMode { Default, Forward, Backward }

    private static Random random = new Random();
    public CardViewModel(CardItemViewModel cardItem, IReadOnlyList<CardItemViewModel> cards, bool isShowingName, ShuffleMode shuffleMode)
    {
        _cardItem = cardItem;
        _cards = cards;
        _isShowingName = isShowingName;

        if (_applicationSettings.IsRandomOrder)
            Shuffle(shuffleMode);

        CloseCommand = ReactiveCommand.Create(() => { });
        SwitchShowNameCommand = ReactiveCommand.Create(() => { IsShowingName = !IsShowingName; });

        this.WhenAnyValue<CardViewModel, string, CardItemViewModel>(x => x.CardItem, x => x.Name)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.Name, out _name);
    }
    public async Task ChangeCard(CardItemViewModel cardItem)
    {
        CardItem = cardItem;
        var img = _image;
        Image = null;
        img?.Dispose();

        var h = (int)(MainWindow.Get().Height * 0.9);
        Image = await Task.Run(() =>
        {
            using var imageStream = new MemoryStream(cardItem.Card.Image);
            return Bitmap.DecodeToHeight(imageStream, h);
        });
    }

    private List<CardItemViewModel>? _shuffledCards;
    private IReadOnlyList<CardItemViewModel> _cards;

    public CardItemViewModel CardItem { get => _cardItem; private set => this.RaiseAndSetIfChanged(ref _cardItem, value); }
    private CardItemViewModel _cardItem;
    public bool IsShowingName { get => _isShowingName; set => this.RaiseAndSetIfChanged(ref _isShowingName, value, nameof(IsShowingName)); }
    private bool _isShowingName = true;
    public Bitmap? Image { get => _image ?? CardItem.Image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }

    private Bitmap? _image;
    public string Name { get => _name.Value; }
    private readonly ObservableAsPropertyHelper<string> _name;

    public ICommand SwitchShowNameCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }

    public void Shuffle(ShuffleMode mode)
    {
        _shuffledCards = _cards.OrderBy(a => random.Next()).ToList();

        if (mode == ShuffleMode.Default)
            return;

        int ind = mode switch
        {
            ShuffleMode.Forward => 0,
            ShuffleMode.Backward => _shuffledCards.Count - 1,
            _ => throw new InvalidOperationException($"Incorrect ShuffleMode: {mode}")
        };
        var first = _shuffledCards[ind];
        var currentInd = _shuffledCards.IndexOf(CardItem);
        _shuffledCards[ind] = _shuffledCards[currentInd];
        _shuffledCards[currentInd] = first;
    }
    public void ResetShuffle()
    {
        _shuffledCards = null;
    }
    public async Task Next()
    {
        var collection = _shuffledCards ?? _cards;

        var index = collection.IndexOf(CardItem) + 1;
        if (index < collection.Count)
            await ChangeCard(collection[index]);
    }
    public async Task Previous()
    {
        var collection = _shuffledCards ?? _cards;

        var index = collection.IndexOf(CardItem) - 1;
        if (index >= 0)
            await ChangeCard(collection[index]);
    }

    public void Dispose()
    {
        _image?.Dispose();
    }
}
