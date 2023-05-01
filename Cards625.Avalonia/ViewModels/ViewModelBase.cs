using System;
using System.ComponentModel;
using System.Collections.Generic;
using Cards625.Avalonia.DependencyInjection;
using ReactiveUI;

namespace Cards625.Avalonia.ViewModels;
public class ViewModelBase : ReactiveObject
{
    private Dictionary<string, EventHandler<PropertyChangedEventArgs>> PropertyHandlers = new();
    public ViewModelBase()
    {
        DependencyFactory.InjectDependencies(this);
    }
}
