using BreakoutGame.Models;
using BreakoutGame.Services;

namespace BreakoutGame;

public partial class SettingsPage : ContentPage
{
    private readonly SaveService _saveService = new();
    private SaveData _saveData = new();
    private bool _loading;

    public SettingsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _loading = true;
        _saveData = _saveService.Load();

        if (!string.IsNullOrEmpty(_saveData.paddleImagePath) && File.Exists(_saveData.paddleImagePath))
        {

            PaddlePreview.Source = ImageSource.FromFile(_saveData.paddleImagePath);
        }

        DifficultyPicker.SelectedIndex = _saveData.difficulty;
        PaddlePicker.SelectedIndex = _saveData.paddleSize;
        string[] colours = { "HotPink", "Yellow", "Orange", "Purple" };
        ColourPicker.SelectedIndex = Math.Max(0, Array.IndexOf(colours, _saveData.ballColor));
        _loading = false;
    }

    private void DifficultyPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        _saveData.difficulty = DifficultyPicker.SelectedIndex;
        _saveService.Save(_saveData);
    }

    private void ColourPicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loading || ColourPicker.SelectedItem == null) return;
        _saveData.ballColor = (string)ColourPicker.SelectedItem;
        _saveService.Save(_saveData);
    }

    private void PaddlePicker_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        _saveData.paddleSize = PaddlePicker.SelectedIndex;
        _saveService.Save(_saveData);
    }

    private async void PickImageB_Clicked(object? sender, EventArgs e)
    {
        try
        {
            FileResult? result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a paddle image",
                FileTypes = FilePickerFileType.Images
            });

            if (result == null)
                return;                                   // player cancelled

            string destination = Path.Combine(FileSystem.AppDataDirectory, "paddle.png");

            using Stream input = await result.OpenReadAsync();
            using FileStream output = File.Create(destination);
            await input.CopyToAsync(output);

            _saveData.paddleImagePath = destination;
            _saveService.Save(_saveData);
            PaddlePreview.Source = ImageSource.FromFile(destination);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Image pick failed: {ex.Message}");
            await DisplayAlertAsync("Oops", "Couldn't load that image.", "OK");
        }
    }

    private void ClearImageB_Clicked(object? sender, EventArgs e)
    {
        _saveData.paddleImagePath = "";
        _saveService.Save(_saveData);
        PaddlePreview.Source = null;
    }
}