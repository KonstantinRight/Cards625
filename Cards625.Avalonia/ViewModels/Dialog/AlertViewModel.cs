using CommunityToolkit.Mvvm.Input;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.ViewModels.Dialog;
public partial class AlertViewModel : ViewModelBase
{
    public AlertViewModel(string text)
    {
        Text = text;
    }
    public string Text { get; }

    [RelayCommand]
    private void Ok()
    {
        DialogResponse<object?>.Send(null);
    }
}