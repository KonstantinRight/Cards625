using System;
using System.IO;
using System.Web;
using System.Net.Http;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Windows.Input;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Core.Services;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class AddCardViewModel : ViewModelBase
{
    [Inject]
    private readonly HttpClient _httpClient = null!;
    [Inject]
    private readonly ICardStorage _cards = null!;
    public AddCardViewModel(bool isOnline, IReadOnlyCollection<Category> categories, Category initialCategory)
    {
        _selectedCategory = initialCategory;
        Categories = categories;

        IsOnline = isOnline;

        var name = this
            .WhenAnyValue(x => x.Name, x => x.Url, x => x.Path, (name, url, path) => string.IsNullOrWhiteSpace(name)
                                                                                    ||  (string.IsNullOrWhiteSpace(url) &&
                                                                                         string.IsNullOrWhiteSpace(path)))
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.AreFieldsEmpty, out _areFieldsEmpty);
        
        OpenFileCommand = ReactiveCommand.Create(OpenFile);
        AddCardCommand = ReactiveCommand.CreateFromTask(AddCard);
        ReturnCommand = ReactiveCommand.Create<Card?, Card?>(Return);
    }
    public bool IsOnline { get; }
    public IReadOnlyCollection<Category> Categories { get; }
    private CancellationTokenSource TokenSource { get; } = new();

    private string? _url;
    private string? _path;
    private string _name = null!;
    private Category _selectedCategory;
    private ObservableAsPropertyHelper<bool> _areFieldsEmpty;
    private bool _isBusy;
    public string? Url { get => _url; set => this.RaiseAndSetIfChanged(ref _url, value, nameof(Url)); }
    public string? Path { get => _path; set => this.RaiseAndSetIfChanged(ref _path, value, nameof(Path)); }
    public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); }
    public Category SelectedCategory { get => _selectedCategory; set => this.RaiseAndSetIfChanged(ref _selectedCategory, value, nameof(SelectedCategory)); }
    public bool AreFieldsEmpty { get => _areFieldsEmpty.Value; }
    public bool IsBusy { get => _isBusy; set => this.RaiseAndSetIfChanged(ref _isBusy, value); }

    public Interaction<Unit, IStorageFile?> FileInteraction { get; } = new();
    public Interaction<string, Unit> AlertInteraction { get; } = new();
    public ReactiveCommand<Card?, Card?> ReturnCommand  { get; }
    public ICommand OpenFileCommand  { get; }
    private async Task OpenFile()
    {
        var file = await FileInteraction.Handle(Unit.Default);
        if (file == null)
            return;

        Path = HttpUtility.UrlDecode(file.Path.AbsolutePath);
        Name = System.IO.Path.GetFileNameWithoutExtension(file.Name);
    }
    public ICommand AddCardCommand  { get; }
    private async Task AddCard()
    {
        IsBusy = true;
        byte[] picture;
        var token = TokenSource.Token;

        try
        {
            try
            {
                if (IsOnline)
                {
                    picture = await _httpClient!.GetByteArrayAsync(Url, token);
                }
                else
                {
                    if (!File.Exists(Path))
                    {
                        await AlertInteraction.Handle("File not found");
                        return;
                    }
                    picture = await File.ReadAllBytesAsync(Path, token);
                }
            }
            catch (OperationCanceledException) 
            {
                await ReturnCommand.Execute(null);
                return;
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
                return;
            }

            if (token.IsCancellationRequested)
            {
                await ReturnCommand.Execute(null);
                return;
            }

            if (ValidateImage(picture))
            {
                var card = new Card() { Category = SelectedCategory, Image = picture, Name = Name };
                try
                {
                    _cards.Add(card);
                }
                catch (Exception ex)
                {
                    await AlertInteraction.Handle(ex.Message);
                    return;
                }
            
                await ReturnCommand.Execute(card);
            }
            else
            {
                await AlertInteraction.Handle("Failed to load the image");
                return;
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
    private Card? Return(Card? card) => card;
    private bool ValidateImage(byte[] imageData)
    {
        try
        {
            using var ms = new MemoryStream(imageData);
            var bitmap = new Bitmap(ms);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        TokenSource.Cancel();
        TokenSource.Dispose();
    }
}
