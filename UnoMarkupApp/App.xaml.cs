using Uno.Resizetizer;

namespace UnoMarkupApp;

public partial class App : Application
{
    /// <summary>
    /// Initializes the singleton application object. This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }

    protected Window? MainWindow { get; private set; }
    protected IHost? Host { get; private set; }

    protected async override void OnLaunched(LaunchActivatedEventArgs args)
    {
        Resources.Build(r => _ = BuildResources(r));
        var builder = this.CreateBuilder(args).Configure(host => _ = ConfigureHost(host));
        MainWindow = builder.Window;

#if DEBUG
        MainWindow.UseStudio();
#endif
        MainWindow.SetWindowIcon();

        Host = await builder.NavigateAsync<Shell>();
    }

    internal static ResourceDictionaryBuilder BuildResources(ResourceDictionaryBuilder resources)
    {
        // Load WinUI Resources
        return resources.Merged(new XamlControlsResources());
    }

    internal static IHostBuilder ConfigureHost(IHostBuilder host)
    {
        return host
#if DEBUG
            // Switch to Development environment when running in DEBUG
            .UseEnvironment(Environments.Development)
#endif
            .ConfigureServices((context, services) =>
            {
                // TODO: Register your services
                //services.AddSingleton<IMyService, MyService>();
            })
            .UseNavigation(RegisterRoutes);
    }

    internal static void RegisterRoutes(IViewRegistry views, IRouteRegistry routes)
    {
        views.Register(
            new ViewMap(ViewModel: typeof(ShellViewModel)),
            new ViewMap<MainPage, MainViewModel>(),
            new DataViewMap<SecondPage, SecondViewModel, Entity>()
        );

        routes.Register(
            new RouteMap("", View: views.FindByViewModel<ShellViewModel>(),
                Nested:
                [
                    new ("Main", View: views.FindByViewModel<MainViewModel>(), IsDefault:true),
                    new ("Second", View: views.FindByViewModel<SecondViewModel>()),
                ]
            )
        );
    }
}
