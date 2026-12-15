namespace BreakoutGame
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private async void PlayB_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("game");
        }
    }
}
