using Lab1_Turcheniuk_FIT_4_14.ViewModels;
using Lab1_Turcheniuk_FIT_4_14.Repositories;

namespace Lab1_Turcheniuk_FIT_4_14.Views;

public partial class StudentDetailPage : ContentPage
{
    public StudentDetailPage(IStudentRepository repository)
    {
        InitializeComponent();
        BindingContext = new StudentDetailViewModel(repository);
    }
}
