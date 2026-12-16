using System.Reactive;
using System.Collections.Generic;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class ChangeCategoryViewModel : ViewModelBase
{
    public ChangeCategoryViewModel(IReadOnlyCollection<Category> categories, Category lastCategory)
    {
        Categories = categories;
        _selectedCategory = lastCategory;

        ChangeCategoryCommand = ReactiveCommand.Create(() => SelectedCategory);
    }

    public Category SelectedCategory { get => _selectedCategory; set => this.RaiseAndSetIfChanged(ref _selectedCategory, value, nameof(SelectedCategory)); }
    private Category _selectedCategory;
    public IReadOnlyCollection<Category> Categories { get; }

    public ReactiveCommand<Unit, Category> ChangeCategoryCommand { get; }
}
