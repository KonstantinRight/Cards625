using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using System.Collections.Generic;
using Avalonia.ReactiveUI;
using Avalonia.Platform.Storage;
using ReactiveUI;
using Cards625.Avalonia.Framework;
using Cards625.Avalonia.ViewModels.Dialog;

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

    private async Task ShowFileDialog(InteractionContext<Unit, IStorageFile?> interaction)
    {
        var file = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions() 
        {
            Title = "Open Card", 
            AllowMultiple = false, 
            FileTypeFilter = new FilePickerFileType[] { FilePickerFileTypes.ImageAll, FilePickerFileTypes.All } 
        });
        interaction.SetOutput(file.FirstOrDefault());
    }
}
