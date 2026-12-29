using System.IO;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PpuHmi.App.Dispatching;
using PpuHmi.App.Plugins;
using PpuHmi.Application.Authorization;
using PpuHmi.Application.Configuration;
using PpuHmi.Application.Jog;
using PpuHmi.Application.Process;
using PpuHmi.Application.Telemetry;
using PpuHmi.Application.Tools;
using PpuHmi.Domain.Alarms;
using PpuHmi.Domain.Configuration;
using PpuHmi.Domain.Ports;
using PpuHmi.Infrastructure.Alarms;
using PpuHmi.Infrastructure.Config;
using PpuHmi.Infrastructure.Jog;
using PpuHmi.Infrastructure.Plc;
using PpuHmi.Infrastructure.Plugins;
using PpuHmi.Infrastructure.Robot;
using PpuHmi.Infrastructure.Secrets;
using PpuHmi.Presentation.Alarms;
using PpuHmi.Presentation.Dashboard;
using PpuHmi.Presentation.Jems;
using PpuHmi.Presentation.Navigation;
using PpuHmi.Presentation.Settings;
using PpuHmi.Presentation.Shell;
using PpuHmi.Presentation.Tools;
using PpuHmi.Tools.Abstractions;

namespace PpuHmi.App.Composition;

internal static class ServiceRegistration
{
    public static void AddPpuHmi(IServiceCollection services)
    {
        services.AddSingleton<IUiDispatcher>(_ => new WpfUiDispatcher(Dispatcher.CurrentDispatcher));
        services.AddSingleton<HmiConfigurationValidator>();
        services.AddSingleton<IConfigStore>(sp =>
        {
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<JsonFileConfigStore>>();
            var path = Path.Combine(AppContext.BaseDirectory, "hmi.json");
            return new JsonFileConfigStore(path, logger);
        });
        services.AddSingleton(sp =>
        {
            var store = sp.GetRequiredService<IConfigStore>();
            var loaded = store.LoadAsync().GetAwaiter().GetResult();
            var validator = sp.GetRequiredService<HmiConfigurationValidator>();
            var errors = validator.Validate(loaded);
            if (errors.Count > 0)
            {
                var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILoggerFactory>()
                    .CreateLogger("PpuHmi.Config");
                logger.LogWarning("Configuration failed validation ({Count} error(s)). Starting in safe mode.", errors.Count);
                return HmiConfiguration.CreateDefault(safeMode: true);
            }

            return loaded;
        });

        services.AddSingleton<IUserPrompt, WpfUserPrompt>();
        services.AddSingleton<ISecretStore, UnconfiguredSecretStore>();
        services.AddSingleton<IAuthorizationService, MaintenanceRoleAuthorizationService>();
        services.AddSingleton<InMemoryAlarmStore>();
        services.AddSingleton<IAlarmStore>(sp => sp.GetRequiredService<InMemoryAlarmStore>());
        services.AddSingleton<IAlarmSink>(sp => sp.GetRequiredService<InMemoryAlarmStore>());

        services.AddSingleton<IRobotDashboardClient, TcpDashboardClient>();
        services.AddSingleton<IRtdeClient, RtdeClient>();
        services.AddSingleton<IUrScriptClient, UrScriptClient>();
        services.AddSingleton<IJogPoseStore>(sp =>
        {
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<JsonJogPoseStore>>();
            var path = Path.Combine(AppContext.BaseDirectory, "jog-poses.json");
            return new JsonJogPoseStore(path, logger);
        });
        services.AddSingleton<RobotJogService>();
        services.AddSingleton<IRobotJogService>(sp => sp.GetRequiredService<RobotJogService>());
        services.AddSingleton<IPlcChannel, PlaceholderPlcChannel>();

        services.AddSingleton<RobotTelemetryService>();
        services.AddSingleton<IRobotTelemetry>(sp => sp.GetRequiredService<RobotTelemetryService>());
        services.AddSingleton<IRobotChannelControl>(sp => sp.GetRequiredService<RobotTelemetryService>());
        services.AddHostedService(sp => sp.GetRequiredService<RobotTelemetryService>());

        services.AddSingleton<PlcTelemetryService>();
        services.AddSingleton<IPlcTelemetry>(sp => sp.GetRequiredService<PlcTelemetryService>());
        services.AddHostedService(sp => sp.GetRequiredService<PlcTelemetryService>());

        services.AddSingleton<IToolHost, ToolHost>();
        services.AddSingleton<IToolCatalog>(sp => CreateToolCatalog(sp));
        services.AddSingleton<IBarcodeTelemetry>(sp => sp.GetRequiredService<IToolCatalog>().Barcode);
        services.AddHostedService<ProcessBoltBarcodeScanService>();

        services.AddTransient<DashboardViewModel>();
        services.AddTransient<AlarmsViewModel>();
        services.AddTransient<ToolsViewModel>();
        services.AddTransient<JemsViewModel>();
        services.AddTransient<SettingsViewModel>();

        services.AddSingleton<IWorkspaceModule>(sp => new WorkspaceModule(
            "dashboard",
            "Dashboard",
            1,
            () => sp.GetRequiredService<DashboardViewModel>()));
        services.AddSingleton<IWorkspaceModule>(sp => new WorkspaceModule(
            "alarms",
            "Alarm Management",
            2,
            () => sp.GetRequiredService<AlarmsViewModel>()));
        services.AddSingleton<IWorkspaceModule>(sp => new WorkspaceModule(
            "tools",
            "Tool Management",
            3,
            () => sp.GetRequiredService<ToolsViewModel>()));
        services.AddSingleton<IWorkspaceModule>(sp => new WorkspaceModule(
            "jems",
            "JEMS",
            4,
            () => sp.GetRequiredService<JemsViewModel>()));
        services.AddSingleton<IWorkspaceModule>(sp => new WorkspaceModule(
            "settings",
            "Settings",
            5,
            () => sp.GetRequiredService<SettingsViewModel>()));

        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
    }

    private static IToolCatalog CreateToolCatalog(IServiceProvider sp)
    {
        var configuration = sp.GetRequiredService<HmiConfiguration>();
        var alarms = sp.GetRequiredService<IAlarmSink>();
        var logger = sp.GetRequiredService<ILogger<PluginDirectoryLoader>>();
        var loader = new PluginDirectoryLoader(logger);
        var directory = Path.Combine(AppContext.BaseDirectory, "plugins");
        var loaded = loader.Load(directory);
        var now = DateTimeOffset.UtcNow;

        foreach (var failure in loaded.Failures)
        {
            alarms.Raise(new AlarmRecord(
                $"app.plugin.load.{Path.GetFileNameWithoutExtension(failure.AssemblyPath)}",
                now,
                null,
                AlarmOrigin.HmiApplication,
                "plugin",
                $"Failed to load tool plugin '{failure.AssemblyPath}': {failure.Message}",
                IsActive: true,
                Duration: null));
        }

        foreach (var id in configuration.Tools.Enabled)
        {
            if (loaded.Modules.Any(module => string.Equals(module.Id, id, StringComparison.Ordinal)))
            {
                continue;
            }

            alarms.Raise(new AlarmRecord(
                $"app.plugin.missing.{id}",
                now,
                null,
                AlarmOrigin.HmiApplication,
                "plugin",
                $"Enabled tool module '{id}' was not loaded from {directory}.",
                IsActive: true,
                Duration: null));
        }

        ToolViewTemplateRegistrar.Register(loaded.Views);
        return new ToolCatalog(loaded.Modules, configuration.Tools, loaded.Views);
    }
}
