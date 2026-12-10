using Microsoft.Maui.Storage;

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
}
