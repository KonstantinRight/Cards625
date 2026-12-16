using System.Windows.Input;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.Models;
public class Chip : ReactiveObject
{
    public string Name { get; }
    public bool IsChecked { get => _isChecked; set => this.RaiseAndSetIfChanged(ref _isChecked, value); }
    private bool _isChecked;
    public ICommand CheckCommand { get => ReactiveCommand.Create(() => IsChecked = !IsChecked );}

    public Chip(string name, bool isChecked = false)
    {
        Name = name;
        _isChecked = isChecked;
    }
}
