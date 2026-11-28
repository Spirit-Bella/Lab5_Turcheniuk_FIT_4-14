using Lab1_Turcheniuk_FIT_4_14.ViewModels;
namespace Lab1_Turcheniuk_FIT_4_14.Views;

public partial class StudentDetailPage : ContentPage
{
    public StudentDetailPage()
    {
		InitializeComponent();
        BindingContext = new StudentDetailViewModel();
    }
}
