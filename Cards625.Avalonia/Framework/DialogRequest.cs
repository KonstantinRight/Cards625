using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.ViewModels.Dialog;
using Cards625.Avalonia.Views.Dialog;
using Cards625.Core.Models;
using CommunityToolkit.Mvvm.Messaging;

namespace Cards625.Avalonia.Framework;
public class DialogRequest<TResponse>
{
    private Task<TResponse> _response = null!;
    public void SetResult(Task<TResponse> response)
    {
        _response = response;
    }
    protected Task<TResponse> GetResultAsync()
        => _response ?? throw new InvalidOperationException("No answer from observers");

    public static async Task<TResponse> GetAsync()
    {
        var response = WeakReferenceMessenger.Default.Send(new DialogRequest<TResponse>());
        return await response.GetResultAsync();
    }
    public static void Register(Window recipient, MessageHandler<object, DialogRequest<TResponse>> handler)
    {
        WeakReferenceMessenger.Default.Register(recipient, handler);
    }
    public static void Register<TWindow, TViewModel>(Window recipient)
        where TWindow : Window, new()
        where TViewModel : ViewModelBase, new()
    {
        WeakReferenceMessenger.Default.Register<DialogRequest<TResponse>>(recipient, (_, message) =>
        {
            var dialog = new TWindow();
            dialog.DataContext = new TViewModel();

            var result = dialog.ShowDialog<TResponse>(recipient);
            message.SetResult(result);
        });
    }
}

public class DialogRequest<TResponse, TInput> : DialogRequest<TResponse>
{
    private readonly TInput _input;
    public DialogRequest(TInput input)
    {
        _input = input;
    }

    public static new Task<TResponse> GetAsync()
    {
        throw new InvalidOperationException();
    }
    public static new void Register<TWindow, TViewModel>(Window recipient)
        where TWindow : Window, new()
        where TViewModel : ViewModelBase, new()
    {
        throw new InvalidOperationException();
    }

    public static async Task<TResponse> GetAsync(TInput input)
    {
        var response = WeakReferenceMessenger.Default.Send(new DialogRequest<TResponse, TInput>(input));
        return await response.GetResultAsync();
    }
    public static void Register<TWindow, TViewModel>(Window recipient, Func<TInput, TViewModel> constructor)
       where TWindow : Window, new()
       where TViewModel : ViewModelBase
    {
        WeakReferenceMessenger.Default.Register<DialogRequest<TResponse, TInput>>(recipient, (_, message) =>
        {
            var dialog = new TWindow();
            dialog.DataContext = constructor(message._input);

            var result = dialog.ShowDialog<TResponse>(recipient);
            message.SetResult(result);
        });
    }
}