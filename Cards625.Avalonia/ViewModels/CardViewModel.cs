using System.IO;
using System.Reactive;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Core.Models;

namespace Cards625.Avalonia.ViewModels;
public class CardViewModel : ViewModelBase
{
    public CardViewModel()
    {
        CloseCommand = ReactiveCommand.Create(() => { });
    }
    public void ChangeCard(Card card)
    {
        Image?.Dispose();
        using var imageStream = new MemoryStream(card.Image);
        Image = Bitmap.DecodeToHeight(imageStream, 500);
        Name = card.Name;
    }

    public bool IsShowName { get => _isShowName; set => this.RaiseAndSetIfChanged(ref _isShowName, value, nameof(IsShowName)); }
    private bool _isShowName = true;
    public bool IsCardOpen { get => _isCardOpen; set => this.RaiseAndSetIfChanged(ref _isCardOpen, value, nameof(IsCardOpen)); }

    private bool _isCardOpen;
    public Bitmap? Image { get => _image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }

    private Bitmap? _image;
    public string? Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); }

    private string? _name;
    public int? Width { get => Image?.PixelSize.Width; }
    public int? Height { get => Image?.PixelSize.Height; }


    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
}
