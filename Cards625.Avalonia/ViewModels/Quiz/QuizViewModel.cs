using System;
using System.IO;
using System.Linq;
using System.Reactive;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Avalonia.Media.Imaging;
using Cards625.Core.Models;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Utilities;
using Cards625.Avalonia.ViewModels.Interfaces;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Avalonia.Services;

namespace Cards625.Avalonia.ViewModels.Quiz;
public class QuizViewModel : ViewModelBase, IDisposable
{
    [Inject]
    private readonly BindingService _bindingService = null!;

    private readonly IReadOnlyList<Card> _cards;
    private readonly short _optionsNumber;
    private readonly AnswerMode _mode;

    private static Random random = new Random();
    public enum AnswerMode { Text, Image }
    public QuizViewModel(IReadOnlyList<Card> cards, short optionsNumber, AnswerMode mode)
    {
        _cards = cards.OrderBy(a => random.Next()).ToList();
        _optionsNumber = (short)(optionsNumber - 1);
        _mode = mode;

        enumerator = _cards.GetEnumerator();

        CloseCommand = ReactiveCommand.Create(() => { });
        
        _bindingService.Accept(this);
    }

    private CancellationTokenSource? imageTokenSource;
    private CancellationTokenSource? clickTokenSource;
    private bool isActive = true;

    public ReactiveCommand<Unit, Unit> CloseCommand { get; }
    private IEnumerator<Card> enumerator;

    public QuestionViewModelBase Question { get => _question; set => this.RaiseAndSetIfChanged(ref _question, value); }
    private QuestionViewModelBase _question = null!;
    
    public async Task Next()
    {
        if (Question != null)
        {
            Question.Dispose();
        }

        enumerator.MoveNext();
        var card = enumerator.Current;
        if (card ==  null)
        {
            CloseCommand.Execute().Subscribe();
            return;
        }

        Question = await CreateQuestion(card);

        isActive = true;
    }
    private async Task<QuestionViewModelBase> CreateQuestion(Card card)
    {
        var answers = GetAnswers(card);

        QuestionViewModelBase question = _mode switch
        {
            AnswerMode.Text => new QuestionImageViewModel(GetBitmap(card), answers),
            AnswerMode.Image => new QuestionTextViewModel(card.Name, answers),
            _ => throw new InvalidOperationException()
        };

        imageTokenSource?.Cancel();
        imageTokenSource = new();

        await Utils.LoadImages(imageTokenSource.Token, answers.Where(x => x is IPreviewImage).Cast<IPreviewImage>());

        return question;
    }
    private Bitmap GetBitmap(Card card)
    {
        var h = (int)(MainWindow.Get().Height * 0.9);
        using var imageStream = new MemoryStream(card.Image);
        return Bitmap.DecodeToHeight(imageStream, h);
    }
    private IEnumerable<AnswerViewModelBase> GetAnswers(Card card)
    {
        var cards = _cards.OrderBy(x => random.Next()).ToList();
        cards.Remove(card);

        var options = cards.Take(Math.Clamp(_optionsNumber, 0, cards.Count)).ToList();
        options.Add(card);
        options = options.OrderBy(x => random.Next()).ToList();

        List<AnswerViewModelBase> answers = _mode switch
        {
            AnswerMode.Text => options.Select(x => new AnswerTextViewModel(x.Name, x == card)).Cast<AnswerViewModelBase>().ToList(),
            AnswerMode.Image => options.Select(x => new AnswerImageViewModel(x, x == card)).Cast<AnswerViewModelBase>().ToList(),
            _ => throw new NotImplementedException($"Unkown AnswerMode {_mode}")
        };

        var correct = answers.First(x => x.Correct);
        foreach (var answer in answers)
        {
            if (answer.Correct)
                answer.ClickCommand.Subscribe(async _ =>
                {
                    clickTokenSource?.Cancel();
                    if (isActive)
                    {
                        clickTokenSource = new();
                        isActive = false;
                        answers.ForEach(x => x.IsActive = false);
                        try
                        {
                            await Task.Delay(2000, clickTokenSource.Token);
                        }
                        catch (TaskCanceledException) { }
                        await Next();
                    }
                });
            else
                answer.ClickCommand.Subscribe(_ =>
                {
                    correct.ClickCommand.Execute().Subscribe();
                });
        }

        return answers;
    }

    public void Dispose()
    {
        Question.Dispose();
    }
}
