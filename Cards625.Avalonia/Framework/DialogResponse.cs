using Avalonia.Controls;
using CommunityToolkit.Mvvm.Messaging;

namespace Cards625.Avalonia.Framework;
public class DialogResponse<T>
{
    public T Value { get; }
    public DialogResponse(T value)
    {
        Value = value;
    }
    public static void Send(T value)
    {
        WeakReferenceMessenger.Default.Send(new DialogResponse<T>(value));
    }
    public static void Register(Window sender)
    {
        WeakReferenceMessenger.Default.Register<DialogResponse<T>>(sender, (o, message) =>
        {
            ((Window)o).Close(message.Value);
        });
    }
}