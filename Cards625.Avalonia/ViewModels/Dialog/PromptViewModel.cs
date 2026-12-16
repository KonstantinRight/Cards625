using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;

namespace Cards625.Avalonia.ViewModels.Dialog;
public class PromptViewModel : ViewModelBase
{
    public PromptViewModel(string header, string placeholder, string buttonText, string initialValue)
    {
        Text = initialValue;
        Header = header;
        Placeholder = placeholder;
        ButtonText = buttonText;

        this.WhenAnyValue(x => x.Text, string.IsNullOrWhiteSpace)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .ToProperty(this, x => x.IsFieldEmpty, out _isFieldEmpty);

        ApplyCommand = ReactiveCommand.Create(() => Text.Trim());
    }

    public string Text { get => _text; set => this.RaiseAndSetIfChanged(ref _text, value); }
    private string _text = null!;
    public bool IsFieldEmpty { get => _isFieldEmpty.Value; }

    private readonly ObservableAsPropertyHelper<bool> _isFieldEmpty;
    public string Header { get; }
    public string Placeholder { get; }
    public string ButtonText { get; }

    public ReactiveCommand<Unit, string> ApplyCommand { get; }
}
