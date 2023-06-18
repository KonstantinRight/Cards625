using System;
using System.Collections.Generic;
using ReactiveUI;

namespace Cards625.Avalonia.ViewModels.Quiz;
public abstract class QuestionViewModelBase : ViewModelBase, IDisposable
{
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
