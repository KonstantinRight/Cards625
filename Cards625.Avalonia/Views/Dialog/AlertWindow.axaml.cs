using Avalonia.Controls;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AlertWindow : Window
{
    public AlertWindow()
    {
        InitializeComponent();

        DialogResponse<object?>.Register(this);
    }
}
