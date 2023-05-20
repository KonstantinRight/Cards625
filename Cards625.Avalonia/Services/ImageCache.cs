using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace Cards625.Avalonia.Services;
internal class ImageCache
{
    private Dictionary<int, Bitmap> cache { get; } = new();

    public Bitmap? Get(int id)
        => cache.ContainsKey(id) ? cache[id] : null;
    public void Set(int id, Bitmap value)
    {
        cache.Add(id, value);
    }
}
