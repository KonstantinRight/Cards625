using Avalonia.Controls;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.Views.Dialog;
public partial class PromptWindow : Window
{
    public PromptWindow()
    {
        InitializeComponent();

        DialogResponse<string>.Register(this);
    }
}
