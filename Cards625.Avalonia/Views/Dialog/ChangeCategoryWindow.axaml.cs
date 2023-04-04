using Avalonia.Controls;
using Cards625.Avalonia.Framework;
using Cards625.Core.Models;

namespace Cards625.Avalonia.Views.Dialog;
public partial class ChangeCategoryWindow : Window
{
    public ChangeCategoryWindow()
    {
        InitializeComponent();
        DialogResponse<Category>.Register(this);
    }
}
