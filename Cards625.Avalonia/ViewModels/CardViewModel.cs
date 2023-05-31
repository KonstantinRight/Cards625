using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Attributes;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.DependencyInjection;

namespace Cards625.Avalonia.ViewModels;
public abstract class CardViewModelBase<T> : ViewModelBase where T : class
{
    public CardViewModelBase(IReadOnlyList<T> cards, bool isShowingName)
    {
        _cards = new(cards);
        _isShowingName = isShowingName;

        CloseCommand = ReactiveCommand.Create(() => { });
        SwitchShowNameCommand = ReactiveCommand.Create(() => { IsShowingName = !IsShowingName; });
    }
    public virtual async Task ChangeCard(T cardItem, Bitmap? bitmap = null)
    {
        Card = cardItem;

        if (bitmap == null)
        {
            var img = _image;
            Image = null;
            img?.Dispose();
        }

        var h = (int)(MainWindow.Get().Height * 0.9);
        Image = bitmap ?? await Task.Run(() =>
        {
            using var imageStream = new MemoryStream(GetImage(cardItem));
            return Bitmap.DecodeToHeight(imageStream, h);
        });
    }

    protected List<T> _cards;

    protected abstract byte[] GetImage(T item);
    public T? Card { get => _card; protected set => this.RaiseAndSetIfChanged(ref _card, value); }
    private T? _card;
    public bool IsShowingName { get => _isShowingName; set => this.RaiseAndSetIfChanged(ref _isShowingName, value, nameof(IsShowingName)); }
    private bool _isShowingName = true;
    public virtual Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
    protected Bitmap? _image;
    public abstract string? Name { get; }

    public ICommand SwitchShowNameCommand { get; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; }


    public async Task Next()
    {
        var index = _cards.IndexOf(Card!) + 1;
        if (index < _cards.Count)
            await ChangeCard(_cards[index]);
    }
    public async Task Previous()
    {
        var index = _cards.IndexOf(Card!) - 1;
        if (index >= 0)
            await ChangeCard(_cards[index]);
    }

    public void Dispose()
    {
        _image?.Dispose();
    }
}

public class CardViewModel : CardViewModelBase<CardItemViewModel>
{
    public CardViewModel(IReadOnlyList<CardItemViewModel> cards, bool isShowingName) : base(cards, isShowingName)
    {
        this.WhenAnyValue<CardViewModelBase<CardItemViewModel>, string?, CardItemViewModel?>(x => x.Card, x => x?.Name)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.Name, out _name);
    }

    public override Bitmap? Image { get => _image ?? Card?.Image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
    public override string? Name { get => _name.Value; }
    protected ObservableAsPropertyHelper<string?> _name;

    protected override byte[] GetImage(CardItemViewModel item) => item.Card.Image;
}

[ViewGeneric<CardView>]
public class CardShowViewModel : CardViewModelBase<Card>
{
    [Inject]
    private readonly BindingService _bindingService = null!;
    [Inject]
    private readonly ImageCache _imageCache = null!;
    [Inject]
    private readonly ICardStorage _cardStorage = null!;
    public CardShowViewModel(IReadOnlyList<Card> cards, bool isShowingText, bool isRandomized) : base(cards, isShowingText)
    {
        if (isRandomized)
            _cards = _cards.OrderBy(a => random.Next()).ToList();

        NextCardCommand = ReactiveCommand.CreateFromTask(Next);
        PreviousCardCommand = ReactiveCommand.CreateFromTask(Previous);

        this.WhenAnyValue<CardViewModelBase<Card>, string?, Card?>(x => x.Card, x => x?.Name)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.Name, out _name);

        _bindingService.Accept(this);
    }

    protected override byte[] GetImage(Card item) => item.Image;
    public override string? Name { get => _name.Value; }
    protected ObservableAsPropertyHelper<string?> _name;

    public Task Load() => ChangeCard(_cards.First());
    private CancellationTokenSource TokenSource = new();
    private static Random random = new Random();

    public override async Task ChangeCard(Card cardItem, Bitmap? bitmap = null)
    {
        if (bitmap != null)
            throw new NotImplementedException();

        TokenSource.Cancel();
        TokenSource.Dispose();
        TokenSource = new();
        var token = TokenSource.Token;

        var ind = _cards.IndexOf(cardItem);
        var ids = new List<int> { cardItem.CardId };
        if (ind - 1 >= 0)
            ids.Add(_cards[ind - 1].CardId);
        if (ind + 1 < _cards.Count)
            ids.Add(_cards[ind + 1].CardId);

        _imageCache.ResetImagesExcept(ids);
        var h = (int)(MainWindow.Get().Height * 0.9);
        foreach (var id in ids)
        {
            await Task.Yield();
            if (token.IsCancellationRequested)
                continue;

            var image = _imageCache.GetImage(id);
            if (image == null)
            {
                var card = _cardStorage.GetById(id)!;
                image = await Task.Run(() =>
                {
                    using var imageStream = new MemoryStream(GetImage(card));
                    return Bitmap.DecodeToHeight(imageStream, h);
                });

                await Task.Yield();
                if (token.IsCancellationRequested)
                    continue;

                _imageCache.SetImage(id, image);
            }
        }
        await base.ChangeCard(cardItem, _imageCache.GetImage(cardItem.CardId));
    }

    public ICommand NextCardCommand { get; }
    public ICommand PreviousCardCommand { get; }
}