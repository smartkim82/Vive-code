using System; // Import System namespace.
using System.Drawing; // Import System.Drawing for graphics.
using System.Numerics; // Import System.Numerics for Vector2.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Represents a Sheep entity in the game.
    /// </summary>
    public class Sheep : Entity // Inherits from the base Entity class.
    {
        public bool IsInGoal { get; private set; } // Flag to check if the sheep has reached the goal.

        /// <summary>
        /// Constructor for the Sheep entity.
        /// </summary>
        public Sheep(Vector2 startPos) : base(startPos, GameConfig.BASE_SHEEP_SPEED, GameConfig.SHEEP_SIZE)
        {
            IsInGoal = false; // Initialize as not in goal.
        }

        /// <summary>
        /// Updates the sheep's logic, including movement and goal checking.
        /// </summary>
        public void UpdateLogic(Rectangle screenBounds, GoalZone goal)
        {
            CheckBoostStatus(); // Update speed boost status.

            Rectangle effectiveBounds = screenBounds; // Default bounds are the screen edges.

            if (IsInGoal) // If already in the goal.
            {
                effectiveBounds = goal.Bounds; // Restrict movement to the goal area.
            }
            else // If not yet in the goal.
            {
                // Check if the sheep has entered the goal.
                if (goal.Contains(Position, Size))
                {
                    IsInGoal = true; // Mark as in goal.
                    effectiveBounds = goal.Bounds; // Switch bounds to goal area immediately.
                }
            }

            UpdateMove(effectiveBounds); // Move within the determined bounds.
        }

        /// <summary>
        /// Overrides the Draw method to render the sheep.
        /// </summary>
        public override void Draw(Graphics g)
        {
            // Choose color: White normally, LightYellow if in goal (visual feedback).
            Brush brush = IsInGoal ? Brushes.LightYellow : Brushes.White; // Set brush color.

            // Draw the sheep body.
            g.FillEllipse(brush, Position.X, Position.Y, Size, Size); // Fill circle.
            g.DrawEllipse(Pens.Black, Position.X, Position.Y, Size, Size); // Draw outline.

            // Optional: Draw eyes or direction indicator if needed, but simple circle is fine per spec.
        }

        /// <summary>
        /// Base Update is hidden/unused in favor of UpdateLogic to include GoalZone.
        /// </summary>
        public override void Update(Rectangle bounds)
        {
            base.Update(bounds); // Standard update if called without goal context.
        }
    }
}
