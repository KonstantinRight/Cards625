using System.Collections.Generic;

namespace Cards625.Avalonia.ViewModels.Quiz;
internal class QuestionTextViewModel : QuestionViewModelBase
{
    public string Name { get; }
    public QuestionTextViewModel(string name, IEnumerable<AnswerViewModelBase> answers) : base(answers)
    {
        Name = name;
    }
}
