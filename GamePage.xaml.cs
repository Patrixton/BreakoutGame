using Microsoft.Maui.Controls.Shapes;
using BreakoutGame.Services;
using BreakoutGame.Models;


namespace BreakoutGame;

public partial class GamePage : ContentPage
{
    private readonly List<Border> _bricks = new();
    
    private bool _paused = false;
    //ball var
    private const double BallSize = 20;
    private Ellipse _ball = new();
    private double _ballx = 150;
    private double _bally = 400;
    private double _velocityX = 3;
    private double _velocityY = -4;
    private IDispatcherTimer? _timer;

    //platform var
    private double _paddleWidth = 90;
    private double _paddleHeight = 15;
    private View _paddle  = new BoxView();
    private double _paddleX;
    private double _paddleY;
    private double _panStartX;
    private bool _ballPlaced;
    private readonly SaveService _saveService = new();
    private int _score;
    private readonly SaveData _saveData;

    //lives
    private int _lives = 3;

    //level
    private int _level = 1;
    private readonly int[] _gridSizes = { 5, 10, 10};
    private double _difficulty = 1;
    private readonly Dictionary<Border, int> _hits = new();
    private int _levelStartScore;


    //powerups
    private readonly List<PowerUp> _powerUps = new();
    private const double PowerUpSize = 16;

    public GamePage()
	{

		InitializeComponent();
        _saveData = _saveService.Load();
        _paddleWidth = _saveData.paddleSize switch { 0 => 60, 2 => 130, _ => 90 };
        _difficulty = _saveData.difficulty switch { 0 => 0.8, 2 => 1.3, _ => 1.0 };
        _velocityY = -4 * _difficulty;
        LevelLbl.IsVisible = true;
        LevelLbl.Text = $"Level: {_level}";
        CreateGrid(_gridSizes[_level - 1]);
        CreateBall();
        Paddle();
        hiScoreLbl.Text = $"Hi-Score: {_saveData.hiScore}";
        livesLbl.Text = $"Lives: {_lives}";
        PopLabel(livesLbl);

	}

    private void CreateGrid(int size)
    {
        for (int i = 0; i < size; i++)
        {
            BrickGrid.RowDefinitions.Add(new RowDefinition());
        }
        for (int i = 0; i < size; i++)
        {
            BrickGrid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                Border border = new Border
                {
                    Stroke = Colors.Black,
                    StrokeThickness = 1,
                    BackgroundColor = Colors.DarkCyan,
                    StrokeShape = new RoundRectangle { CornerRadius = 4 },
                    Margin = new Thickness(3),
                    
                };
                _hits[border] = _level == 3 ? 2 : 1;
                BrickGrid.Add(border, col, row);
                _bricks.Add(border);
            }
        }
    }


    private void PlaceBall()
    {
        AbsoluteLayout.SetLayoutBounds(_ball, new Rect(_ballx, _bally, BallSize, BallSize));
    }

    private Color GetBallColor()
    {
        return _saveData.ballColor switch
        {
            "Yellow" => Colors.Yellow,
            "Orange" => Colors.Orange,
            "Purple" => Colors.Purple,
            _ => Colors.HotPink
        };
    }
    private void CreateBall()
    {
        _ball = new Ellipse
        {
            WidthRequest = BallSize,
            HeightRequest = BallSize,
            //Fill = new SolidColorBrush(Colors.HotPink),
            Fill = new SolidColorBrush(GetBallColor()),
        };
        PlayArea.Add(_ball);
        PlaceBall();
    }

    private async void OnTick(Object? sender, EventArgs e)
    {

        if (PlayArea.Width <= 0)
            return;
        
        _ballx += _velocityX;
        _bally += _velocityY;

        if(_ballx < 0 || _ballx + BallSize > PlayArea.Width)
            _velocityX = -_velocityX;
        if(_bally < 0)
            _velocityY = -_velocityY;


        var ballRect = new Rect(_ballx, _bally, BallSize, BallSize);
        var paddleRect = new Rect(_paddleX, _paddleY, _paddleWidth, _paddleHeight);

        if ( _velocityY > 0 && ballRect.IntersectsWith(paddleRect))
        {
            double ballCentre = _ballx + BallSize / 2;
            double paddleCentre = _paddleX + _paddleWidth / 2;
            double offset = (ballCentre - paddleCentre) / (_paddleWidth / 2);
            _velocityX = offset * 5;
            _velocityY = -Math.Abs(_velocityY);
            _bally = _paddleY - BallSize;

        }

        if (_bally > _paddleY + _paddleHeight)
        {
            _lives--;
            SaveHiScore();
            livesLbl.Text = $"Lives: {_lives}";
           // _velocityX = -_velocityX;
            _velocityY = -_velocityY;
            _bally = _paddleY + _paddleHeight;
            _velocityY  = -Math.Abs(_velocityY);
            PopLabel(livesLbl);

        } else if (_lives <= 0) {
            livesLbl.Text = $"Lives: 0";
            //await DisplayAlertAsync("Game over!", "ball fell out", "back to menu");
            //await Shell.Current.GoToAsync("..");
            ShowEndOverlay("Game Over!", $"Ball fell out. Score: {_score}");
            return;
        }
        Collision();
        MovePowerUps(paddleRect);
        PlaceBall();

        if (_bricks.Count <= 0)
        {
            if (_level < 3)
            {
                RecordLevelResult();
                _level++;
                LoadLevel();

            }
            else
            {
                RecordLevelResult();
                ShowEndOverlay("You win!", $"Score: {_score}");
            }
            return;
        }

    }


    protected override void OnAppearing()
    {
        base.OnAppearing();
        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(17);
        _timer.Tick += OnTick;
        _timer.Start();

    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (_timer != null)
        {
            _timer.Stop();
            _timer.Tick -= OnTick;
            SaveHiScore();
        }
    }

    private void Collision()
    {
        var ballRect = new Rect(_ballx, _bally, BallSize, BallSize);

        foreach(var brick in _bricks)
        {
            Rect b = brick.Bounds;

            if(!ballRect.IntersectsWith(b))
                continue;

                double overlapTop = ballRect.Bottom - b.Top;
                double overlapBottom = b.Bottom - ballRect.Top;
                double overlapRight = b.Right - ballRect.Left;
                double overlapLeft = ballRect.Right - b.Left;
                double smallestX = Math.Min(overlapLeft, overlapRight);
                double smallestY = Math.Min(overlapTop, overlapBottom);

            if (smallestX < smallestY)
            {
                _velocityX = -_velocityX;
            }
            else
                _velocityY = -_velocityY;
            _hits[brick]--;

            if (_hits[brick] > 0)
            {
                brick.BackgroundColor = Colors.LightCyan;
                _score += 5;
                scoreLbl.Text = $"Score: {_score}";
                break;
            }

            //brick.IsVisible = false;
            ExplodeBrick(brick);
            SpawnDebris(b);
            _bricks.Remove(brick);
            _hits.Remove(brick);
            _score += 10;
            scoreLbl.Text = $"Score: {_score}";

            if (Random.Shared.Next(100) < 20)
                SpawnPowerUp(b);
            break;
        }

        if (_score > _saveData.hiScore)
        {
            hiScoreLbl.Text = $"Hi-Score: {_score}";
        }

    }

    private void Paddle()
    {
        bool useImage = !string.IsNullOrEmpty(_saveData.paddleImagePath)
                        && File.Exists(_saveData.paddleImagePath);

        if (useImage)
        {
            _paddle = new Image
            {
                Source = ImageSource.FromFile(_saveData.paddleImagePath),
                Aspect = Aspect.Fill,
                WidthRequest = _paddleWidth,
                HeightRequest = _paddleHeight
            };
        }
        else
        {
            _paddle = new BoxView
            {
                Color = Colors.Yellow,
                CornerRadius = 2,
                WidthRequest = _paddleWidth,
                HeightRequest = _paddleHeight
            };
        }
        PlayArea.Add(_paddle);

        PlayArea.SizeChanged += (s, e) =>
        {
            _paddleY = PlayArea.Height - 60;
            _paddleX = (PlayArea.Width - _paddleWidth) / 2;
            PlacePaddle();

            if (!_ballPlaced)
            {
                _ballPlaced = true;
                _bally = _paddleY - BallSize - 10;
                _ballx = PlayArea.Width / 2;
                PlaceBall();
            }
        };

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPan;
        PlayArea.GestureRecognizers.Add(pan);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerMoved += OnPointerMoved;
        PlayArea.GestureRecognizers.Add(pointer);
    }

    private void PlacePaddle()
    {
        AbsoluteLayout.SetLayoutBounds(_paddle, new Rect(_paddleX, _paddleY, _paddleWidth, _paddleHeight));
    }

    private void OnPan(object? sender, PanUpdatedEventArgs e)
    {
        if (_paused) return;
        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _panStartX = _paddleX;
                break;

            case GestureStatus.Running:
                _paddleX = Math.Clamp(_panStartX + e.TotalX, 0, PlayArea.Width - _paddleWidth);
                PlacePaddle();
                break;
        }
    }

    private void SaveHiScore()
    {
        if(_score > _saveData.hiScore)
        {
            _saveData.hiScore = _score;
            _saveService.Save(_saveData);
        }
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if(_paused) return;
        Point? position = e.GetPosition(PlayArea);
        if (position == null)
            return;

        _paddleX = Math.Clamp(position.Value.X - _paddleWidth / 2, 0, PlayArea.Width - _paddleWidth);
        PlacePaddle() ;
    }

    private void PauseB_Clicked(object sender, EventArgs e)
    {
        if (_paused == false)
        {
            _paused = true;
            _timer?.Stop();
            PauseB.Text = "Unpause";
        }else
        {
            _paused = false;
            _timer?.Start();
            PauseB.Text = "Pause";
        }
    }

    private async void PlayAgainB_Clicked(object sender, EventArgs e)
    {
        //_lives = 3;
        //CreateBall();
        //CreateGrid(8);
        //_timer?.Start();
        EndOverlay.IsVisible = false;
        await Shell.Current.GoToAsync("..");
        await Shell.Current.GoToAsync("game");
    }

    private async void MenuB_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void ShowEndOverlay(String title, String msg)
    {

        _timer?.Stop();
        SaveHiScore();
        EndMsgLbl.Text = msg;
        EndTitleLbl.Text = title;
        EndMsgLbl.IsVisible = true;
        EndTitleLbl.IsVisible = true;
        //EndOverlay.IsVisible = true;
        EndOverlay.Opacity = 0;
        EndOverlay.IsVisible = true;
        _ = EndOverlay.FadeTo(1, 400);
        PauseB.IsEnabled = false;
    }

    private void LoadLevel()
    {

        LevelLbl.Text = $"Level: {_level}";

        BrickGrid.Children.Clear();
        BrickGrid.RowDefinitions.Clear();
        BrickGrid.ColumnDefinitions.Clear();
        _bricks.Clear();
        _hits.Clear();
        _levelStartScore = _score;

        foreach (var p in _powerUps)
            PlayArea.Remove(p.Shape);
        _powerUps.Clear();

        CreateGrid(_gridSizes[_level - 1]);

        double ballSpeed = 1 + (_level - 1) * 0.25;
        _ballx = _paddleX + _paddleWidth / 2 - BallSize / 2;
        _bally = _paddleY - BallSize - 10;
        _velocityX = 0;
        _velocityY = -4 * ballSpeed * _difficulty;
        PlaceBall();
    }

    private void SpawnPowerUp(Rect brickBounds)
    {
        var p = new PowerUp
        {
            Shape = new Ellipse
            {
                WidthRequest = PowerUpSize,
                HeightRequest = PowerUpSize,
                Fill = new SolidColorBrush(Colors.LimeGreen)
            },
            X = brickBounds.Center.X - PowerUpSize / 2,
            Y = brickBounds.Center.Y
        };

        PlayArea.Add(p.Shape);
        AbsoluteLayout.SetLayoutBounds(p.Shape, new Rect(p.X, p.Y, PowerUpSize, PowerUpSize));
        _powerUps.Add(p);
    }

    private void MovePowerUps(Rect paddleRect)
    {
        foreach (var p in _powerUps.ToList())
        {
            p.Y += 3;
            AbsoluteLayout.SetLayoutBounds(p.Shape, new Rect(p.X, p.Y, PowerUpSize, PowerUpSize));

            var rect = new Rect(p.X, p.Y, PowerUpSize, PowerUpSize);

            if (rect.IntersectsWith(paddleRect))
            {
                _lives++;
                livesLbl.Text = $"Lives: {_lives}";
                PlayArea.Remove(p.Shape);
                _powerUps.Remove(p);
            }
            else if (p.Y > PlayArea.Height)
            {
                PlayArea.Remove(p.Shape);
                _powerUps.Remove(p);
            }
        }
    }

    private async void ExplodeBrick(Border brick)
    {
        await Task.WhenAll(brick.ScaleTo(1.6, 150), brick.FadeTo(0, 150));
        brick.IsVisible = false;
    }

    private void SpawnDebris(Rect b)
    {
        for (int i = 0; i < 6; i++)
        {
            var piece = new BoxView
            {
                Color = Colors.OrangeRed,
                WidthRequest = 6,
                HeightRequest = 6
            };

            PlayArea.Add(piece);
            AbsoluteLayout.SetLayoutBounds(piece, new Rect(b.Center.X, b.Center.Y, 6, 6));

            double dx = Random.Shared.Next(-40, 41);
            double dy = Random.Shared.Next(-40, 41);
            _ = AnimatePiece(piece, dx, dy);
        }
    }

    private async Task AnimatePiece(View piece, double dx, double dy)
    {
        await Task.WhenAll(piece.TranslateTo(dx, dy, 300), piece.FadeTo(0, 300));
        PlayArea.Remove(piece);
    }

    private async void PopLabel(Label label)
    {
        await label.ScaleTo(1.5, 100);
        await label.ScaleTo(1, 100);
    }

    private void RecordLevelResult()
    {
        int levelScore = _score - _levelStartScore;

        if (_saveData.levelBest == null || _saveData.levelBest.Length < 3)
            _saveData.levelBest = new int[3];

        if (levelScore > _saveData.levelBest[_level - 1])
            _saveData.levelBest[_level - 1] = levelScore;

        _saveData.levelsUnlocked = Math.Max(_saveData.levelsUnlocked, Math.Min(_level + 1, 3));

        _saveService.Save(_saveData);
    }
}