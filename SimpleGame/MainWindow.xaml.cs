namespace SimpleGame
{
    using System;
    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Input;
    using System.Windows.Media;
    using System.Windows.Shapes;
    using System.Windows.Threading;

    public partial class MainWindow : Window
    {
        private Rectangle player;
        private List<Rectangle> obstacles;
        private bool gameOver;
        private DispatcherTimer gameTimer;

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            player = new Rectangle
            {
                Width = 20,
                Height = 20,
                Fill = Brushes.Blue
            };
            Canvas.SetLeft(player, 100);
            Canvas.SetTop(player, 100);
            MyCanvas.Children.Add(player);

            obstacles = new List<Rectangle>();
            CreateObstacles();

            gameOver = false;
            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromMilliseconds(20);
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
        }

        private void CreateObstacles()
        {
            Random rand = new Random();
            for (int i = 0; i < 10; i++)
            {
                Rectangle obstacle = new Rectangle
                {
                    Width = 20,
                    Height = 20,
                    Fill = Brushes.Red
                };
                Canvas.SetLeft(obstacle, rand.Next(20, 380));
                Canvas.SetTop(obstacle, rand.Next(20, 380));
                MyCanvas.Children.Add(obstacle);
                obstacles.Add(obstacle);
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (!gameOver)
            {
                MovePlayer();
                CheckCollision();
            }
            else
            {
                gameTimer.Stop();
                MessageBox.Show("Game Over!");
            }
        }

        private void MovePlayer()
        {
            double playerX = Canvas.GetLeft(player);
            double playerY = Canvas.GetTop(player);

            if (Keyboard.IsKeyDown(Key.Left) && playerX > 0)
                Canvas.SetLeft(player, playerX - 5);
            if (Keyboard.IsKeyDown(Key.Right) && playerX < 380)
                Canvas.SetLeft(player, playerX + 5);
            if (Keyboard.IsKeyDown(Key.Up) && playerY > 0)
                Canvas.SetTop(player, playerY - 5);
            if (Keyboard.IsKeyDown(Key.Down) && playerY < 380)
                Canvas.SetTop(player, playerY + 5);
        }

        private void CheckCollision()
        {
            foreach (Rectangle obstacle in obstacles)
            {
                Rect playerRect = new Rect(Canvas.GetLeft(player), Canvas.GetTop(player), player.Width, player.Height);
                Rect obstacleRect = new Rect(Canvas.GetLeft(obstacle), Canvas.GetTop(obstacle), obstacle.Width, obstacle.Height);

                if (playerRect.IntersectsWith(obstacleRect))
                {
                    gameOver = true;
                    break;
                }
            }
        }
    }
}