using System; // Import System namespace.
using System.Drawing; // Import System.Drawing for graphics.
using System.Numerics; // Import System.Numerics for Vector2.
using System.Collections.Generic; // Import Generic Collections for List.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Represents a Wolf entity that hunts sheep.
    /// </summary>
    public class Wolf : Entity // Inherits from the base Entity class.
    {
        /// <summary>
        /// Constructor for the Wolf entity.
        /// </summary>
        public Wolf(Vector2 startPos, float speed) : base(startPos, speed, GameConfig.WOLF_SIZE)
        {
        }

        /// <summary>
        /// Updates the wolf's logic, avoiding the goal zone and hunting sheep.
        /// </summary>
        public void UpdateLogic(Rectangle screenBounds, GoalZone goal, List<Sheep> sheepList)
        {
            CheckBoostStatus(); // Check if speed boost is active.

            // Calculate next position based on velocity.
            Vector2 nextPos = Position + Velocity;

            // --- 1. Screen Boundary Check (Bounce Inside) ---
            if (nextPos.X < screenBounds.Left || nextPos.X + Size > screenBounds.Right)
            {
                 Velocity = new Vector2(-Velocity.X, Velocity.Y); // Reflect X velocity.
                 nextPos = new Vector2(Math.Clamp(nextPos.X, screenBounds.Left, screenBounds.Right - Size), nextPos.Y); // Clamp X.
            }
            if (nextPos.Y < screenBounds.Top || nextPos.Y + Size > screenBounds.Bottom)
            {
                 Velocity = new Vector2(Velocity.X, -Velocity.Y); // Reflect Y velocity.
                 nextPos = new Vector2(nextPos.X, Math.Clamp(nextPos.Y, screenBounds.Top, screenBounds.Bottom - Size)); // Clamp Y.
            }

            // --- 2. Goal Zone Avoidance (Bounce Outside) ---
            Rectangle wolfRect = new Rectangle((int)nextPos.X, (int)nextPos.Y, Size, Size); // Create bounding box for next position.
            if (wolfRect.IntersectsWith(goal.Bounds)) // Check if it hits the goal zone.
            {
                // Simple bounce logic: Reverse velocity to move away.
                Velocity = -Velocity;
                // Revert position to current valid position to prevent sticking.
                nextPos = Position;
            }

            // Update position.
            Position = nextPos;

            // Random jitter for natural movement.
            if (_random.NextDouble() < 0.05)
            {
                 float angleChange = (float)((_random.NextDouble() - 0.5) * 0.5);
                 Velocity = RotateVector(Velocity, angleChange);
            }
            // Ensure speed magnitude is maintained.
            if (Velocity.Length() > 0)
                Velocity = Vector2.Normalize(Velocity) * Speed;

            // --- 3. Hunt Logic ---
            Hunt(sheepList);
        }

        /// <summary>
        /// Checks for collisions with sheep and triggers death.
        /// </summary>
        private void Hunt(List<Sheep> sheepList)
        {
            // Iterate backwards to safely handle potential list modifications (though deletion is handled by Manager).
            for (int i = sheepList.Count - 1; i >= 0; i--)
            {
                Sheep s = sheepList[i];
                // Check distance between centers.
                float dist = Vector2.Distance(
                    new Vector2(Position.X + Size/2, Position.Y + Size/2),
                    new Vector2(s.Position.X + s.Size/2, s.Position.Y + s.Size/2)
                );

                // Collision condition: Distance < sum of radii.
                if (dist < (Size / 2 + s.Size / 2))
                {
                    // Report collision to GameManager.
                    GameManager.Instance.OnSheepDeath(s);
                }
            }
        }

        /// <summary>
        /// Overrides the Draw method to render the wolf.
        /// </summary>
        public override void Draw(Graphics g)
        {
            // Draw the wolf body as a red circle.
            g.FillEllipse(Brushes.Red, Position.X, Position.Y, Size, Size); // Red fill.
            g.DrawEllipse(Pens.Black, Position.X, Position.Y, Size, Size); // Black outline.
        }

        public override void Update(Rectangle bounds)
        {
            // Standard update ignored in favor of UpdateLogic.
            base.Update(bounds);
        }
    }
}
