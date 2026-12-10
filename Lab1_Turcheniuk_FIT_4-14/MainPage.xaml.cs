using Lab1_Turcheniuk_FIT_4_14.Repositories;
using Lab1_Turcheniuk_FIT_4_14.Services;
using Lab1_Turcheniuk_FIT_4_14.ViewModels;
using System.Diagnostics;

namespace Lab1_Turcheniuk_FIT_4_14
{
    public partial class MainPage : ContentPage
    {
        public MainPage(
        IStudentRepository repository,
        SyncService syncService,
        EncryptionService encryptionService)
        {
            InitializeComponent();

            BindingContext = new StudentViewModel(
                repository,
                syncService,
                encryptionService);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (BindingContext is StudentViewModel vm)
            {
                vm.LoadCommand.Execute(null);
            }

            Debug.WriteLine("MainPage appeared");
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            Debug.WriteLine("MainPage disappeared");
        }
        
        private async void Settings_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SettingsPage());
        }
    }
}
