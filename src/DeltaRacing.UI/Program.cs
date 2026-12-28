using System.ComponentModel;
using System.Diagnostics;
using DeltaRacing.Application.Abstractions;
using DeltaRacing.Application.Services;
using DeltaRacing.Infrastructure.Parsing;
using DeltaRacing.Infrastructure.Persistence;
using DeltaRacing.Presentation.Localization;
using DeltaRacing.Presentation.Models;
using DeltaRacing.Presentation.Services;
using DeltaRacing.UI.Components;
using DeltaRacing.UI.Logging;
using DeltaRacing.UI.Models;
using DeltaRacing.UI.Services;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
});

builder.Logging.ClearProviders();
builder.Logging.SetMinimumLevel(LogLevel.Trace);
// The interface follows LMU:Language, else the language of Windows; numbers keep the culture of Windows.
UiLanguage.Apply(UiLanguage.Resolve(builder.Configuration["LMU:Language"], System.Globalization.CultureInfo.CurrentUICulture));
DisplayFormat.DateFormat = DateFormatOptions.Parse(builder.Configuration["LMU:DateFormat"]);

var configuredLogLevel = builder.Configuration["LMU:FileMinimumLogLevel"] ?? "Debug";
if (!Enum.TryParse<LogLevel>(configuredLogLevel, ignoreCase: true, out var minimumLogLevel)
    || !Enum.IsDefined(minimumLogLevel))
{
    throw new InvalidOperationException(
        $"LMU:FileMinimumLogLevel must be a valid log severity; received '{configuredLogLevel}'.");
}

var configuredLogPath = builder.Configuration["LMU:LogFilePath"] ?? "lmu-deltaracing.log";
var logFilePath = Path.GetFullPath(configuredLogPath, AppContext.BaseDirectory);
var logDirectory = Path.GetDirectoryName(logFilePath)
    ?? throw new InvalidOperationException("LMU:LogFilePath must include a parent directory.");
if (!Directory.Exists(logDirectory))
{
    throw new DirectoryNotFoundException($"The configured log directory does not exist: '{logDirectory}'.");
}

builder.Logging.AddProvider(new JsonFileLoggerProvider(logFilePath, minimumLogLevel));
builder.WebHost.UseUrls("http://127.0.0.1:0");

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSingleton<IResultXmlParser, XmlResultParser>();
builder.Services.AddSingleton<ISessionRepository, InMemorySessionRepository>();
// Practice sessions are mostly empty, so they are only loaded when enabled in the Options page
// (race-details practice tab), and offline races against the AI ("Race Weekend") only when enabled
// too. The settings are read at each import so a reload applies them.
builder.Services.AddSingleton<ISessionImportService>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    return new SessionImportService(
        serviceProvider.GetRequiredService<IResultXmlParser>(),
        serviceProvider.GetRequiredService<ISessionRepository>(),
        serviceProvider.GetRequiredService<ILogger<SessionImportService>>(),
        () => configuration.GetValue("LMU:LoadPracticeSessions", defaultValue: false),
        importRaceWeekendSessions: () => configuration.GetValue("LMU:LoadRaceWeekendSessions", defaultValue: false));
});
builder.Services.AddSingleton<DashboardDataService>();
builder.Services.AddSingleton<DashboardSettingsStore>(serviceProvider =>
    new DashboardSettingsStore(
        (IConfigurationRoot)serviceProvider.GetRequiredService<IConfiguration>(),
        Path.Combine(AppContext.BaseDirectory, "appsettings.json")));
// The race notes are typed by the player and kept next to appsettings.json, outside the published
// files, so that an update by the installer never overwrites them.
builder.Services.AddSingleton(serviceProvider =>
    new RaceNotesStore(
        Path.Combine(AppContext.BaseDirectory, RaceNotesStore.FileName),
        serviceProvider.GetRequiredService<ILogger<RaceNotesStore>>()));
builder.Services.AddSingleton<WindowsFolderPicker>();
// Texts shown on screen (Presentation/Resources/Texts.resx), French until the language option exists.
builder.Services.AddSingleton<Microsoft.Extensions.Localization.IStringLocalizer<DeltaRacing.Presentation.Localization.Texts>, TextsLocalizer>();
builder.Services.AddHostedService(serviceProvider =>
    serviceProvider.GetRequiredService<DashboardDataService>());
builder.Services.AddHttpClient();
builder.Services.AddSingleton(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    return new UpdateCheckService(
        serviceProvider.GetRequiredService<IHttpClientFactory>().CreateClient(),
        ApplicationVersion.Current,
        () => configuration.GetValue("LMU:CheckForUpdates", defaultValue: true),
        serviceProvider.GetRequiredService<ILogger<UpdateCheckService>>());
});
builder.Services.AddHostedService(serviceProvider =>
    serviceProvider.GetRequiredService<UpdateCheckService>());

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

await app.StartAsync();
var addresses = app.Services.GetRequiredService<IServer>()
    .Features.Get<IServerAddressesFeature>()?.Addresses;
var dashboardUrl = addresses?.SingleOrDefault(address => address.StartsWith(
    "http://127.0.0.1:",
    StringComparison.Ordinal));
if (dashboardUrl is null)
{
    throw new InvalidOperationException("The local dashboard did not receive a loopback address.");
}

if (app.Configuration.GetValue("LMU:OpenBrowser", defaultValue: true))
{
    dashboardUrl = DashboardAddress.ForBrowser(dashboardUrl);
    try
    {
        using var browser = Process.Start(new ProcessStartInfo(dashboardUrl)
        {
            UseShellExecute = true
        });
        if (browser is null)
        {
            app.Logger.LogWarning("The dashboard is available at {DashboardUrl}, but no browser was launched", dashboardUrl);
        }
    }
    catch (Exception exception) when (
        exception is Win32Exception or InvalidOperationException or UnauthorizedAccessException)
    {
        app.Logger.LogError(
            exception,
            "Could not open the default browser; the local dashboard is available at {DashboardUrl}",
            dashboardUrl);
    }
}

await app.WaitForShutdownAsync();
