using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.Utilities;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.ViewModels.Interfaces;

namespace Cards625.Avalonia.ViewModels.Quiz;
internal class AnswerImageViewModel : AnswerViewModelBase, IPreviewImage
{
    [Inject]
    private readonly ImageCache _imageCache = null!;

    public AnswerImageViewModel(Card card, bool isCorrect) : base(isCorrect)
    {
        _card = card;
        _color = Brushes.Transparent;
    }
    private Card _card;
    
    public Bitmap? Image { get => _image; private set => this.RaiseAndSetIfChanged(ref _image, value); }
    private Bitmap? _image;

    public async Task LoadImage(CancellationToken token)
    {
        Image = await Utils.LoadImage(_imageCache, _card, token);
    }
}
