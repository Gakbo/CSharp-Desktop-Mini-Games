using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public class SnakeGameForm : Form
    {
        private const int GridSize = 20; // Size of each grid cell
        private const int GameWidth = 40; // Width of the game grid in cells
        private const int GameHeight = 20; // Height of the game grid in cells
        private const int SnakeSpeed = 100; // Speed of the snake in milliseconds

        private Timer gameTimer;
        private List<Point> snakeBody;
        private Point foodLocation;
        private Direction direction;
        private bool gameOver;

        public SnakeGameForm()
        {
            // Form Properties
            Text = "Snake Game";
            ClientSize = new Size(GameWidth * GridSize, GameHeight * GridSize);
            DoubleBuffered = true; // For smoother drawing

            // Initialize game variables
            snakeBody = new List<Point>() { new Point(GameWidth / 2, GameHeight / 2) };
            direction = Direction.Right;
            gameOver = false;

            // Create and start the game timer
            gameTimer = new Timer();
            gameTimer.Interval = SnakeSpeed;
            gameTimer.Tick += new EventHandler(GameTimer_Tick);
            gameTimer.Start();

            // Key press event handling
            KeyDown += new KeyEventHandler(Form_KeyDown);

            // Generate initial food
            GenerateFood();
        }

        // Game loop
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (gameOver) return;

            // Move the snake
            MoveSnake();

            // Check for collisions
            if (CheckCollision())
            {
                GameOver();
                return;
            }

            // Check if snake ate food
            if (snakeBody[0].Equals(foodLocation))
            {
                GenerateFood();
            }
            else
            {
                snakeBody.RemoveAt(snakeBody.Count - 1); // Remove tail if no food
            }

            // Redraw the game
            Invalidate();
        }

        // Move the snake
        private void MoveSnake()
        {
            Point head = new Point(snakeBody[0].X, snakeBody[0].Y);

            switch (direction)
            {
                case Direction.Up:
                    head.Y--;
                    break;
                case Direction.Down:
                    head.Y++;
                    break;
                case Direction.Left:
                    head.X--;
                    break;
                case Direction.Right:
                    head.X++;
                    break;
            }

            snakeBody.Insert(0, head);
        }

        // Check for collisions with walls or the snake itself
        private bool CheckCollision()
        {
            Point head = snakeBody[0];

            // Check for wall collisions
            if (head.X < 0 || head.X >= GameWidth || head.Y < 0 || head.Y >= GameHeight)
            {
                return true;
            }

            // Check for collisions with itself
            for (int i = 1; i < snakeBody.Count; i++)
            {
                if (snakeBody[i].Equals(head))
                {
                    return true;
                }
            }

            return false;
        }

        // Handle game over
        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            MessageBox.Show("Game Over! Press Enter to restart.", "Snake Game");
        }

        // Generate a new food location
        private void GenerateFood()
        {
            Random rand = new Random();
            Point newFoodLocation;

            do
            {
                newFoodLocation = new Point(rand.Next(0, GameWidth), rand.Next(0, GameHeight));
            } while (snakeBody.Contains(newFoodLocation));

            foodLocation = newFoodLocation;
        }

        // Handle key presses for snake direction
        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (direction != Direction.Down) direction = Direction.Up;
                    break;
                case Keys.Down:
                    if (direction != Direction.Up) direction = Direction.Down;
                    break;
                case Keys.Left:
                    if (direction != Direction.Right) direction = Direction.Left;
                    break;
                case Keys.Right:
                    if (direction != Direction.Left) direction = Direction.Right;
                    break;
            }
        }

        // Paint the game
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            // Draw the snake
            for (int i = 0; i < snakeBody.Count; i++)
            {
                Point bodyPart = snakeBody[i];
                g.FillRectangle(Brushes.Green, bodyPart.X * GridSize, bodyPart.Y * GridSize, GridSize, GridSize);
            }

            // Draw the food
            g.FillEllipse(Brushes.Red, foodLocation.X * GridSize, foodLocation.Y * GridSize, GridSize, GridSize);
        }

        // Restart the game
        private void RestartGame()
        {
            gameOver = false;
            snakeBody.Clear();
            snakeBody.Add(new Point(GameWidth / 2, GameHeight / 2));
            direction = Direction.Right;
            GenerateFood();
            gameTimer.Start();
        }

        // Handle form closing event to restart the game
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                if (MessageBox.Show("Are you sure you want to exit?", "Snake Game", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    e.Cancel = true;
                }
                else
                {
                    RestartGame(); // Restart the game when closing the form
                }
            }
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SnakeGameForm());
        }
    }
}