using System;
using Avalonia.Controls;

namespace Cards625.Avalonia.Attributes;
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class ViewAttribute : Attribute
{
    protected ViewAttribute() { }

    public Type View { get; protected init; } = null!;
}

public class ViewGenericAttribute<T> : ViewAttribute where T : UserControl
{
    public ViewGenericAttribute()
    {
        View = typeof(T);
    }
}