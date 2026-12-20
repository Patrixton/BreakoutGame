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
}