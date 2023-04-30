using System.ComponentModel;
using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Cards625.Avalonia.DependencyInjection;

namespace Cards625.Avalonia.ViewModels;
public class ViewModelBase : ObservableObject
{
    private Dictionary<string, EventHandler<PropertyChangedEventArgs>> PropertyHandlers = new();
    public ViewModelBase()
    {
        PropertyChanged += Handle;

        DependencyFactory.InjectDependencies(this);
    }
    private void Handle(object sender, EventArgs e)
    {
        if (e is PropertyChangedEventArgs propertyChanged
            && !string.IsNullOrEmpty(propertyChanged.PropertyName)
            && PropertyHandlers.ContainsKey(propertyChanged.PropertyName))
        {
            PropertyHandlers[propertyChanged.PropertyName](sender, propertyChanged);
        }
    }
    protected void Subscribe(string property, EventHandler<PropertyChangedEventArgs> handler)
    {
        PropertyHandlers.Add(property, handler);
    }

    protected T GetValue<T>(string propertyName)
    {
        return (T)GetType().GetProperty(propertyName).GetValue(this, null);
    }
}
