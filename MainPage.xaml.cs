
using BreakoutGame.Models;
using BreakoutGame.Services;
namespace BreakoutGame
{
    public partial class MainPage : ContentPage
    {

        private readonly SaveService _saveService = new();

        public MainPage()
        {
            InitializeComponent();
        }
        
        private async void PlayB_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("game");
        }

        protected override void OnAppearing()
        {
            //_saveService.Save(new SaveData { hiScore = 0 });
            base.OnAppearing();
            var data = _saveService.Load();
            score.Text = $"Hi-score: {data.hiScore}";
        }

        private async void SettingsB_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }
    }


}
