using Microsoft.Maui.Controls.Shapes;

namespace BreakoutGame;

public partial class GamePage : ContentPage
{
	public GamePage()
	{
		InitializeComponent();
		CreateGrid(8);
	}

    private void CreateGrid(int size)
    {
        Grid grid = new Grid { 

            HeightRequest = 300, 
            VerticalOptions = LayoutOptions.Start };

        for (int i = 0; i < size; i++)
        {
            grid.RowDefinitions.Add(new RowDefinition());
        }
        for (int i = 0; i < size; i++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                Border border = new Border
                {
                    Stroke = Colors.Black,
                    StrokeThickness = 1,
                    BackgroundColor = Colors.White,
                    //SrokeShape = new RoundRectangle { CornerRadius = 1 },
                    Margin = new Thickness(3)
                };
                grid.Add(border, col, row);
            }
        }
        Content = grid;
    }
}	
