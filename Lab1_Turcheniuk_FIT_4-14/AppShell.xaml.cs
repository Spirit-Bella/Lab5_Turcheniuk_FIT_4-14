using Lab1_Turcheniuk_FIT_4_14.Views;

namespace Lab1_Turcheniuk_FIT_4_14
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("studentdetail",
                typeof(StudentDetailPage));
        }
    }
}
