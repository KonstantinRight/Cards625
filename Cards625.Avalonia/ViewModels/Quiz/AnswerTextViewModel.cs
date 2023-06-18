namespace Cards625.Avalonia.ViewModels.Quiz;
internal class AnswerTextViewModel : AnswerViewModelBase
{
    public string Name { get; }
    public AnswerTextViewModel(string name, bool isCorrect) : base(isCorrect)
    {
        Name = name;
    }
}
