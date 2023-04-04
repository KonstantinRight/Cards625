using Avalonia.Interactivity;
using CommunityToolkit.Mvvm.Input;
using Cards625.Core.Models;

namespace Cards625.Avalonia.ViewModels;
public partial class CategoryViewModel : ViewModelBase
{
    public CategoryViewModel(Category category, IAsyncRelayCommand<CategoryViewModel> rename, IAsyncRelayCommand<CategoryViewModel> delete)
    {
        Category = category;
        _name = category.Name;

        RenameCommand = rename;
        DeleteCommand = delete;
    }
    public Category Category { get; }
    private string _name;
    public string Name { get => _name; set { SetProperty(ref _name, value, nameof(Name)); Category.Name = value; } }

    public IAsyncRelayCommand<CategoryViewModel> RenameCommand { get; }
    public IAsyncRelayCommand<CategoryViewModel> DeleteCommand { get; }

    public CategoryViewModel This { get => this; }
}
