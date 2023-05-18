using System;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia;
public static class Extensions
{
    public static async Task ShowMessage(this IControl view, InteractionContext<string, Unit> handler)
    {
        await view.ShowMessage(handler.Input);
        handler.SetOutput(Unit.Default);
    }
    public static async Task ShowMessage(this IControl view, string message)
    {
        if (view is Window window)
        {
            var dialog = new AlertWindow();
            dialog.DataContext = new AlertViewModel(message);

            await dialog.ShowDialog<Unit>(window);
        }
        else if (view is UserControl control)
        {
            await control.Parent!.ShowMessage(message);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
}
