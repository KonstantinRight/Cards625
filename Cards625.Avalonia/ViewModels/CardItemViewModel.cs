using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.ViewModels;
public class CardItemViewModel : ViewModelBase
{
    [Inject]
    private readonly ICardStorage _cards = null!;
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    [Inject]
    private readonly ImageCache _imageCache = null!;
    public CardItemViewModel(Card card)
    {
        Card = card;
        _name = card.Name;        

        RenameCommand = ReactiveCommand.CreateFromTask(Rename);
        DeleteCommand = ReactiveCommand.CreateFromTask(Delete);
        ChangeCategoryCommand = ReactiveCommand.CreateFromTask(ChangeCategory);
        OpenCardCommand = ReactiveCommand.Create(() => { });
    }
    public async Task LoadImage(CancellationToken token)
    {
        var cached = _imageCache.GetPreview(Card.CardId);
        if (cached == null)
        {
            using var imageStream = new MemoryStream(Card.Image);
            Image = await Task.Run(() => Bitmap.DecodeToHeight(imageStream, Size * 2), token);

            _imageCache.SetPreview(Card.CardId, Image);
        }
        else
            Image = cached;
    }
    public Card Card { get; }
    private string _name;
    public string Name { get => _name; set { this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); Card.Name = value; } }

    public int Size { get => 100; }
    public Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
    private Bitmap? _image = null;

    public ICommand RenameCommand { get; }
    public ReactiveCommand<Unit, bool> DeleteCommand { get; }
    public ReactiveCommand<Unit, bool> ChangeCategoryCommand { get; }
    public ReactiveCommand<Unit, Unit> OpenCardCommand { get; }
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<ConfirmViewModel, bool?> ConfirmInteraction { get; } = new();
    public Interaction<ChangeCategoryViewModel, Category?> ChangeCategoryInteraction { get; } = new();
    public Interaction<string, Unit> AlertInteraction { get; } = new();
    private async Task Rename()
    {
        var old = Card.Name;
        var prompt = await PromptInteraction.Handle(new("Rename Card", "Card", "Rename", Card.Name));
        if (prompt != null && prompt != old)
        {
            Card.Name = prompt;
            try
            {
                _cards.Update(Card);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }
            Name = prompt;
        }
    }
    private async Task<bool> Delete()
    {
        var ask = await ConfirmInteraction.Handle(new($"Do you want to delete {Card.Name}?"));
        if (ask == true)
        {
            try
            {
                _cards.Remove(Card);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }
            return true;
        }
        return false;
    }
    private async Task<bool> ChangeCategory()
    {
        var categories = _categories.GetAll();
        var old = Card.Category;
        var category = await ChangeCategoryInteraction.Handle(new(categories.ToList(), Card.Category ?? categories.First()));
        if (category != null && category != old)
        {
            Card.Category = category;
            try
            {
                _cards.Update(Card);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }
            return true;
        }
        return false;
    }
}
