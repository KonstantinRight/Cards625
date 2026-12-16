using System.Collections.Generic;
using Avalonia.Media.Imaging;

namespace Cards625.Avalonia.ViewModels.Quiz;
internal class QuestionImageViewModel : QuestionViewModelBase
{
    public override Bitmap? Image { get; }
    public QuestionImageViewModel(Bitmap bitmap, IEnumerable<AnswerViewModelBase> answers) : base(answers)
    {
        Image = bitmap;
    }
    public override void Dispose()
    {
        base.Dispose();
        Image?.Dispose();
    }
}
