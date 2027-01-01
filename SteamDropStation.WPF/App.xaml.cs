using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using SteamDropStation.Application.Interfaces;
using SteamDropStation.Application.UseCases;
using SteamDropStation.Infrastructure.Settings;
using SteamDropStation.Infrastructure.Steam;
using SteamDropStation.WPF.Logging;
using SteamDropStation.WPF.Theming;
using SteamDropStation.WPF.ViewModels;
using System.Net.Http;
using System.Windows;

namespace SteamDropStation.WPF;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var logger = LoggingConfiguration.CreateLogger();
        Log.Logger = logger;

        var services = new ServiceCollection();

        services.AddLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddSerilog(logger, dispose: true);
        });

        logger.Information("Aplicação iniciada.");

        // Infrastructure
        services.AddSingleton(_ =>
        {
            var client = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(6)
            };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("SteamDropStation/0.1");
            return client;
        });

        services.AddSingleton<IGameInstallationService, SteamService>();
        services.AddSingleton<ISteamAppIdFileService, SteamAppIdFileService>();
        services.AddSingleton<ITransformicePathStore, JsonTransformicePathStore>();
        services.AddSingleton<ISavedAppIdStore, JsonSavedAppIdStore>();
        services.AddSingleton<IThemePreferenceStore, JsonThemePreferenceStore>();
        services.AddSingleton<ISteamGameInfoService, SteamStoreGameInfoService>();

        // Application
        services.AddTransient<ResolveTransformicePathUseCase>();
        services.AddTransient<SaveManualTransformicePathUseCase>();
        services.AddTransient<ManageSavedAppIdsUseCase>();
        services.AddTransient<ResolveGameNameUseCase>();
        services.AddTransient<GetCurrentAppIdUseCase>();
        services.AddTransient<StartManualIdleUseCase>();

        // WPF
        services.AddSingleton<ThemeService>();
        services.AddTransient<ManualViewModel>();

        _serviceProvider = services.BuildServiceProvider();

        var themeService = _serviceProvider.GetRequiredService<ThemeService>();
        themeService.ApplySavedTheme();

        var viewModel = _serviceProvider.GetRequiredService<ManualViewModel>();

        var window = new MainWindow(themeService)
        {
            DataContext = viewModel
        };

        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        Log.CloseAndFlush();

        base.OnExit(e);
    }
}
