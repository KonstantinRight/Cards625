using System.IO;
using System.Linq;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cards625.Avalonia.Framework;
using Cards625.Core.Database;
using Cards625.Core.Models;
using Cards625.Avalonia.DialogParameters;
using Cards625.Avalonia.DependencyInjection;

namespace Cards625.Avalonia.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [Inject]
    CardsContext _context = null!;
    public MainWindowViewModel()
    {
        Categories.Insert(0, new(new() { Name = "No category" }, null, null));
        foreach (var category in _context.Categories)
            Categories.Add(new(category, RenameCategoryCommand, DeleteCategoryCommand));

        SelectedCategory = Categories.First();
        SelectedCards = FilterCards(SelectedCategory.Category);
        Subscribe(nameof(SelectedCategory), (s, e) 
            => SelectedCards = FilterCards(GetValue<CategoryViewModel>(e.PropertyName).Category));
    }
    [ObservableProperty]
    private CategoryViewModel selectedCategory;
    [ObservableProperty]
    private ObservableCollection<CardItemViewModel> selectedCards;

    public ObservableCollection<CategoryViewModel> Categories { get; } = new();

    [RelayCommand]
    private async Task AddCategory()
    {
        var name = await DialogRequest<string?, PromptParameters>.GetAsync(new("Add Category", "Category", "Add", string.Empty));
        if (name != null)
        {
            var category = new Category() { Name = name };
            _context.Categories.Add(category);
            
            if (await SaveChanges(_context))
                Categories.Add(new(category, RenameCategoryCommand, DeleteCategoryCommand));
        }
    }

    [RelayCommand]
    private async Task AddCardOnline()
    {
        var card = await DialogRequest<Card, AddCardParameters>.GetAsync(new(true, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        await AddCard(card);
    }
    [RelayCommand]
    private async Task AddCardOffline()
    {
        var card = await DialogRequest<Card, AddCardParameters>.GetAsync(new(false, Categories.Select(x => x.Category).ToList(), SelectedCategory.Category));
        await AddCard(card);
    }
    private async Task AddCard(Card? card)
    {
        if (card != null)
        {
            _context.Cards.Add(card);
            if (!await SaveChanges(_context))
                return;

            if (SelectedCategory == null)
                return;

            if (card.Category == null && SelectedCategory.Category.CategoryId == 0
                || (SelectedCategory.Category.CategoryId == card.Category?.CategoryId))
            {
                SelectedCards.Add(new(card, RenameCardCommand, DeleteCardCommand, ChangeCategoryCommand, OpenCardCommand));
            }
        }
    }
    private ObservableCollection<CardItemViewModel> FilterCards(Category category)
    {
        IsCardOpen = false;
        return new(_context.Cards
            .Where(x => category.CategoryId != 0
                ? x.Category != null && category.CategoryId == x.Category.CategoryId
                : x.Category == null)
            .Select(x => new CardItemViewModel(x, RenameCardCommand, DeleteCardCommand, ChangeCategoryCommand, OpenCardCommand)));
    }

    [RelayCommand]
    private async Task RenameCategory(CategoryViewModel category)
    {
        var old = category.Name;
        var prompt = await DialogRequest<string?, PromptParameters>.GetAsync(new("Rename Category", "Category", "Rename", category.Name));
        if (prompt != null && prompt != old)
        {
            category.Name = prompt;
            _context.Categories.Update(category.Category);
            await SaveChanges(_context);
        }
    }
    [RelayCommand]
    private async Task DeleteCategory(CategoryViewModel category)
    {
        var ask = await DialogRequest<bool?, ConfirmParameters>.GetAsync(new($"Do you want to delete {category.Name}?"));
        if (ask == true)
        {
            SelectedCategory = Categories.First();
            Categories.Remove(category);
            _context.Categories.Remove(category.Category);
            await SaveChanges(_context);
        }
    }
    [RelayCommand]
    private async Task RenameCard(CardItemViewModel card)
    {
        var old = card.Name;
        var prompt = await DialogRequest<string?, PromptParameters>.GetAsync(new("Rename Card", "Card", "Rename", card.Name));
        if (prompt != null && prompt != old)
        {
            card.Name = prompt;
            _context.Cards.Update(card.Card);
            await SaveChanges(_context);
        }
    }
    [RelayCommand]
    private async Task DeleteCard(CardItemViewModel card)
    {
        var ask = await DialogRequest<bool?, ConfirmParameters>.GetAsync(new($"Do you want to delete {card.Name}?"));
        if (ask == true)
        {
            SelectedCards.Remove(card);
            _context.Cards.Remove(card.Card);
            await SaveChanges(_context);
        }
    }
    [RelayCommand]
    private async Task ChangeCategory(CardItemViewModel card)
    {
        var old = card.Card.Category ?? Categories.First().Category;
        var category = await DialogRequest<Category?, ChangeCategoryParameters>.GetAsync(new(Categories.Select(x => x.Category).ToList(), card.Card.Category ?? Categories.First().Category));
        if (category != null && category != old)
        {
            if (category.CategoryId == 0)
                card.Card.Category = null;
            else
                card.Card.Category = category;

            SelectedCards.Remove(card);
            await SaveChanges(_context);
        }
    }

    private CardItemViewModel selectedCardViewModel;
    [ObservableProperty]
    private bool isShowName = true;
    [ObservableProperty]
    private bool isCardOpen;
    [ObservableProperty]
    private Bitmap _image;
    [ObservableProperty]
    private string _name;
    public int Width { get => Image.PixelSize.Width; }
    public int Height { get => Image.PixelSize.Height; }
    [RelayCommand]
    private void OpenCard(CardItemViewModel card)
    {
        Image?.Dispose();
        selectedCardViewModel = card;
        IsCardOpen = true;
        using var imageStream = new MemoryStream(card.Card.Image);
        Image = Bitmap.DecodeToHeight(imageStream, 500);
        Name = card.Name;
    }
    [RelayCommand]
    private void Close()
    {
        IsCardOpen = false;
    }

    [RelayCommand]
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
    [RelayCommand]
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
    [RelayCommand]
    private void PreviousCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) - 1;
        if (index >= 0)
            SelectedCategory = Categories[index];
    }
    [RelayCommand]
    private void NextCategory()
    {
        var index = Categories.IndexOf(SelectedCategory) + 1;
        if (index < Categories.Count)
            SelectedCategory = Categories[index];
    }
    [RelayCommand]
    private void SwitchNameState()
    {
        if (IsCardOpen)
            IsShowName = !IsShowName;
    }

    private async Task<bool> SaveChanges(CardsContext ctx)
    {
        try
        {
            await ctx.SaveChangesAsync();
            return true;
        }
        catch (System.Exception ex)
        {
            await DialogRequest<object?, AlertParameters>.GetAsync(new(ex.Message));
            return false;
        }
    }
}
