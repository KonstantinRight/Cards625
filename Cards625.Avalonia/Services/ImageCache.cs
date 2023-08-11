using System.Collections.Generic;
using System.Linq;
using Avalonia.Media.Imaging;

namespace Cards625.Avalonia.Services;
internal class ImageCache
{
    private Dictionary<int, Bitmap> PreviewCache { get; } = new();

    public Bitmap? GetPreview(int id)
        => PreviewCache.ContainsKey(id) ? PreviewCache[id] : null;
    public void SetPreview(int id, Bitmap value)
        => PreviewCache.Add(id, value);
    public void RemovePreview(int id)
        => PreviewCache.Remove(id);

    private Dictionary<int, Bitmap> Cache { get; set; } = new();
    public Bitmap? GetImage(int id)
        => Cache.ContainsKey(id) ? Cache[id] : null;
    public void SetImage(int id, Bitmap value)
        => Cache.Add(id, value);
    public void ResetImagesExcept(IEnumerable<int> ids)
    {
        var res = Cache.Where(x => ids.Contains(x.Key)).ToDictionary(x => x.Key, y => y.Value);
        foreach (var row in Cache.Where(x => !res.ContainsKey(x.Key)))
            row.Value.Dispose();

        Cache = res;
    }
}
