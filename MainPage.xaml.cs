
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
            if (data.levelBest != null && data.levelBest.Length >= 3)
            levelsLbl.Text = $"Best: L1 {data.levelBest[0]}  L2 {data.levelBest[1]}  L3 {data.levelBest[2]}";
        }

        private async void SettingsB_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("settings");
        }
    }


}
