using System.Threading;
using System.Threading.Tasks;

namespace Cards625.Avalonia.ViewModels.Interfaces;
internal interface IPreviewImage
{
    Task LoadImage(CancellationToken token);
}
