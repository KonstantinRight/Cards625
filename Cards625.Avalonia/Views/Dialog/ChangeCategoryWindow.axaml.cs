using System;
using Avalonia.Input;
using Avalonia.Controls;
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class ChangeCategoryWindow : ReactiveWindow<ChangeCategoryViewModel>
{
    public ChangeCategoryWindow()
    {
        InitializeComponent();

        var list = this.FindControl<ComboBox>("List");
        if (list != null)
            list.AttachedToVisualTree += (s, e) => list.Focus();

        this.WhenActivated(disposables => disposables.Add(ViewModel!.ChangeCategoryCommand.Subscribe(Close)));
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();

        base.OnKeyDown(e);
    }
}
