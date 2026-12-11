using Serilog;
using Serilog.Events;
using Microsoft.Extensions.Logging;
using Lab1_Turcheniuk_FIT_4_14.Views;
using Lab1_Turcheniuk_FIT_4_14.Services;
using Lab1_Turcheniuk_FIT_4_14.Repositories;

namespace Lab1_Turcheniuk_FIT_4_14
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File(
                    Path.Combine(
                        FileSystem.AppDataDirectory,
                        "logs",
                        "app-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                shared: true)
            .CreateLogger();

            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Logging.AddSerilog(
                Log.Logger,
                dispose: true);

            builder.Services.AddSingleton<IAppStateService, AppStateService>();
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory,
                "students.db3");
            
            builder.Services.AddSingleton<IStudentRepository>(
                s => new StudentRepository(dbPath));
            builder.Services.AddSingleton(
                s => new SyncService(dbPath));
            builder.Services.AddSingleton<EncryptionService>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<StudentDetailPage>();
            builder.Services.AddSingleton<CrashService>();
            return builder.Build();
        }
    }
}
