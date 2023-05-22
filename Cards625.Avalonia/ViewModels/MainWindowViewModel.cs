namespace Cards625.Avalonia.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    public MainWindowViewModel()
    {
        Page = new ExplorerViewModel();
    }
    public ViewModelBase Page { get; set; }
}