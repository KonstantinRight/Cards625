using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using ReactiveUI;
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
        SwitchNameStateCommand = ReactiveCommand.Create(SwitchNameState);

        CloseCommand = ReactiveCommand.Create(Close);


        Categories.Insert(0, new(new() { Name = "No category" }, null));
        foreach (var category in _context.Categories)
            Categories.Add(new(category, DeleteCategory));

        SelectedCategory = Categories.First();

        this.WhenAnyValue(x => x.SelectedCategory, x => FilterCards(x.Category))
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.SelectedCards, out _selectedCards);
    }
    public CategoryViewModel SelectedCategory { get => _selectedCategory; set => this.RaiseAndSetIfChanged(ref _selectedCategory, value); }
    private CategoryViewModel _selectedCategory;
    public ObservableCollection<CardItemViewModel> SelectedCards { get => _selectedCards.Value; }
    private ObservableAsPropertyHelper<ObservableCollection<CardItemViewModel>> _selectedCards;

    public ObservableCollection<CategoryViewModel> Categories { get; } = new();

    public Interaction<AddCardViewModel, Card?> AddCardInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public static Interaction<AlertViewModel, Unit> AlertInteraction { get; } = new();
    public ICommand AddCategoryCommand { get; }
    private async Task AddCategory()
    {
        var name = await PromptInteraction.Handle(new("Add Category", "Category", "Add", string.Empty));
        if (name != null)
        {
            var category = new Category() { Name = name };
            _context.Categories.Add(category);
            
            if (await SaveChanges(_context))
                Categories.Add(new(category, DeleteCategory));
        }
    }
    private void DeleteCategory(CategoryViewModel category)
    {
        SelectedCategory = Categories.First();
        Categories.Remove(category);
    }

    public ICommand AddCardOnlineCommand { get; }
    private async Task AddCardOnline()
    {
        var card = await AddCardInteraction.Handle(new(isOnline: true, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        AddCard(card);
    }

    public ICommand AddCardOfflineCommand  { get; }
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
                SelectedCards.Add(CreateCard(card));
            }
        }
    }
    private ObservableCollection<CardItemViewModel> FilterCards(Category category)
    {
        IsCardOpen = false;
        var set = _context.Cards
            .Where(x => category.CategoryId != 0
                ? x.Category != null && category.CategoryId == x.Category.CategoryId
                : x.Category == null);

        return new (set.ToList().Select(x => CreateCard(x)));
    }

    private CardItemViewModel selectedCardViewModel;
    public bool IsShowName { get => _isShowName; set => this.RaiseAndSetIfChanged(ref _isShowName, value, nameof(IsShowName)); }
    private bool _isShowName = true;
    public bool IsCardOpen { get => _isCardOpen; set => this.RaiseAndSetIfChanged(ref _isCardOpen, value, nameof(IsCardOpen)); }

    private bool _isCardOpen;
    public Bitmap Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }

    private Bitmap _image;
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); }

    private string _name;
    public int Width { get => Image.PixelSize.Width; }
    public int Height { get => Image.PixelSize.Height; }

    private CardItemViewModel CreateCard(Card card)
    {
        var viewModel = new CardItemViewModel(card);
        viewModel.DeleteCommand.Subscribe((success) => DeleteCard(viewModel, success));
        viewModel.ChangeCategoryCommand.Subscribe((success) => DeleteCard(viewModel, success));
        viewModel.OpenCardCommand.Subscribe(_ => OpenCard(viewModel));
        return viewModel;
    }
    public ICommand OpenCardCommand  { get; }
    private void OpenCard(CardItemViewModel card)
    {
        Image?.Dispose();
        selectedCardViewModel = card;
        IsCardOpen = true;
        using var imageStream = new MemoryStream(card.Card.Image);
        Image = Bitmap.DecodeToHeight(imageStream, 500);
        Name = card.Name;
    }
    private void DeleteCard(CardItemViewModel card, bool success)
    {
        if (success)
            SelectedCards.Remove(card);

    }
    public ICommand CloseCommand  { get; }
    private void Close()
    {
        IsCardOpen = false;
    }

    public ICommand PreviousImageCommand  { get; }
    private void PreviousImage()
    {
        if (IsCardOpen)
        {
            var index = SelectedCards.IndexOf(selectedCardViewModel) - 1;
            if (index >= 0)
                OpenCardCommand.Execute(SelectedCards[index]);
        }
        else
        {
            OpenCardCommand.Execute(SelectedCards.Last());
        }
    }
    public ICommand NextImageCommand  { get; }
    private void NextImage()
    {
        if (IsCardOpen)
        {
            var index = SelectedCards.IndexOf(selectedCardViewModel) + 1;
            if (index < SelectedCards.Count)
                OpenCardCommand.Execute(SelectedCards[index]);
        }
        else
        {
            OpenCardCommand.Execute(SelectedCards.First());
        }
    }
    public ICommand PreviousCategoryCommand  { get; }
    private void PreviousCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) - 1;
        if (index >= 0)
            SelectedCategory = Categories[index];
    }
    public ICommand NextCategoryCommand  { get; }
    private void NextCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) + 1;
        if (index < Categories.Count)
            SelectedCategory = Categories[index];
    }
    public ICommand SwitchNameStateCommand  { get; }
    private void SwitchNameState()
    {
        if (IsCardOpen)
            IsShowName = !IsShowName;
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
