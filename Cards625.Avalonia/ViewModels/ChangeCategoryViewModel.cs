using Cards625.Avalonia.Framework;
using Cards625.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using System.Linq;

namespace Cards625.Avalonia.ViewModels;
public partial class ChangeCategoryViewModel : ViewModelBase
{
    public ChangeCategoryViewModel(IReadOnlyCollection<Category> categories, Category lastCategory)
    {
        Categories = categories;
        SelectedCategory = lastCategory;
    }

    [ObservableProperty]
    private Category selectedCategory;
    public IReadOnlyCollection<Category> Categories { get; }

    [RelayCommand]
    private void ChangeCategory()
    {
        DialogResponse<Category>.Send(SelectedCategory);
    }
}
