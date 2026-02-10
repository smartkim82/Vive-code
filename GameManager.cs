using System; // Import System namespace.
using System.Drawing; // Import System.Drawing for Rectangle and Graphics.
using System.Windows.Forms; // Import Windows Forms for MessageBox (if needed) or simple events.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Singleton class that manages the overall game state, levels, and flow.
    /// </summary>
    public class GameManager // Main controller for the game.
    {
        private static GameManager _instance; // Singleton instance.
        public static GameManager Instance => _instance ??= new GameManager(); // Public access to the singleton.

        // Game State Properties
        public int CurrentLevel { get; private set; } = 1; // Current level number.
        public int LiveCount { get; private set; } // Number of sheep safely in the goal.
        public int DeathCount { get; private set; } // Number of sheep killed by wolves.
        public int TargetCount { get; private set; } // Number of sheep required to win.
        public int TotalSheep { get; private set; } // Total sheep spawned in the level.
        public bool IsLevelActive { get; private set; } // Flag to prevent multiple win/loss triggers.

        public EntityManager EntityManager { get; private set; } = new EntityManager(); // Manages entities.
        public GoalZone GoalZone { get; private set; } // The current goal zone.

        // Events for UI and Game Loop to listen to.
        public event Action UIUpdateRequired; // Triggered when stats change.
        public event Action GameClear; // Triggered when level is cleared.
        public event Action GameOver; // Triggered when game is lost.

        private Rectangle _screenBounds; // The playable area.
        private Random _random = new Random(); // Random number generator.

        /// <summary>
        /// Initializes the game manager with screen bounds.
        /// </summary>
        public void Init(Rectangle screenBounds)
        {
            _screenBounds = screenBounds; // Store screen bounds.
            StartLevel(1); // Start the first level.
        }

        /// <summary>
        /// Starts a specific level, resetting state and spawning entities.
        /// </summary>
        public void StartLevel(int level)
        {
            CurrentLevel = level; // Set level.
            LiveCount = 0; // Reset live count.
            DeathCount = 0; // Reset death count.
            IsLevelActive = true; // Mark level as active.
            EntityManager.Clear(); // Clear existing entities.

            // Calculate Sheep Count: 2 + (level - 1), Max 10.
            int sheepCount = Math.Min(GameConfig.MAX_SHEEP_COUNT, 2 + (level - 1));
            TotalSheep = sheepCount; // Store total.

            // Calculate Target: Ceiling(Total * 0.7).
            TargetCount = (int)Math.Ceiling(sheepCount * 0.7);

            // Calculate Wolf Count: Level >= 5 ? 1 + (level - 5), Max 5.
            int wolfCount = 0;
            if (level >= GameConfig.WOLF_START_LEVEL)
            {
                wolfCount = Math.Min(GameConfig.MAX_WOLF_COUNT, 1 + (level - 5));
            }

            // Calculate Wolf Speed: Base + ((level - 9) * 0.1).
            // Note: FDS says BaseSpeed + ((level - 9) * 0.1).
            // If level 5, (5-9) is negative. I'll assume it clamps to 0 or allows slower wolves?
            // "Speed: Max count (5) reached at level 9... then speed increases".
            // So speed starts increasing after level 9. Before that, base speed.
            float speedBonus = Math.Max(0, (level - 9) * 0.1f);
            float wolfSpeed = GameConfig.BASE_WOLF_SPEED + speedBonus;

            // Generate Goal Zone.
            GenerateGoalZone(level);

            // Spawn Entities.
            EntityManager.SpawnSheep(sheepCount, _screenBounds, GoalZone);
            EntityManager.SpawnWolves(wolfCount, _screenBounds, GoalZone, wolfSpeed);

            UIUpdateRequired?.Invoke(); // Update UI with initial stats.
        }

        /// <summary>
        /// Generates a random goal zone based on level difficulty.
        /// </summary>
        private void GenerateGoalZone(int level)
        {
            // Determine size percentage (15-20% or 10-15%).
            double minPct = (level <= 10) ? 0.15 : 0.10;
            double maxPct = (level <= 10) ? 0.20 : 0.15;

            // Calculate random size within range.
            double pct = minPct + (_random.NextDouble() * (maxPct - minPct));
            int sizeCheck = (int)(Math.Min(_screenBounds.Width, _screenBounds.Height) * pct);
            // Ensure a minimum usable size.
            int size = Math.Max(100, sizeCheck);

            // Random position within bounds.
            int x = _random.Next(_screenBounds.Left, _screenBounds.Right - size);
            int y = _random.Next(_screenBounds.Top, _screenBounds.Bottom - size);

            GoalZone = new GoalZone(new Rectangle(x, y, size, size)); // Create new goal zone.
        }

        /// <summary>
        /// Main update loop called by the form timer.
        /// </summary>
        public void Update()
        {
            if (!IsLevelActive) return; // Do not update if game is over/cleared.

            EntityManager.Update(_screenBounds, GoalZone); // Update entities.
            CheckGameState(); // Check win/loss conditions.
            UIUpdateRequired?.Invoke(); // Trigger UI refresh.
        }

        /// <summary>
        /// Helper to draw everything.
        /// </summary>
        public void Draw(Graphics g)
        {
            GoalZone?.Draw(g); // Draw goal first (background).
            EntityManager.Draw(g); // Draw entities on top.
        }

        /// <summary>
        /// Callback when a sheep dies.
        /// </summary>
        public void OnSheepDeath(Sheep s)
        {
            if (!IsLevelActive) return;

            EntityManager.RemoveSheep(s); // Remove from manager.
            DeathCount++; // Increment death count.
            CheckGameState(); // Check if this caused a loss.
        }

        /// <summary>
        /// Checks win/loss conditions.
        /// </summary>
        private void CheckGameState()
        {
            // Count live sheep (in goal).
            int currentLive = 0;
            foreach (var s in EntityManager.Sheeps)
            {
                if (s.IsInGoal) currentLive++;
            }
            LiveCount = currentLive;

            // Win Condition: LiveCount >= TargetCount.
            if (LiveCount >= TargetCount)
            {
                IsLevelActive = false; // Stop game.
                GameClear?.Invoke(); // Trigger win event.
                return;
            }

            // Loss Condition.
            // FDS: DeathCount >= (TotalSheep * 0.3).
            // Logic: If remaining possible score < TargetCount, impossible to win.
            // Remaining Possible = TotalSheep - DeathCount.
            // If (TotalSheep - DeathCount) < TargetCount => Lose.
            if ((TotalSheep - DeathCount) < TargetCount)
            {
                IsLevelActive = false; // Stop game.
                GameOver?.Invoke(); // Trigger loss event.
            }
        }

        /// <summary>
        /// Advances to the next level.
        /// </summary>
        public void NextLevel()
        {
            StartLevel(CurrentLevel + 1);
        }

        /// <summary>
        /// Retries the current level.
        /// </summary>
        public void RetryLevel()
        {
            StartLevel(CurrentLevel);
        }
    }
}
