using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using Avalonia.Media.Imaging;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.DependencyInjection;

namespace Cards625.Avalonia.ViewModels;
public class CardViewModel : ViewModelBase
{
    [Inject]
    private readonly BindingService _bindingService = null!;

    private InternalState state;
    public CardViewModel(IReadOnlyList<CardItemViewModel> cards, bool isShowingName)
    {
        state = new ExplorerState(cards); 
        SetFields(isShowingName);
        
        ((ExplorerState)state).WhenAnyValue(x => x.Card, x => x?.Name)
                              .ObserveOn(RxSchedulers.MainThreadScheduler)
                              .ToProperty(this, x => x.Name, out _name);
    }
    public CardViewModel(IReadOnlyList<Card> cards, bool isShowingName, bool isRandomized)
    {
        state = new ShowState(cards, isRandomized);
        SetFields(isShowingName);
        
        _bindingService.Accept(this);

        ((ShowState)state).WhenAnyValue(x => x.Card, x => x?.Name)
                          .ObserveOn(RxSchedulers.MainThreadScheduler)
                          .ToProperty(this, x => x.Name, out _name);
    }
    [MemberNotNull(nameof(CloseCommand), nameof(SwitchShowNameCommand), nameof(NextCardCommand), nameof(PreviousCardCommand), nameof(_image), nameof(ClipboardCopyCommand))]
    public void SetFields(bool isShowingName)
    {
        _isShowingName = isShowingName;

        CloseCommand = ReactiveCommand.Create(() => { });
        SwitchShowNameCommand = ReactiveCommand.Create(() => { IsShowingName = !IsShowingName; });

        NextCardCommand = ReactiveCommand.CreateFromTask(state.Next);
        PreviousCardCommand = ReactiveCommand.CreateFromTask(state.Previous);

        ClipboardCopyCommand = ReactiveCommand.Create(ClipboardCopy);

        state.WhenAnyValue(x => x.Image)
             .ObserveOn(RxSchedulers.MainThreadScheduler)
             .ToProperty(this, x => x.Image, out _image);
    }
    public Task Load()
        => state.Load();
    public Task ChangeCard(CardItemViewModel cardItem)
    {
        if (state is ExplorerState explorer)
            return explorer.ChangeCard(cardItem);
        else
            throw new InvalidOperationException($"Invalid call. This object does not accept {nameof(CardItemViewModel)} argument.");
    }
    
    public bool IsShowingName { get => _isShowingName; set => this.RaiseAndSetIfChanged(ref _isShowingName, value, nameof(IsShowingName)); }
    private bool _isShowingName = true;
    public Bitmap? Image { get => _image.Value; }
    private ObservableAsPropertyHelper<Bitmap?> _image;
    public string? Name { get => _name.Value; }
    private ObservableAsPropertyHelper<string?> _name;

    public ICommand SwitchShowNameCommand { get; private set; }
    public ReactiveCommand<Unit, Unit> CloseCommand { get; private set; }

    public ICommand NextCardCommand { get; private set; }
    public ICommand PreviousCardCommand { get; private set; }
    public ICommand ClipboardCopyCommand { get; private set; }

    public Interaction<string, Unit> CopyInteraction { get; } = new();

    private async Task ClipboardCopy()
    {
        await CopyInteraction.Handle(Name!);
    }

    public Task Next()
        => state.Next();
    public Task Previous()
        => state.Previous();

    public void Dispose()
    {
        _image?.Dispose();
    }

    internal abstract class InternalState : ReactiveObject
    {
        public abstract Task Load();
        public abstract Task Next();
        public abstract Task Previous();

        public abstract Bitmap? Image { get; set; }
    }
    internal abstract class InternalState<T> : InternalState where T : class
    {
        public InternalState(IReadOnlyList<T> cards)
        {
            _cards = new(cards);
        }
        public T? Card { get => _card; protected set => this.RaiseAndSetIfChanged(ref _card, value); }
        private T? _card;
        protected List<T> _cards;

        protected Bitmap? _image;

        public abstract Task ChangeCard(T card);
        protected abstract byte[] GetImage(T item);

        public override Task Load() => ChangeCard(_cards.First());
        public override async Task Next()
        {
            var index = _cards.IndexOf(Card!) + 1;
            if (index < _cards.Count)
                await ChangeCard(_cards[index]);
        }
        public override async Task Previous()
        {
            var index = _cards.IndexOf(Card!) - 1;
            if (index >= 0)
                await ChangeCard(_cards[index]);
        }
    }
    internal class ExplorerState : InternalState<CardItemViewModel>
    {
        public ExplorerState(IReadOnlyList<CardItemViewModel> cards) : base(cards) { }

        public override Bitmap? Image { get => _image ?? Card?.Image; set => this.RaiseAndSetIfChanged(ref _image, value); }
        protected override byte[] GetImage(CardItemViewModel item) => item.Card.Image;

        public override async Task ChangeCard(CardItemViewModel cardItem)
        {
            Card = cardItem;

            var img = _image;
            Image = null;
            img?.Dispose();

            var h = (int)(MainWindow.Get().Height * 0.9);
            Image = await Task.Run(() =>
            {
                using var imageStream = new MemoryStream(GetImage(cardItem));
                return Bitmap.DecodeToHeight(imageStream, h);
            });
        }
    }
    internal class ShowState : InternalState<Card>
    {
        private static Random random = new Random();

        public ShowState(IReadOnlyList<Card> cards, bool isRandomized) : base(cards)
        {
            if (isRandomized)
                _cards = _cards.OrderBy(a => random.Next()).ToList();
        }

        public override Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
        protected override byte[] GetImage(Card item) => item.Image;

        public override async Task ChangeCard(Card cardItem)
        {
            var img = _image;

            var h = (int)(MainWindow.Get().Height * 0.9);
            Image = await Task.Run(() =>
            {
                using var imageStream = new MemoryStream(GetImage(cardItem));
                return Bitmap.DecodeToHeight(imageStream, h);
            });

            Card = cardItem;
            img?.Dispose();
        }
    }
}
