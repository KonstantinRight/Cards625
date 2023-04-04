using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.Messaging;
using Cards625.Avalonia.Framework;
using Cards625.Core.Models;
using System.ComponentModel;

namespace Cards625.Avalonia.Views.Dialog;
public partial class AddCardWindow : Window
{
    public AddCardWindow()
    {
        InitializeComponent();
        DialogResponse<Card?>.Register(this);
        DialogRequest<string[]?>.Register(this, (s, message) =>
        {
            OpenFileDialog dialog = new OpenFileDialog();
            var file = dialog.ShowAsync((AddCardWindow)s);
            message.SetResult(file);
        });

        Closing += OnClose;
    }

    private void OnClose(object? sender, CancelEventArgs? e)
    {
        WeakReferenceMessenger.Default.UnregisterAll(this);
    }
}
