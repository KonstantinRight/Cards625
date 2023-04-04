using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.ViewModels.Dialog;
public partial class PromptViewModel : ViewModelBase
{
    public PromptViewModel(string header, string placeholder, string buttonText, string initialValue)
    {
        text = initialValue;
        Header = header;
        Placeholder = placeholder;
        ButtonText = buttonText;
        Subscribe(nameof(Text), (_, e) => IsFieldNotEmpty = !string.IsNullOrWhiteSpace(Text));
    }

    [ObservableProperty]
    private string text = null!;
    [ObservableProperty]
    private bool isFieldNotEmpty = false;
    public string Header { get; }
    public string Placeholder { get; }
    public string ButtonText { get; }

    [RelayCommand]
    private void Apply()
    {
        DialogResponse<string>.Send(Text);
    }
}