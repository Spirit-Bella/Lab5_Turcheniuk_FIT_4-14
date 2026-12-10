using System.Diagnostics;

namespace Lab1_Turcheniuk_FIT_4_14
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            string theme = Preferences.Get("Theme", "Light");

            Application.Current.UserAppTheme =
                theme == "Dark"
                    ? AppTheme.Dark
                    : AppTheme.Light;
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
