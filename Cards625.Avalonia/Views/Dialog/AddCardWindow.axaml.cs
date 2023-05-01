using System;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.ReactiveUI;
using ReactiveUI;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Framework;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AddCardWindow : ReactiveWindow<AddCardViewModel>
{
    public AddCardWindow()
    {
        InitializeComponent();

        this.WhenActivated(x => x(ViewModel!.FileInteraction.RegisterHandler(ShowFileDialog)));
        this.WhenActivated(x => x(DialogRequest.Register<AlertWindow, AlertViewModel, Unit>(ViewModel!.AlertInteraction)));

        this.WhenActivated(x => x(ViewModel!.AddCardCommand.Subscribe(Close!)));
    }

    private async Task ShowFileDialog(InteractionContext<Unit, string[]?> interaction)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        var file = await dialog.ShowAsync(this);
        interaction.SetOutput(file);
    }
}
