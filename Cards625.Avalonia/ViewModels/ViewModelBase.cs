using Cards625.Avalonia.DependencyInjection;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels;
public class ViewModelBase : ReactiveObject
{
    public ViewModelBase()
    {
        DependencyFactory.InjectDependencies(this);
    }
}
