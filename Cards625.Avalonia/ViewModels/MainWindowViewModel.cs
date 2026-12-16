using System;
using System.Reactive.Linq;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.ViewModels.Quiz;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    [Inject]
    private readonly BindingService _bindingService = null!;
    public BindingService Bindings { get => _bindingService; }
    public MainWindowViewModel()
    {
        _page = CreateExplorer();
    }
    public ViewModelBase Page { get => _page; set => this.RaiseAndSetIfChanged(ref _page, value); }
    private ViewModelBase _page;

    public Interaction<StartViewModel, ViewModelBase?> StartInteraction { get; } = new();
    public Interaction<StartViewModel, ViewModelBase?> QuizInteraction { get; } = new();

    private ExplorerViewModel CreateExplorer()
    {
        var res = new ExplorerViewModel();
        res.StartViewCommand.Subscribe(async _ =>
        {
             var card = await StartInteraction.Handle(new(StartViewModel.Mode.Show)) as CardViewModel;
             if (card == null)
                 return;

             card.CloseCommand.Subscribe(_ => { Page = CreateExplorer(); card.Dispose(); });
             Page = card;
        });
        res.StartQuizCommand.Subscribe(async _ =>
        {
            var quiz = await QuizInteraction.Handle(new(StartViewModel.Mode.Quiz)) as QuizViewModel;
            if (quiz == null)
                return;

            quiz.CloseCommand.Subscribe(_ => { Page = CreateExplorer(); quiz.Dispose(); });
            Page = quiz;
        });
        return res;
    }
}
