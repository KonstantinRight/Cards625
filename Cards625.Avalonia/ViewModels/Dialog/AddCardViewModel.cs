using System;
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
            if (!await Validate())
            {
                Send(null);
                return;
            }

            picture = await _httpClient!.GetByteArrayAsync(Url);
        }
        else
        {
            if (!System.IO.File.Exists(Path))
            {
                Send(null);
                return; 
            }
            try
            {
                var bitmap = new Bitmap(Path);
            }
            catch (ArgumentException)
            {
                Send(null);
                return;
            }
            picture = System.IO.File.ReadAllBytes(Path);
        }
        Send(new Card() { Category = SelectedCategory, Image = picture, Name = Name });
    }

    private async Task<bool> Validate()
    {
        var response = await _httpClient!.SendAsync(new HttpRequestMessage(HttpMethod.Head, Url));
        return response?.Content.Headers.ContentType?.MediaType?
            .StartsWith("image/", StringComparison.OrdinalIgnoreCase) ?? false;
    }
    private void Send(Card? card)
    {
        if (card?.Category!.CategoryId == 0)
            card.Category = null;

        DialogResponse<Card?>.Send(card);
    }
}
