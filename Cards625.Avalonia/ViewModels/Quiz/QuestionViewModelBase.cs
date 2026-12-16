using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels.Quiz;
public abstract class QuestionViewModelBase : ViewModelBase, IDisposable
{
    public virtual Bitmap? Image => null;
    public virtual string? Name => null;
    public QuestionViewModelBase(IEnumerable<AnswerViewModelBase> answers)
    {
        _answers = answers;
    }

    public IEnumerable<AnswerViewModelBase> Answers { get => _answers; set => this.RaiseAndSetIfChanged(ref _answers, value); }
    private IEnumerable<AnswerViewModelBase> _answers;

    public virtual void Dispose()
    {
        foreach (var answer in Answers) 
        {
            answer.Dispose();
        }
    }
}
