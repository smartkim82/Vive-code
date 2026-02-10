using System; // Import System namespace.
using System.Drawing; // Import System.Drawing for graphics.
using System.Windows.Forms; // Import Windows Forms for GUI.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// The main window for the game, handling rendering and input.
    /// </summary>
    public partial class MainForm : Form // Inherit from standard Windows Form.
    {
        private System.Windows.Forms.Timer _gameTimer; // Timer for the game loop.

        /// <summary>
        /// Constructor for the main form.
        /// </summary>
        public MainForm()
        {
            // --- Window Setup ---
            this.Text = "Shepherd Game"; // Set window title.
            this.ClientSize = new Size(GameConfig.SCREEN_WIDTH, GameConfig.SCREEN_HEIGHT); // Set window size.
            this.DoubleBuffered = true; // Enable double buffering to prevent flickering.
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Prevent resizing.
            this.MaximizeBox = false; // Disable maximize button.

            // --- Game Initialization ---
            // Initialize GameManager with the current screen bounds.
            GameManager.Instance.Init(this.ClientRectangle);

            // --- Event Subscriptions ---
            // Redraw when UI update is requested.
            GameManager.Instance.UIUpdateRequired += () => this.Invalidate();
            // Handle game clear event.
            GameManager.Instance.GameClear += OnGameClear;
            // Handle game over event.
            GameManager.Instance.GameOver += OnGameOver;

            // --- Game Loop Setup ---
            _gameTimer = new System.Windows.Forms.Timer(); // Create timer.
            _gameTimer.Interval = 16; // Set interval to ~16ms (approx 60 FPS).
            _gameTimer.Tick += GameLoop; // Attach tick handler.
            _gameTimer.Start(); // Start the timer.
        }

        /// <summary>
        /// The main game loop called every tick.
        /// </summary>
        private void GameLoop(object sender, EventArgs e)
        {
            GameManager.Instance.Update(); // Update game logic.
            this.Invalidate(); // Request a redraw of the form.
        }

        /// <summary>
        /// Handles the painting of the game.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // Call base method.
            Graphics g = e.Graphics; // Get graphics context.
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; // Enable anti-aliasing for smoother shapes.

            // Draw the Game World (Entities, Goal, etc.).
            GameManager.Instance.Draw(g);

            // Draw the UI Overlay (Top Panel).
            DrawUI(g);
        }

        /// <summary>
        /// Draws the UI statistics at the top of the screen.
        /// </summary>
        private void DrawUI(Graphics g)
        {
            // Draw a dark background for the UI bar.
            g.FillRectangle(Brushes.DarkSlateGray, 0, 0, this.Width, 40);

            // Format the statistics string.
            // Display Level, Target, Current Live (Safe), and Deaths vs Allowed Deaths.
            string stats = $"Level: {GameManager.Instance.CurrentLevel} | " +
                           $"Target: {GameManager.Instance.TargetCount} | " +
                           $"Live: {GameManager.Instance.LiveCount} | " +
                           $"Death: {GameManager.Instance.DeathCount} / {GameManager.Instance.TotalSheep - GameManager.Instance.TargetCount}";

            // Draw the text.
            using (Font font = new Font("Arial", 14, FontStyle.Bold)) // Create font.
            {
                 g.DrawString(stats, font, Brushes.White, 10, 8); // Draw white text.
            }
        }

        /// <summary>
        /// Handles mouse clicks to interact with entities.
        /// </summary>
        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e); // Call base method.

            // Pass the click position to the EntityManager to trigger 'Flee' behavior.
            // Convert Point to Vector2.
            GameManager.Instance.EntityManager.HandleMouseClick(new System.Numerics.Vector2(e.X, e.Y));
        }

        /// <summary>
        /// Handles the Level Clear event.
        /// </summary>
        private void OnGameClear()
        {
            _gameTimer.Stop(); // Pause the game loop.
            // Show victory message.
            MessageBox.Show("Level Clear!", "Victory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Advance to next level.
            GameManager.Instance.NextLevel();
            _gameTimer.Start(); // Resume game loop.
        }

        /// <summary>
        /// Handles the Game Over event.
        /// </summary>
        private void OnGameOver()
        {
            _gameTimer.Stop(); // Pause the game loop.
            // Show defeat message with retry option.
            if (MessageBox.Show("Game Over! Retry?", "Defeat", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
            {
                GameManager.Instance.RetryLevel(); // Retry current level.
                _gameTimer.Start(); // Resume game loop.
            }
            else
            {
                Application.Exit(); // Exit application if user chooses No.
            }
        }
    }
}
