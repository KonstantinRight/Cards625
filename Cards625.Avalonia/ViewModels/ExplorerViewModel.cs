using System;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using ReactiveUI;
using DynamicData;
using DynamicData.Binding;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Services;

namespace Cards625.Avalonia.ViewModels;

public class ExplorerViewModel : ViewModelBase
{
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    [Inject]
    private readonly ICardStorage _cards = null!;
    [Inject]
    private readonly ApplicationSettings _applicationSettings = null!;
    public ExplorerViewModel()
    {
        AddCategoryCommand = ReactiveCommand.CreateFromTask(AddCategory);
        AddCardOnlineCommand = ReactiveCommand.CreateFromTask(AddCardOnline);
        AddCardOfflineCommand = ReactiveCommand.CreateFromTask(AddCardOffline);

        OpenCardCommand = ReactiveCommand.CreateFromTask<CardItemViewModel>(cardItem => OpenCard(cardItem, CardViewModel.ShuffleMode.Forward));
        NextImageCommand = ReactiveCommand.CreateFromTask(NextImage);
        PreviousImageCommand = ReactiveCommand.CreateFromTask(PreviousImage);
        NextCategoryCommand = ReactiveCommand.Create(NextCategory);
        PreviousCategoryCommand = ReactiveCommand.Create(PreviousCategory);

        CloseCommand = ReactiveCommand.Create(Close);
        SwitchNameStateCommand = ReactiveCommand.Create(SwitchNameDisplay);
        SwitchRandomOrderCommand = ReactiveCommand.Create(Reshuffle);

        Categories = new();
        Categories.ObserveCollectionChanges()
            .ObserveOn(RxApp.MainThreadScheduler)
            .Where(args => args.EventArgs.Action is
                NotifyCollectionChangedAction.Add or
                NotifyCollectionChangedAction.Remove or
                NotifyCollectionChangedAction.Reset)
            .Do(_ =>
            {
                if (Categories.Count == 1 && Categories[0].Name == "No Category")
                    Categories[0].IsDisabled = true;
                else
                    foreach (var category in Categories)
                        category.IsDisabled = false;
            })
            .Subscribe();

        Categories.AddRange(_categories.GetAll().Select(CreateCategory));

        _selectedCategory = Categories.First();

        this.WhenAnyValue(x => x.SelectedCategory, x => FilterCards(x.Category))
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.SelectedCards, out _selectedCards);

        this.WhenAnyValue(x => x.SelectedCards)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Do(_ => LoadImages())
            .Subscribe();
    }
    private CancellationTokenSource? tokenSource;
    public CardViewModel? CardViewModel { get => _cardViewModel; private set => this.RaiseAndSetIfChanged(ref _cardViewModel, value); }
    private CardViewModel? _cardViewModel;

    public bool IsRandomOrder { get => _isRandomOrder; set => this.RaiseAndSetIfChanged(ref _isRandomOrder, value); }
    public bool _isRandomOrder;
    public ObservableCollection<CardItemViewModel> SelectedCards { get => _selectedCards.Value; }
    private ObservableAsPropertyHelper<ObservableCollection<CardItemViewModel>> _selectedCards;
    public ObservableCollection<CategoryViewModel> Categories { get; private set; }
    public CategoryViewModel SelectedCategory { get => _selectedCategory; set { if (value != null) this.RaiseAndSetIfChanged(ref _selectedCategory, value); } }
    private CategoryViewModel _selectedCategory;

    public Interaction<AddCardViewModel, Card?> AddCardInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<string, Unit> AlertInteraction { get; } = new();

    public ICommand AddCategoryCommand { get; }
    public ICommand AddCardOnlineCommand { get; }
    public ICommand AddCardOfflineCommand { get; }

    public ICommand OpenCardCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand SwitchNameStateCommand { get; }
    public ICommand SwitchRandomOrderCommand { get; }
    public ICommand PreviousImageCommand { get; }
    public ICommand NextImageCommand { get; }
    public ICommand PreviousCategoryCommand { get; }
    public ICommand NextCategoryCommand { get; }

    private CategoryViewModel CreateCategory(Category category)
    {
        var res = new CategoryViewModel(category);
        res.DeleteCommand
            .Where(success => success)
            .Subscribe(_ => DeleteCategory(res));
        return res;
    }
    private CardViewModel CreateCard(CardItemViewModel cardItem, CardViewModel.ShuffleMode shuffleMode)
    {
        var res = new CardViewModel(cardItem, SelectedCards, _applicationSettings.IsShowingName, shuffleMode);
        res.CloseCommand.Subscribe(_ => Close());
        return res;
    }
    private void CloseCard()
    {
        CardViewModel?.Dispose();
        CardViewModel = null;
    }
    private CardItemViewModel CreateCardItem(Card card)
        => CreateCardItem(card, false);
    private CardItemViewModel CreateCardItem(Card card, bool loadImage)
    {
        var res = new CardItemViewModel(card);
        if (loadImage)
            Task.Run(async () => await res.LoadImage(CancellationToken.None));

        res.DeleteCommand
            .Where(success => success)
            .Subscribe(_ => DeleteCard(res));

        res.ChangeCategoryCommand
            .Where(success => success)
            .Subscribe(_ => DeleteCard(res));

        res.OpenCardCommand.Subscribe(async _ => await OpenCard(res, CardViewModel.ShuffleMode.Forward));
        return res;
    }
    private ObservableCollection<CardItemViewModel> FilterCards(Category category)
    {
        CloseCard();
        return new(_cards.GetByCategory(category).Select(CreateCardItem));
    }
    private async void LoadImages()
    {
        tokenSource?.Cancel();
        tokenSource = new();
        var token = tokenSource.Token;
        foreach (var card in SelectedCards)
        {
            if (!token.IsCancellationRequested)
                await card.LoadImage(token);
        }
    }

    private async Task AddCategory()
    {
        var name = await PromptInteraction.Handle(new("Add Category", "Category", "Add", string.Empty));
        if (name != null)
        {
            var category = new Category() { Name = name };
            try
            {
                _categories.Add(category);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }

            Categories.Add(CreateCategory(category));
        }
    }
    private void DeleteCategory(CategoryViewModel category)
    {
        Categories.Remove(category);
        if (!Categories.Any())
            Categories.AddRange(_categories.GetAll().Select(CreateCategory));

        SelectedCategory = Categories.First();
    }

    private async Task AddCardOnline()
    {
        var card = await AddCardInteraction.Handle(new(isOnline: true, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        AddCard(card);
    }

    private async Task AddCardOffline()
    {
        var card = await AddCardInteraction.Handle(new(isOnline: false, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        AddCard(card);
    }
    private void AddCard(Card? card)
    {
        if (card != null)
        {
            if (card.Category == null && SelectedCategory.Category.CategoryId == 0
                || (SelectedCategory.Category.CategoryId == card.Category?.CategoryId))
            {
                SelectedCards.Add(CreateCardItem(card, true));
            }
        }
    }

    private async Task OpenCard(CardItemViewModel card, CardViewModel.ShuffleMode shuffleMode)
    {
        CardViewModel = CreateCard(card, shuffleMode);
        await CardViewModel.ChangeCard(card);
    }
    private void DeleteCard(CardItemViewModel card)
    {
        SelectedCards.Remove(card);
    }
    private void Close()
        => CloseCard();

    private async Task PreviousImage()
    {
        if (CardViewModel != null)
            await CardViewModel.Previous();
        else if (SelectedCards.Any())
            await OpenCard(SelectedCards.Last(), CardViewModel.ShuffleMode.Backward);
    }
    private async Task NextImage()
    {
        if (CardViewModel != null)
            await CardViewModel.Next();
        else if (SelectedCards.Any())
            await OpenCard(SelectedCards.First(), CardViewModel.ShuffleMode.Forward);
    }
    private void PreviousCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) - 1;
        if (index >= 0)
            SelectedCategory = Categories[index];
    }
    private void NextCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) + 1;
        if (index < Categories.Count)
            SelectedCategory = Categories[index];
    }
    private void SwitchNameDisplay()
    {
        if (CardViewModel != null)
        {
            _applicationSettings.IsShowingName = !_applicationSettings.IsShowingName;
            CardViewModel.IsShowingName = _applicationSettings.IsShowingName;
        }
    }
    private void Reshuffle()
    {
        IsRandomOrder = !IsRandomOrder;
        _applicationSettings.IsRandomOrder = IsRandomOrder;

        if (IsRandomOrder)
            CardViewModel?.Shuffle(CardViewModel.ShuffleMode.Default);
        else
            CardViewModel?.ResetShuffle();
    }
}