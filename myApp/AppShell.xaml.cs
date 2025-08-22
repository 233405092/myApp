using myApp.Views;

namespace myApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));

            Routing.RegisterRoute("Index", typeof(IndexPage));

        }
    }
}
