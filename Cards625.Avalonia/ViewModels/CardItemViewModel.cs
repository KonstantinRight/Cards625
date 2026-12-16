using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reactive;
using System.Reactive.Linq;
using System.Windows.Input;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.Utilities;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.ViewModels.Interfaces;

namespace Cards625.Avalonia.ViewModels;
public class CardItemViewModel : ViewModelBase, IPreviewImage
{
    [Inject]
    private readonly ICardStorage _cards = null!;
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    [Inject]
    private readonly ImageCache _imageCache = null!;
    [Inject]
    private readonly HttpClient _httpClient = null!;
    public CardItemViewModel(Card card)
    {
        Card = card;
        _name = card.Name;        

        ChangeCardOnlineCommand = ReactiveCommand.CreateFromTask(ChangeCardOnline);
        ChangeCardOfflineCommand = ReactiveCommand.CreateFromTask(ChangeCardOffline);
        RenameCommand = ReactiveCommand.CreateFromTask(Rename);
        DeleteCommand = ReactiveCommand.CreateFromTask(Delete);
        ChangeCategoryCommand = ReactiveCommand.CreateFromTask(ChangeCategory);
        OpenCardCommand = ReactiveCommand.Create(() => { });
    }
    public async Task LoadImage(CancellationToken token)
    {
        Image = await Utils.LoadImage(_imageCache, Card, token);
    }
    public Card Card { get; }
    private string _name;
    public string Name { get => _name; set { this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); Card.Name = value; } }

    public int Size { get => Consts.PreviewSize; }
    public Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }
    private Bitmap? _image = null;

    public ICommand RenameCommand { get; }
    public ReactiveCommand<Unit, bool> DeleteCommand { get; }
    public ReactiveCommand<Unit, bool> ChangeCategoryCommand { get; }
    public ICommand ChangeCardOnlineCommand { get; }
    public ICommand ChangeCardOfflineCommand { get; }
    public ReactiveCommand<Unit, Unit> OpenCardCommand { get; }
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<ConfirmViewModel, bool?> ConfirmInteraction { get; } = new();
    public Interaction<ChangeCategoryViewModel, Category?> ChangeCategoryInteraction { get; } = new();
    public Interaction<Unit, IStorageFile?> FileInteraction { get; } = new();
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
    private async Task ChangeCardOnline()
    {
        try
        {
            var prompt = await PromptInteraction.Handle(new("Load image", "URL", "Change", string.Empty));
            if (prompt != null)
            {
                var image = await _httpClient!.GetByteArrayAsync(prompt);
                await ChangeCard(image);
            }
        }
        catch (Exception ex)
        {
            await AlertInteraction.Handle(ex.Message);
        }
    }
    private async Task ChangeCardOffline()
    {
        try
        {
            var file = await FileInteraction.Handle(Unit.Default);
            if (file == null)
                return;
        
            await using (var stream = await file.OpenReadAsync())
            {
                using var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);

                await ChangeCard(memoryStream.ToArray());
            }
        }
        catch (Exception ex)
        {
            await AlertInteraction.Handle(ex.Message);
        }
    }
    private async Task ChangeCard(byte[] image)
    {
        if (Utils.ValidateImage(image))
        {
            Card.Image = image;
            _cards.Update(Card);

            _imageCache.RemovePreview(Card.CardId);
            await LoadImage(default);
        }
        else
        {
            await AlertInteraction.Handle("Failed to load the image");
            return;
        }
    }
}
