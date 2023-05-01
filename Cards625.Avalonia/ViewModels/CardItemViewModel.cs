using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Core.Database;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.ViewModels;
public class CardItemViewModel : ViewModelBase
{
    [Inject]
    private CardsContext _context = null!;
    public CardItemViewModel(Card card)
    {
        Card = card;
        _name = card.Name;

        using var imageStream = new MemoryStream(Card.Image);
        Image = Bitmap.DecodeToHeight(imageStream, 300);


        RenameCommand = ReactiveCommand.CreateFromTask(Rename);
        DeleteCommand = ReactiveCommand.CreateFromTask(Delete);
        ChangeCategoryCommand = ReactiveCommand.CreateFromTask(ChangeCategory);
        OpenCardCommand = ReactiveCommand.Create(() => { });
    }
    public Card Card { get; }
    private string _name;
    public string Name { get => _name; set { this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); Card.Name = value; } }

    public Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
    private Bitmap? _image = null;

    public ICommand RenameCommand { get; }
    public ReactiveCommand<Unit, bool> DeleteCommand { get; }
    public ReactiveCommand<Unit, bool> ChangeCategoryCommand { get; }
    public ReactiveCommand<Unit, Unit> OpenCardCommand { get; }
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<ConfirmViewModel, bool?> ConfirmInteraction { get; } = new();
    public Interaction<ChangeCategoryViewModel, Category?> ChangeCategoryInteraction { get; } = new();
    private async Task Rename()
    {
        var old = Card.Name;
        var prompt = await PromptInteraction.Handle(new("Rename Card", "Card", "Rename", Card.Name));
        if (prompt != null && prompt != old)
        {
            Card.Name = prompt;
            _context.Cards.Update(Card);
            await MainWindowViewModel.SaveChanges(_context);
            Name = prompt;
        }
    }
    private async Task<bool> Delete()
    {
        var ask = await ConfirmInteraction.Handle(new($"Do you want to delete {Card.Name}?"));
        if (ask == true)
        {
            _context.Cards.Remove(Card);
            await MainWindowViewModel.SaveChanges(_context);
            return true;
        }
        return false;
    }
    private async Task<bool> ChangeCategory()
    {
        var categories = _context.Categories;
        var old = Card.Category;
        var category = await ChangeCategoryInteraction.Handle(new(categories.ToList(), Card.Category ?? categories.First()));
        if (category != null && category != old)
        {
            if (category.CategoryId == 0)
                Card.Category = null;
            else
                Card.Category = category;

            await MainWindowViewModel.SaveChanges(_context);
            return true;
        }
        return false;
    }
}
