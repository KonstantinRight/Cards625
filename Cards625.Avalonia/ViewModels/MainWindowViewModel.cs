using System;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Threading.Tasks;
using ReactiveUI;
using DynamicData.Binding;
using Cards625.Core.Database;
using Cards625.Core.Models;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    [Inject]
    private readonly CardsContext _context = null!;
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

        Categories.ObserveCollectionChanges()
            .Where(args => args.EventArgs.Action is 
                NotifyCollectionChangedAction.Add or
                NotifyCollectionChangedAction.Remove or 
                NotifyCollectionChangedAction.Reset)
            .Do(_ => 
            {
                var isEnabled = Categories.Count > 1; 
                foreach (var category in Categories) 
                    category.IsDisabled = !isEnabled; 
            })
            .Subscribe();

        foreach (var category in _context.Categories)
            Categories.Add(CreateCategory(category));

        _selectedCategory = Categories.First();

        this.WhenAnyValue(x => x.SelectedCategory, x => FilterCards(x.Category))
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.SelectedCards, out _selectedCards);

        this.WhenAnyValue<MainWindowViewModel, bool, CardItemViewModel?>(x => x.SelectedCard, x => x != null)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.IsCardOpen, out _isCardOpen);
    }
    public CardViewModel CardViewModel { get; }

    public bool IsCardOpen { get => _isCardOpen.Value; }
    private ObservableAsPropertyHelper<bool> _isCardOpen;
    public CardItemViewModel? SelectedCard { get => _selectedCard; set => this.RaiseAndSetIfChanged(ref _selectedCard, value, nameof(SelectedCard)); }
    private CardItemViewModel? _selectedCard;
    public ObservableCollection<CardItemViewModel> SelectedCards { get => _selectedCards.Value; }
    private ObservableAsPropertyHelper<ObservableCollection<CardItemViewModel>> _selectedCards;
    public ObservableCollection<CategoryViewModel> Categories { get; } = new();
    public CategoryViewModel SelectedCategory { get => _selectedCategory; set => this.RaiseAndSetIfChanged(ref _selectedCategory, value); }
    private CategoryViewModel _selectedCategory;

    public Interaction<AddCardViewModel, Card?> AddCardInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public static Interaction<AlertViewModel, Unit> AlertInteraction { get; } = new();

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
    {
        var res = new CardItemViewModel(card);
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
        var set = _context.Cards.Where(x => category.CategoryId != 0
                ? x.Category != null && category.CategoryId == x.Category.CategoryId
                : x.Category == null);

        return new(set.ToList().Select(x => CreateCardItem(x)));
    }

    private async Task AddCategory()
    {
        var name = await PromptInteraction.Handle(new("Add Category", "Category", "Add", string.Empty));
        if (name != null)
        {
            var category = new Category() { Name = name };
            _context.Categories.Add(category);

            if (await SaveChanges(_context))
                Categories.Add(CreateCategory(category));
        }
    }
    private void DeleteCategory(CategoryViewModel category)
    {
        SelectedCategory = Categories.First();
        Categories.Remove(category);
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
                SelectedCards.Add(CreateCardItem(card));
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

    public static async Task<bool> SaveChanges(CardsContext ctx)
    {
        try
        {
            await ctx.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            await AlertInteraction.Handle(new(ex.Message));
            return false;
        }
    }
}