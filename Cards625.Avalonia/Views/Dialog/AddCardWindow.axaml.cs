using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.ReactiveUI;
using Avalonia.Platform.Storage;
using ReactiveUI;
using Cards625.Avalonia.ViewModels.Dialog;
using Avalonia.Controls;
using Avalonia.Input;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AddCardWindow : ReactiveWindow<AddCardViewModel>
{
    public AddCardWindow()
    {
        InitializeComponent();

        this.WhenActivated(x =>
        {
            if (ViewModel!.IsOnline)
                this.FindControl<TextBox>("Url")?.Focus();
            else
                this.FindControl<TextBox>("Name")?.Focus();
        });

        this.WhenActivated(x => x(ViewModel!.FileInteraction.RegisterHandler(ShowFileDialog)));
        this.WhenActivated(x => x(ViewModel!.ReturnCommand.Subscribe(Close!)));
        this.WhenActivated(x => x(ViewModel!.AlertInteraction.RegisterHandler(this.ShowMessage)));
        
        Closed += (s, e) => ViewModel?.Dispose();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();

        base.OnKeyDown(e);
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
