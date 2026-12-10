
using AniListApp.Common;

namespace AniListApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            var token = SecureStorage.Default.GetToken();

            if(token != null)
            {
                MainPage = new AppShell();
            }
            else
            {
                MainPage = new StartPage();
            }

            Application.Current.UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Width = 400;
            return window;
        }

        protected override void OnResume()
        {
            base.OnResume();
        }
    }
}
