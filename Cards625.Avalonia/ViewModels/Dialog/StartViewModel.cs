using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Linq;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using DynamicData;
using DynamicData.Binding;
using ReactiveUI;
using Cards625.Core.Models;
using Cards625.Core.Services;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.Models;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class StartViewModel : ViewModelBase
{
    public enum Mode { Show }
    [Inject]
    private readonly ICategoryStorage _categoryStorage = null!;
    [Inject]
    private readonly ICardStorage _cardStorage = null!;
    public StartViewModel(Mode mode) : base()
    {
        _mode = mode;

        var categories = _categoryStorage.GetAll();
        foreach (var category in categories)
        {
            var chip = new Chip(category.Name, true);
            categoriesDictionary.Add(chip, category);
            Chips.Add(chip);
        }

        _creators = new()
        {
            { Mode.Show, async () =>
                {
                    var cards = _cardStorage.GetByCategories(categoriesDictionary.Where(x => x.Key.IsChecked).Select(x => x.Value));
                    var card = new CardShowViewModel(cards, IsShowingText, IsRandomized);
                    await card.Load();
                    return card;
                }
            }
        };

        StartCommand = ReactiveCommand.CreateFromTask<Unit, ViewModelBase>(async _ => await _creators[_mode]());

        Chips.ToObservableChangeSet()
              .AutoRefresh(x => x.IsChecked)
              .Do(_ => IsActive = Chips.Count(x => x.IsChecked) > 0)
              .Subscribe();
    }
    private Mode _mode;
    private Dictionary<Mode, Func<Task<ViewModelBase>>> _creators;
    private Dictionary<Chip, Category> categoriesDictionary = new();
    public ObservableCollection<Chip> Chips { get; } = new();

    public bool IsActive { get => _isActive; set => this.RaiseAndSetIfChanged(ref _isActive, value); }
    private bool _isActive;
    public bool IsRandomized { get => _isRandomized; set => this.RaiseAndSetIfChanged(ref _isRandomized, value); }
    private bool _isRandomized = true;
    public bool IsShowingText { get => _isShowingText; set => this.RaiseAndSetIfChanged(ref _isShowingText, value); }
    private bool _isShowingText = true;

    public ICommand SelectAllCommand { get => ReactiveCommand.Create(() => { foreach (var chip in Chips) chip.IsChecked = true; }); }
    public ICommand UnselectAllCommand { get => ReactiveCommand.Create(() => { foreach (var chip in Chips) chip.IsChecked = false; }); }
    public ReactiveCommand<Unit, ViewModelBase> StartCommand { get; }
}
