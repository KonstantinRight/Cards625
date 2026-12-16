using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using ReactiveUI.Avalonia.Reactive;
using Avalonia.Platform.Storage;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.ViewModels.Dialog;
using Avalonia.Controls;
using Avalonia.Input;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AddCardWindow : ReactiveWindow<AddCardViewModel>
{
    public AddCardWindow()
    {
        InitializeComponent();

        this.WhenActivated((ReactiveUI.Primitives.Reactive.Disposables.ContainerDisposable _) =>
        {
            if (ViewModel!.IsOnline)
                this.FindControl<TextBox>("Url")?.Focus();
            else
                this.FindControl<TextBox>("CardName")?.Focus();
        });

        this.WhenActivated(disposables => disposables.Add(ViewModel!.FileInteraction.RegisterHandler(this.ShowCardDialog)));
        this.WhenActivated(disposables => disposables.Add(ViewModel!.ReturnCommand.Subscribe(Close!)));
        this.WhenActivated(disposables => disposables.Add(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
        
        Closed += (s, e) => ViewModel?.Dispose();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();

        base.OnKeyDown(e);
    }
}
