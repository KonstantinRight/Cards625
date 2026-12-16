using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Cards625.Core.Models;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.ViewModels.Interfaces;

namespace Cards625.Avalonia.Utilities;
internal static class Utils
{
    public static async Task LoadImages(CancellationToken token, IEnumerable<IPreviewImage>? previews)
    {
        if (previews == null)
            return;

        foreach (var preview in previews)
        {
            if (!token.IsCancellationRequested)
                await preview.LoadImage(token);
        }
    }
    public static async Task<Bitmap> LoadImage(ImageCache imageCache, Card card, CancellationToken token)
    {
        Bitmap res;
        var cached = imageCache.GetPreview(card.CardId);
        if (cached == null)
        {
            using var imageStream = new MemoryStream(card.Image);
            res = await Task.Run(() => Bitmap.DecodeToHeight(imageStream, Consts.PreviewSize * 2), token);

            res = imageCache.SetPreview(card.CardId, res);
        }
        else
            res = cached;

        return res;
    }

    public static bool ValidateImage(byte[] imageData)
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
}
