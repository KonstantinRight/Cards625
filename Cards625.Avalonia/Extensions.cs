using System;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia.Controls;
using ReactiveUI;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Avalonia.ViewModels.Dialog;

namespace Cards625.Avalonia;
public static class Extensions
{
    public static async Task ShowMessage(this Control view, InteractionContext<string, Unit> handler)
    {
        await view.ShowMessage(handler.Input);
        handler.SetOutput(Unit.Default);
    }
    public static async Task ShowMessage(this Control view, string message)
    {
        if (view is Window window)
        {
            var dialog = new AlertWindow();
            dialog.DataContext = new AlertViewModel(message);

            await dialog.ShowDialog<Unit>(window);
        }
        else if (view is UserControl control)
        {
            await ((UserControl)control.Parent!).ShowMessage(message);
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    public static IDisposable Register<TWindow, TInput, TOutput>(this Control view, Window recipient, Interaction<TInput, TOutput> interaction)
        where TWindow : Window, new()
        => interaction.RegisterHandler(async (InteractionContext<TInput, TOutput> interaction) =>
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
}
