namespace AniListApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private void LogOutCommand(object sender, EventArgs e)
        {
            SecureStorage.Default.Remove("token");
            SecureStorage.Default.Remove("time");

            App.Current.MainPage = new StartPage();
        }
    }
}
