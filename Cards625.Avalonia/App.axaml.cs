using System;
using System.Net.Http;
using Microsoft.EntityFrameworkCore;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Cards625.Avalonia.Views;
using Cards625.Avalonia.Services;
using Cards625.Avalonia.ViewModels;
using Cards625.Avalonia.DependencyInjection;
using Cards625.Core.Database;
using Cards625.Core.Services;

namespace Cards625.Avalonia;
public partial class App : Application
{
    const uint ThousandBytes = 1024;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void RegisterDependencies()
    {
        var ctx = new CardsContext();
        ctx.Database.Migrate();
        DependencyFactory.Register(ctx);

        var handler = new SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(10)
        };
        var httpClient = new HttpClient(handler);
        httpClient.MaxResponseContentBufferSize = 10 * ThousandBytes * ThousandBytes;
        DependencyFactory.Register(httpClient);

        DependencyFactory.Register<ICardStorage>(new CardStorage(ctx));
        DependencyFactory.Register<ICategoryStorage>(new CategoryStorage(ctx));

        DependencyFactory.Register(new ImageCache());
        DependencyFactory.Register(new ApplicationSettings());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Line below is needed to remove Avalonia data validation.
            // Without this line you will get duplicate validations from both Avalonia and CT
            ExpressionObserver.DataValidators.RemoveAll(x => x is DataAnnotationsValidationPlugin);

            RegisterDependencies();

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}