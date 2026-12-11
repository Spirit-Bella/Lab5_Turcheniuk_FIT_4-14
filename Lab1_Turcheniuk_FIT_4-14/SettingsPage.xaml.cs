using Microsoft.Maui.Storage;
using Serilog;

namespace Lab1_Turcheniuk_FIT_4_14;
public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    private void LightTheme_Clicked(object sender, EventArgs e)
    {
        Application.Current.UserAppTheme = AppTheme.Light;

        Preferences.Set("Theme", "Light");
    }

    private void DarkTheme_Clicked(object sender, EventArgs e)
    {
        Application.Current.UserAppTheme = AppTheme.Dark;

        Preferences.Set("Theme", "Dark");
    }

    private async void GenerateError_Clicked(
    object sender,
    EventArgs e)
    {
        Log.Warning(
            "Користувач натиснув кнопку тестової помилки");

        _ = Task.Run(() =>
        {
            throw new Exception(
                "Тестовий необроблений виняток");
        });

        await Task.Delay(300);

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Log.Information(
            "Перевірка глобального обробника завершена");
    }

    private async void OpenLogs_Clicked(
    object sender,
    EventArgs e)
    {
        await Navigation.PushAsync(
            new LogsPage());
    }
}
