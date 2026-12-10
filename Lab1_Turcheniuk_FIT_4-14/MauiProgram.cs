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
            return builder.Build();
        }
    }
}
