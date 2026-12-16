using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Core.Models;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Core.Database;
using Cards625.Core.Services;

namespace Cards625.Avalonia.ViewModels;
public class CategoryViewModel : ViewModelBase
{
    [Inject]
    private readonly ICategoryStorage _categories = null!;
    public CategoryViewModel(Category category)
    {
        Category = category;
        _name = category.Name;

        RenameCommand = ReactiveCommand.CreateFromTask(Rename);
        DeleteCommand = ReactiveCommand.CreateFromTask(Delete);
    }
    public Category Category { get; }
    public string Name { get => _name; set { this.RaiseAndSetIfChanged(ref _name, value, nameof(Name)); Category.Name = value; } }
    private string _name;
    public bool IsDisabled { get => _isDisabled; set => this.RaiseAndSetIfChanged(ref _isDisabled, value, nameof(IsDisabled)); }
    private bool _isDisabled = false;

    public Interaction<ConfirmViewModel, bool?> ConfirmInteraction { get; } = new();
    public Interaction<PromptViewModel, string?> PromptInteraction { get; } = new();
    public Interaction<string, Unit> AlertInteraction { get; } = new();
    public ICommand RenameCommand { get; }
    private async Task Rename()
    {
        var old = Category.Name;

        var prompt = await PromptInteraction.Handle(new("Rename Category", "Category", "Rename", Category.Name));
        if (prompt != null && prompt != old)
        {
            Category.Name = prompt;
            try
            {
                _categories.Update(Category);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }

            Name = prompt;
        }
    }
    public ReactiveCommand<Unit, bool> DeleteCommand { get; }
    private async Task<bool> Delete()
    {
        var ask = await ConfirmInteraction.Handle(new($"Do you want to delete {Category.Name}?"));
        if (ask == true)
        {
            try
            {
                _categories.Remove(Category);
            }
            catch (Exception ex)
            {
                await AlertInteraction.Handle(ex.Message);
            }
            return true;
        }
        return false;
    }
}
