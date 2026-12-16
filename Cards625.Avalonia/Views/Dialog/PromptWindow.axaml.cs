using System;
using Avalonia.Input;
using Avalonia.Controls;
using ReactiveUI.Avalonia.Reactive;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia.Views.Dialog;
public partial class PromptWindow : ReactiveWindow<PromptViewModel>
{
    public PromptWindow()
    {
        InitializeComponent();

        var prompt = this.FindControl<TextBox>("Prompt");
        if (prompt != null)
            prompt.AttachedToVisualTree += (s, e) => prompt.Focus();

        this.WhenActivated(disposables => disposables.Add(ViewModel!.ApplyCommand.Subscribe(Close)));
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();

        base.OnKeyDown(e);
    }
}
