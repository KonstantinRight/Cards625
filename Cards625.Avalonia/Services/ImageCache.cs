using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Media.Imaging;

namespace Cards625.Avalonia.Services;
internal class ImageCache
{
    private readonly object sync = new();
    private Dictionary<int, Bitmap> PreviewCache { get; } = new();

    public Bitmap? GetPreview(int id)
    {
        lock (sync)
        {
            return PreviewCache.TryGetValue(id, out var value) ? value : null;
        }
    }
    public Bitmap SetPreview(int id, Bitmap value)
    {
        lock (sync)
        {
            if (PreviewCache.TryGetValue(id, out var existing))
            {
                value.Dispose();
                return existing;
            }

            PreviewCache.Add(id, value);
            return value;
        }
    }
    public void RemovePreview(int id)
    {
        lock (sync)
        {
            PreviewCache.Remove(id);
        }
    }

    private Dictionary<int, Bitmap> Cache { get; set; } = new();
    public Bitmap? GetImage(int id)
    {
        lock (sync)
        {
            return Cache.TryGetValue(id, out var value) ? value : null;
        }
    }
    public void SetImage(int id, Bitmap value)
    {
        lock (sync)
        {
            Cache[id] = value;
        }
    }
    public void ResetImagesExcept(IEnumerable<int> ids)
    {
        lock (sync)
        {
            var res = Cache.Where(x => ids.Contains(x.Key)).ToDictionary(x => x.Key, y => y.Value);
            foreach (var row in Cache.Where(x => !res.ContainsKey(x.Key)))
                row.Value.Dispose();

            Cache = res;
        }
    }
}
