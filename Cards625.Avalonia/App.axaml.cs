using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.Views;
using Cards625.Core.Database;
using Cards625.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Cards625.Avalonia;
public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Line below is needed to remove Avalonia data validation.
            // Without this line you will get duplicate validations from both Avalonia and CT
            ExpressionObserver.DataValidators.RemoveAll(x => x is DataAnnotationsValidationPlugin);

            var ctx = new CardsContext();
            ctx.Database.Migrate();            

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(ctx),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}