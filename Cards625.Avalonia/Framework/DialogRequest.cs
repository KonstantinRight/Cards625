using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using ReactiveUI;

namespace Cards625.Avalonia.Framework;

public static class DialogRequest
{
    public static IDisposable Register<TWindow, TInput, TOutput>(Window recipient, Interaction<TInput, TOutput> interaction)
        where TWindow : Window, new()
        => interaction.RegisterHandler(async (InteractionContext<TInput, TOutput> interaction) =>
        {
            var dialog = new TWindow();
            dialog.DataContext = interaction.Input;

            var result = await dialog.ShowDialog<TOutput>(recipient);
            interaction.SetOutput(result);
        });

    public static IDisposable Register<TWindow, TInput, TOutput>(Interaction<TInput, TOutput> interaction)
        where TWindow : Window, new()
    {
        var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
        var window = lifetime?.MainWindow;
        if (lifetime == null || window == null)
            throw new InvalidOperationException("Main window is null");

        return Register<TWindow, TInput, TOutput>(window, interaction);
    }
}