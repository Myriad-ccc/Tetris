global using System.Windows.Media;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Tetris
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ImageSource[] tileImages =
        [
            new BitmapImage(new Uri("Assets/TileEmpty.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileCyan.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileBlue.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileOrange.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileYellow.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileGreen.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TilePurple.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/TileRed.png", UriKind.Relative))
        ];

        private readonly ImageSource[] blockImages =
        [
            new BitmapImage(new Uri("Assets/Block-Empty.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-I.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-J.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-L.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-O.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-S.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-T.png", UriKind.Relative)),
            new BitmapImage(new Uri("Assets/Block-Z.png", UriKind.Relative))
        ];

        private readonly Image[,] imageControls;

        private readonly int minDelay = 75;
        private GameState gameState = new();

        public static readonly string statsFile = @"Stats.txt";
        private ModeSettings CurrentModeSettings => GameModeSettings.Settings[GameMode.CurrentMode];

        private readonly SoundPlayer blip = new();

        public MainWindow()
        {
            InitializeComponent();

            imageControls = SetUpGameCanvas(gameState.GameGrid);

            Overlay.Visibility = Visibility.Visible;

            GameMode.CurrentMode = GameMode.SavedMode;
            DelayDisplayText.Text = $"{CurrentModeSettings.StartDelay}ms";
            ModeButton.Foreground = new SolidColorBrush(CurrentModeSettings.ForeColor);
            ModeButton.Content = $"MODE:{GameMode.SavedMode}";

            blip.Stream = Application.GetResourceStream(new Uri("Assets/Sounds/Blip.wav", UriKind.Relative)).Stream;
        }

        private Image[,] SetUpGameCanvas(GameGrid grid)
        {
            Image[,] imageControls = new Image[grid.Rows, grid.Cols];
            int cellSize = 40;

            for (int r = 0; r < grid.Rows; r++)
            {
                for (int c = 0; c < grid.Cols; c++)
                {
                    Image controlImage = new()
                    {
                        Width = cellSize,
                        Height = cellSize
                    };

                    Canvas.SetLeft(controlImage, c * cellSize);
                    Canvas.SetTop(controlImage, (r - 2) * cellSize + cellSize / 2);
                    GameCanvas.Children.Add(controlImage);
                    imageControls[r, c] = controlImage;
                }
            }
            return imageControls;
        }

        private void DrawGrid(GameGrid grid)
        {
            for (int r = 0; r < grid.Rows; r++)
            {
                for (int c = 0; c < grid.Cols; c++)
                {
                    int id = grid[r, c];
                    imageControls[r, c].Source = tileImages[id];
                    imageControls[r, c].Opacity = 1.00;
                }
            }
        }

        private void DrawBlock(Block block)
        {
            foreach (Position p in block.TilePositions())
            {
                imageControls[p.Row, p.Col].Source = tileImages[block.Id];
                imageControls[p.Row, p.Col].Opacity = 1.00;
            }
        }

        private void DrawNextBlock(BlockQueue blockQueue)
        {
            Block next = blockQueue.NextBlock;
            NextImage.Source = blockImages[next.Id];
        }

        private void DrawHeldBlock(Block heldBlock)
        {
            if (heldBlock == null)
                HoldImage.Source = blockImages[0];
            else
                HoldImage.Source = blockImages[heldBlock.Id];
        }

        private void DrawGhostBlock(Block block)
        {
            int dropDistance = gameState.BlockDropDistance();

            foreach (Position p in block.TilePositions())
            {
                imageControls[p.Row + dropDistance, p.Col].Source = tileImages[block.Id];
                imageControls[p.Row + dropDistance, p.Col].Opacity = 0.25;
            }
        }

        private void Draw(GameState gameState)
        {
            DrawGrid(gameState.GameGrid);
            DrawGhostBlock(gameState.CurrentBlock);
            DrawBlock(gameState.CurrentBlock);
            DrawNextBlock(gameState.BlockQueue);
            DrawHeldBlock(gameState.HeldBlock);
            ScoreText.Text = $"SCORE:{gameState.Score}";
        }

        private async Task ShowCountdown()
        {
            PlayAgainButton.Visibility = Visibility.Hidden;
            for (int i = 3; i > 0; i--)
            {
                OverlayText.Text = $"{i}";
                await Task.Delay(750);
            }
            Overlay.Visibility = Visibility.Hidden;
        }

        private async Task GameLoop()
        {
            while (!gameState.GameOver)
            {
                int delay = Math.Max(minDelay, CurrentModeSettings.StartDelay - 5 * gameState.Score * CurrentModeSettings.Multiplier);
                DelayDisplayText.Text = $"{delay}ms";
                await Task.Delay(delay);
                gameState.MoveBlockDown();
                Draw(gameState);
            }
        }

        private async Task ShowGameOver()
        {
            Overlay.Visibility = Visibility.Visible;
            PlayAgainButton.Visibility = Visibility.Visible;
            OverlayText.Text = $"SCORE:{gameState.Score}";
            await Task.Delay(500);
        }

        private async Task RunGame()
        {
            Draw(gameState);
            await ShowCountdown();
            await GameLoop();
            await ShowGameOver();
            gameState = new GameState();
        }

        private async void GameCanvas_Loaded(object sender, RoutedEventArgs e)
        {
            if (!gameState.GameRunning)
            {
                gameState.GameRunning = true;
                await RunGame();
                gameState.GameRunning = false;
            }
        }

        private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Overlay.Visibility == Visibility.Visible)
                e.Handled = true;

            if (!gameState.GameRunning)
            {
                gameState.GameRunning = true;
                await RunGame();
                gameState.GameRunning = false;
            }
        }

        private async void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.A: gameState.MoveBlockLeft(); break;
                case Key.D: gameState.MoveBlockRight(); break;
                case Key.S: gameState.MoveBlockDown(); break;

                case Key.W: gameState.RotateBlockCW(); break;
                case Key.J: gameState.RotateBlockCW(); break;
                case Key.K: gameState.RotateBlockCCW(); break;

                case Key.R: gameState.HoldBlock(); break;
                case Key.Space: gameState.DropBlock(); break;

                default: return;
            }
            Draw(gameState);
        }

        private async void PlayAgain_Click(object sender, RoutedEventArgs e)
        {
            if (!gameState.GameRunning)
            {
                gameState.GameRunning = true;
                await RunGame();
                gameState.GameRunning = false;
            }
        }
        private void ModeButton_Click(object sender, RoutedEventArgs e)
        {
            blip.Play();
            GameMode.CycleModes();
            ModeButton.Content = $"MODE:{GameMode.CurrentMode}";
            ModeButton.Foreground = new SolidColorBrush(CurrentModeSettings.ForeColor);
            DelayDisplayText.Text = $"{CurrentModeSettings.StartDelay}ms";
            GameCanvas.Focus();
        }

        private async void Window_Closed(object sender, EventArgs e)
        {
            await File.WriteAllTextAsync(statsFile, $"Mode:{GameMode.CurrentMode}");
        }
    }
}