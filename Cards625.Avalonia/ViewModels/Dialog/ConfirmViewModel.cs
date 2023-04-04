using CommunityToolkit.Mvvm.Input;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.ViewModels.Dialog;
public partial class ConfirmViewModel : ViewModelBase
{
    public ConfirmViewModel(string text)
    {
        Text = text;
    }
    public string Text { get; }

    [RelayCommand]
    private void Ok()
    {
        DialogResponse<bool>.Send(true);
    }
    [RelayCommand]
    private void Cancel()
    {
        DialogResponse<bool>.Send(false);
    }
}