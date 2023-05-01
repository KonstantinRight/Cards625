using System;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Core.Database;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.ViewModels;
public class CategoryViewModel : ViewModelBase
{
    [Inject]
    private readonly CardsContext _context = null!;
    private readonly Action<CategoryViewModel>? _deleteCategory;
    public CategoryViewModel(Category category, Action<CategoryViewModel>? deleteCategory)
    {
        Category = category;
        _name = category.Name;

        _deleteCategory = deleteCategory;

        RenameCommand = ReactiveCommand.CreateFromTask(Rename);
        DeleteCommand = ReactiveCommand.CreateFromTask(Delete);
    }
    public Category Category { get; }
    private string _name;
    public string Name { get => _name; set { this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); Category.Name = value; } }
    public bool IsDisabled { get => _deleteCategory == null; }

    public Interaction<ConfirmViewModel, bool?> ConfirmInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public ICommand RenameCommand { get; }
    private async Task Rename()
    {
        var old = Category.Name;

        var prompt = await PromptInteraction.Handle(new("Rename Category", "Category", "Rename", Category.Name));
        if (prompt != null && prompt != old)
        {
            Category.Name = prompt;
            _context.Categories.Update(Category);
            await MainWindowViewModel.SaveChanges(_context);

            Name = prompt;
        }
    }
    public ICommand DeleteCommand { get; }
    private async Task Delete()
    {
        if (_deleteCategory == null)
            return;

        var ask = await ConfirmInteraction.Handle(new($"Do you want to delete {Category.Name}?"));
        if (ask == true)
        {
            _context.Categories.Remove(Category);
            await MainWindowViewModel.SaveChanges(_context);
           _deleteCategory(this);
        }
    }
}