using System;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using ReactiveUI;
using DynamicData;
using DynamicData.Binding;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    [Inject]
    private readonly ICardStorage _cards = null!;
    public MainWindowViewModel()
    {
        AddCategoryCommand = ReactiveCommand.CreateFromTask(AddCategory);
        AddCardOnlineCommand = ReactiveCommand.CreateFromTask(AddCardOnline);
        AddCardOfflineCommand = ReactiveCommand.CreateFromTask(AddCardOffline);

        OpenCardCommand = ReactiveCommand.Create<CardItemViewModel>(OpenCard);
        NextImageCommand = ReactiveCommand.Create(NextImage);
        PreviousImageCommand = ReactiveCommand.Create(PreviousImage);
        NextCategoryCommand = ReactiveCommand.Create(NextCategory);
        PreviousCategoryCommand = ReactiveCommand.Create(PreviousCategory);

        CloseCommand = ReactiveCommand.Create(Close);

        CardViewModel = CreateCard();

        Categories = new();
        Categories.ObserveCollectionChanges()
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
            .Do(_ => LoadImages())
            .Subscribe();

        this.WhenAnyValue<MainWindowViewModel, bool, CardItemViewModel?>(x => x.SelectedCard, x => x != null)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.IsCardOpen, out _isCardOpen);
    }
    private CancellationTokenSource? tokenSource;
    public CardViewModel CardViewModel { get; }

    public bool IsCardOpen { get => _isCardOpen.Value; }
    private ObservableAsPropertyHelper<bool> _isCardOpen;
    public CardItemViewModel? SelectedCard { get => _selectedCard; set => this.RaiseAndSetIfChanged(ref _selectedCard, value, nameof(SelectedCard)); }
    private CardItemViewModel? _selectedCard;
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
    public ICommand AddCardOfflineCommand  { get; }

    public ICommand OpenCardCommand { get; }
    public ICommand CloseCommand { get; }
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
    private CardViewModel CreateCard()
    {
        var res = new CardViewModel();
        res.CloseCommand.Subscribe(_ => Close());
        return res;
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
        
        res.OpenCardCommand.Subscribe(_ => OpenCard(res));
        return res;
    }
    private ObservableCollection<CardItemViewModel> FilterCards(Category category)
    {
        SelectedCard = null;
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

    private void OpenCard(CardItemViewModel card)
    {
        SelectedCard = card;
        CardViewModel.ChangeCard(card.Card);
    }
    private void DeleteCard(CardItemViewModel card)
    {
        SelectedCards.Remove(card);
    }
    private void Close()
    {
        SelectedCard = null;
    }

    private void PreviousImage()
    {
        if (SelectedCard != null)
        {
            var index = SelectedCards.IndexOf(SelectedCard) - 1;
            if (index >= 0)
                OpenCardCommand.Execute(SelectedCards[index]);
        }
        else
        {
            OpenCardCommand.Execute(SelectedCards.Last());
        }
    }
    private void NextImage()
    {
        if (SelectedCard != null)
        {
            var index = SelectedCards.IndexOf(SelectedCard) + 1;
            if (index < SelectedCards.Count)
                OpenCardCommand.Execute(SelectedCards[index]);
        }
        else
        {
            OpenCardCommand.Execute(SelectedCards.First());
        }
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
}