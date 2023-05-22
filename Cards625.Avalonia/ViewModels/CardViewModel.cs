using System.IO;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using ReactiveUI;
using Cards625.Avalonia.Views;

namespace Cards625.Avalonia.ViewModels;
public class CardViewModel : ViewModelBase
{
    public CardViewModel(CardItemViewModel cardItem)
    {
        _cardItem = cardItem;

        CloseCommand = ReactiveCommand.Create(() => { });

        this.WhenAnyValue<CardViewModel, string, CardItemViewModel>(x => x.CardItem, x => x.Name)
            .ObserveOn(RxApp.MainThreadScheduler)
            .ToProperty(this, x => x.Name, out _name);
    }
    public async Task ChangeCard(CardItemViewModel cardItem)
    {
        CardItem = cardItem;
        var img = _image;
        Image = null;
        img?.Dispose();

        var h = (int)(MainWindow.Get().Height * 0.9);
        Image = await Task.Run(() =>
        {
            using var imageStream = new MemoryStream(cardItem.Card.Image);
            return Bitmap.DecodeToHeight(imageStream, h);
        });
    }

    public CardItemViewModel CardItem { get => _cardItem; private set => this.RaiseAndSetIfChanged(ref _cardItem, value); }
    private CardItemViewModel _cardItem;
    public bool IsShowName { get => _isShowName; set => this.RaiseAndSetIfChanged(ref _isShowName, value, nameof(IsShowName)); }
    private bool _isShowName = true;
    public Bitmap? Image { get => _image ?? CardItem.Image; set => this.RaiseAndSetIfChanged(ref _image, value, nameof(Image)); }

    private Bitmap? _image;
    public string Name { get => _name.Value; }
    private readonly ObservableAsPropertyHelper<string> _name;


    public ReactiveCommand<Unit, Unit> CloseCommand { get; }

    public void Dispose()
    {
        _image?.Dispose();
    }
}
