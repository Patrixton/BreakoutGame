namespace BreakoutGame
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("game", typeof(GamePage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
        }
    }
}
