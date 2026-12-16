using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using DynamicData;
using DynamicData.Binding;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.ViewModels.Interfaces;

namespace Cards625.Avalonia.ViewModels;

public class ExplorerViewModel : ViewModelBase
{
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    [Inject]
    private readonly ICardStorage _cards = null!;
    [Inject]
    private readonly ApplicationSettings _applicationSettings = null!;
    [Inject]
    private readonly BindingService _bindingService = null!;
    public ExplorerViewModel()
    {
        UpdateTheme(_applicationSettings.Theme);

        SetThemeCommand = ReactiveCommand.Create<string, Unit>(SetTheme);

        AddCategoryCommand = ReactiveCommand.CreateFromTask(AddCategory);
        AddCardOnlineCommand = ReactiveCommand.CreateFromTask(AddCardOnline);
        AddCardOfflineCommand = ReactiveCommand.CreateFromTask(AddCardOffline);

        OpenCardCommand = ReactiveCommand.CreateFromTask<CardItemViewModel>(OpenCard);
        NextImageCommand = ReactiveCommand.CreateFromTask(NextImage);
        PreviousImageCommand = ReactiveCommand.CreateFromTask(PreviousImage);
        NextCategoryCommand = ReactiveCommand.Create(NextCategory);
        PreviousCategoryCommand = ReactiveCommand.Create(PreviousCategory);

        CloseCommand = ReactiveCommand.Create(Close);
        SwitchNameStateCommand = ReactiveCommand.Create(SwitchNameDisplay);
        ClipboardCopyCommand = ReactiveCommand.Create(ClipboardCopy);

        StartViewCommand = ReactiveCommand.Create(() => { });
        StartQuizCommand = ReactiveCommand.Create(() => { });

        Categories = new();
        Categories.ObserveCollectionChanges()
            .ObserveOn(RxSchedulers.MainThreadScheduler)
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
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .ToProperty(this, x => x.SelectedCards, out _selectedCards);

        this.WhenAnyValue(x => x.SelectedCards)
            .Where(cards => cards != null)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Do(LoadImages)
            .Subscribe();

        _bindingService.Accept(this);
    }

    private CancellationTokenSource? tokenSource;
    public CardViewModel? CardViewModel { get => _cardViewModel; private set => this.RaiseAndSetIfChanged(ref _cardViewModel, value); }
    private CardViewModel? _cardViewModel;

    public bool IsDefaultTheme { get => _isDefaultTheme; set => this.RaiseAndSetIfChanged(ref _isDefaultTheme, value); }
    public bool _isDefaultTheme;
    public bool IsLightTheme { get => _isLightTheme; set => this.RaiseAndSetIfChanged(ref _isLightTheme, value); }
    public bool _isLightTheme;
    public bool IsDarkTheme { get => _isDarkTheme; set => this.RaiseAndSetIfChanged(ref _isDarkTheme, value); }
    public bool _isDarkTheme;

    public ObservableCollection<CardItemViewModel> SelectedCards { get => _selectedCards.Value; }
    private ObservableAsPropertyHelper<ObservableCollection<CardItemViewModel>> _selectedCards;
    public ObservableCollection<CategoryViewModel> Categories { get; private set; }
    public CategoryViewModel SelectedCategory { get => _selectedCategory; set { if (value != null) this.RaiseAndSetIfChanged(ref _selectedCategory, value); } }
    private CategoryViewModel _selectedCategory;

    public Interaction<AddCardViewModel, Card?> AddCardInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<string, Unit> AlertInteraction { get; } = new();

    public ICommand SetThemeCommand { get; }

    public ICommand AddCategoryCommand { get; }
    public ICommand AddCardOnlineCommand { get; }
    public ICommand AddCardOfflineCommand { get; }

    public ICommand OpenCardCommand { get; }
    public ICommand CloseCommand { get; }
    public ICommand SwitchNameStateCommand { get; }
    public ICommand ClipboardCopyCommand { get; }
    public ICommand PreviousImageCommand { get; }
    public ICommand NextImageCommand { get; }
    public ICommand PreviousCategoryCommand { get; }
    public ICommand NextCategoryCommand { get; }
    public ReactiveCommand<Unit, Unit> StartViewCommand { get; }
    public ReactiveCommand<Unit, Unit> StartQuizCommand { get; }

    private CategoryViewModel CreateCategory(Category category)
    {
        var res = new CategoryViewModel(category);
        res.DeleteCommand
            .Where(success => success)
            .Subscribe(_ => DeleteCategory(res));
        return res;
    }
    private async Task <CardViewModel> CreateCard(CardItemViewModel cardItem)
    {
        var res = new CardViewModel(SelectedCards, _applicationSettings.IsShowingName);
        res.CloseCommand.Subscribe(_ => Close());
        
        await res.ChangeCard(cardItem);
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

        res.OpenCardCommand.Subscribe(async _ => await OpenCard(res));
        return res;
    }
    private ObservableCollection<CardItemViewModel> FilterCards(Category category)
    {
        CloseCard();
        return new(_cards.GetByCategory(category).Select(CreateCardItem));
    }
    private async void LoadImages(IEnumerable<CardItemViewModel> cards)
    {
        tokenSource?.Cancel();
        tokenSource = new();

        await Utilities.Utils.LoadImages(tokenSource.Token, cards.Cast<IPreviewImage>());
    }
    private void UpdateTheme(string variant)
    {
        IsDefaultTheme = false;
        IsLightTheme = false;
        IsDarkTheme = false;
        switch (variant)
        {
            case "Default":
                IsDefaultTheme = true;
                break;
            case "Light":
                IsLightTheme = true;
                break;
            case "Dark":
                IsDarkTheme = true;
                break;
        }
    }

    private Unit SetTheme(string variant)
    {
        UpdateTheme(variant);
        _applicationSettings.Theme = variant;
        return Unit.Default;
    }

    private async Task AddCategory()
    {
        var name = await PromptInteraction.Handle(new("Add Category", "Category", "Add", string.Empty));
        if (Categories.Any(x => x.Name == name))
        {
            await AlertInteraction.Handle("Category with this name already exists");
            return;
        }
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

    private Task AddCardOnline() => AddCard(online: true);

    private Task AddCardOffline() => AddCard(online: false);
    private async Task AddCard(bool online)
    {
        var card = await AddCardInteraction.Handle(new(isOnline: online, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        if (card != null)
        {
            var cardItem = CreateCardItem(card, true);
            if (card.Category == null 
                && SelectedCategory.Category.CategoryId == 0
                || (SelectedCategory.Category.CategoryId == card.Category!.CategoryId))
            {
                SelectedCards.Add(cardItem);
            }
            if (CardViewModel != null)
            {
                var category = Categories.FirstOrDefault(x => x.Category.CategoryId == card.Category!.CategoryId);
                if (category != null && category != SelectedCategory)
                    SelectedCategory = category;
                
                await OpenCard(SelectedCards.First(x => x.Card.CardId == card.CardId));
            }
        }
    }

    private async Task OpenCard(CardItemViewModel card)
    {
        CardViewModel = await CreateCard(card);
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
            await OpenCard(SelectedCards.Last());
    }
    private async Task NextImage()
    {
        if (CardViewModel != null)
            await CardViewModel.Next();
        else if (SelectedCards.Any())
            await OpenCard(SelectedCards.First());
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
    private void ClipboardCopy()
    {
        if (CardViewModel != null)
            CardViewModel.ClipboardCopyCommand.Execute(null);
    }
}
