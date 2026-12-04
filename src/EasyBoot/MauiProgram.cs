using Microsoft.Extensions.Logging;
using EasyBoot.Diagnostics;

namespace EasyBoot;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        AppLogger.Initialize();
        AppDomain.CurrentDomain.UnhandledException += (_, e) => AppLogger.Error("Unhandled application exception.", e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (_, e) => { AppLogger.Error("Unobserved task exception.", e.Exception); e.SetObserved(); };

        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}