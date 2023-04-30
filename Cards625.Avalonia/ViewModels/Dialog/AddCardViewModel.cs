using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media.Imaging;
using Cards625.Core.Models;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.DialogParameters;

namespace Cards625.Avalonia.ViewModels.Dialog;
public partial class AddCardViewModel : ViewModelBase
{
    private readonly HttpClient? _httpClient;
    private AddCardViewModel()
    {
        Subscribe(nameof(Name), CheckEmptyFields);
    }
    public AddCardViewModel(bool isOnline, IReadOnlyCollection<Category> categories, Category initialCategory)
        : this()
    {
        Categories = categories;
        _httpClient = ServiceLocator.Get<HttpClient>();
        selectedCategory = initialCategory;

        IsOnline = isOnline;
        Subscribe(nameof(Url), CheckEmptyFields);
    }
    public bool IsOnline { get; }
    public IReadOnlyCollection<Category> Categories { get; }
    [ObservableProperty]
    private string? url;
    [ObservableProperty]
    private string? path;
    [ObservableProperty]
    private string name = null!;
    [ObservableProperty]
    private Category selectedCategory;
    [ObservableProperty]
    private bool areFieldsEmpty = true;

    private void CheckEmptyFields(object sender, PropertyChangedEventArgs e)
    {
        AreFieldsEmpty = (IsOnline ? string.IsNullOrWhiteSpace(Url) : string.IsNullOrWhiteSpace(Path))
            || string.IsNullOrWhiteSpace(Name);
    }

    [RelayCommand]
    private async Task OpenFile()
    {
        var files = await DialogRequest<string[]?>.GetAsync();
        if (files == null)
            return;

        var file = files.First();
        Path = file;
        Name = System.IO.Path.GetFileNameWithoutExtension(file);
    }
    [RelayCommand]
    private async Task AddCard()
    {
        byte[] picture;
        if (IsOnline)
        {
            try
            {
                picture = await _httpClient!.GetByteArrayAsync(Url);
            }
            catch (Exception ex)
            {
                await DialogRequest<object?, AlertParameters>.GetAsync(new(ex.Message));
                Send(null);
                return;
            }
        }
        else
        {
            if (!File.Exists(Path))
            {
                await DialogRequest<object?, AlertParameters>.GetAsync(new("File not found"));
                Send(null);
                return; 
            }
            picture = File.ReadAllBytes(Path);
        }

        if (ValidateImage(picture))
            Send(new Card() { Category = SelectedCategory, Image = picture, Name = Name });
        else
        {
            await DialogRequest<object?, AlertParameters>.GetAsync(new("Failed to load the image"));
            Send(null);
            return;
        }
    }

    public bool ValidateImage(byte[] imageData)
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

    private void Send(Card? card)
    {
        if (card?.Category!.CategoryId == 0)
            card.Category = null;

        DialogResponse<Card?>.Send(card);
    }
}
