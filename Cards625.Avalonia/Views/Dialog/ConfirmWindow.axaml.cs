using Avalonia.Controls;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.Views.Dialog;
public partial class ConfirmWindow : Window
{
    public ConfirmWindow()
    {
        InitializeComponent();

        DialogResponse<bool>.Register(this);
    }
}
