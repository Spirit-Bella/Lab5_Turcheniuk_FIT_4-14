using System.Diagnostics;
using Serilog;
using Lab1_Turcheniuk_FIT_4_14.Services;

namespace Lab1_Turcheniuk_FIT_4_14
{
    public partial class App : Application
    {
        private readonly CrashService _crashService;

        public App(CrashService crashService)
        {
            _crashService = crashService;

            InitializeComponent();

            string theme = Preferences.Get("Theme", "Light");

            Application.Current.UserAppTheme =
                theme == "Dark"
                    ? AppTheme.Dark
                    : AppTheme.Light;

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;

                _crashService.ReportCrash(ex);
            };

            TaskScheduler.UnobservedTaskException += (s, e) =>
            {
                _crashService.ReportCrash(e.Exception);

                e.SetObserved();
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            window.Stopped += (s, e) =>
            {
                Debug.WriteLine("Application stopped");
            };

            window.Resumed += (s, e) =>
            {
                Debug.WriteLine("Application resumed");
            };

            window.Destroying += (s, e) =>
            {
                Debug.WriteLine("Application destroying");
            };

            return window;
        }
    }
}
