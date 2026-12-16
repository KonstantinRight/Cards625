using System;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI.Binding.Reactive;
using ReactiveUI.Reactive;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;
using Avalonia.Platform.Storage;
using ReactiveUI.Avalonia.Reactive;

namespace Cards625.Avalonia;
public static class Extensions
{
    public static async Task ShowMessage(this Control view, IInteractionContext<string, Unit> handler)
    {
        await view.ShowMessage(handler.Input);
        handler.SetOutput(Unit.Default);
    }
    public static async Task ShowMessage(this Control view, string message)
    {
        var window = (Window)TopLevel.GetTopLevel(view)!;
        var dialog = new AlertWindow();
        dialog.DataContext = new AlertViewModel(message);

        await dialog.ShowDialog<Unit>(window);
    }
    public static IDisposable Register<TWindow, TInput, TOutput>(this Control view, Window recipient, Interaction<TInput, TOutput> interaction)
        where TWindow : Window, new()
        => interaction.RegisterHandler(async (IInteractionContext<TInput, TOutput> interaction) =>
        {
            var dialog = new TWindow();
            dialog.DataContext = interaction.Input;

            var result = await dialog.ShowDialog<TOutput>(recipient);
            interaction.SetOutput(result);
        });

    public static IDisposable Register<TWindow, TInput, TOutput>(this Control view, Interaction<TInput, TOutput> interaction)
        where TWindow : Window, new()
    {
        return view.Register<TWindow, TInput, TOutput>(MainWindow.Get(), interaction);
    }

    public static async Task ShowCardDialog(this Control view, IInteractionContext<Unit, IStorageFile?> interaction)
    {
        var window = TopLevel.GetTopLevel(view);
        var file = await window!.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions()
        {
            Title = "Open Card",
            AllowMultiple = false,
            FileTypeFilter = new FilePickerFileType[] { FilePickerFileTypes.ImageAll, FilePickerFileTypes.All }
        });
        interaction.SetOutput(file.FirstOrDefault());
    }
}
