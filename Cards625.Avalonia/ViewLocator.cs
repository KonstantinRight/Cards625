using System;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Cards625.Avalonia.Attributes;
using Cards625.Avalonia.ViewModels;

namespace Cards625.Avalonia;
public class ViewLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        var vm = data.GetType();
        var name = vm.FullName!.Replace("ViewModel", "View");
        Type? type = null;

        var viewAttr = vm.GetCustomAttribute(typeof(ViewAttribute), false) as ViewAttribute;
        if (viewAttr != null)
            type = viewAttr.View;
        else
            type = Type.GetType(name);

        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }

        return new TextBlock { Text = "Not Found: " + name };
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}