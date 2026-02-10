using System; // Import System namespace.
using System.Collections.Generic; // Import for List.
using System.Drawing; // Import for Rectangle and Graphics.
using System.Numerics; // Import for Vector2.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Manages all game entities (Sheep and Wolves).
    /// </summary>
    public class EntityManager // Class to manage entities.
    {
        public List<Sheep> Sheeps { get; private set; } = new List<Sheep>(); // List of active sheep.
        public List<Wolf> Wolves { get; private set; } = new List<Wolf>(); // List of active wolves.
        private Random _random = new Random(); // Random generator for spawning.

        /// <summary>
        /// Clears all entities from the game.
        /// </summary>
        public void Clear()
        {
            Sheeps.Clear(); // Clear sheep list.
            Wolves.Clear(); // Clear wolf list.
        }

        /// <summary>
        /// Spawns sheep in valid positions.
        /// </summary>
        public void SpawnSheep(int count, Rectangle bounds, GoalZone goal)
        {
            for (int i = 0; i < count; i++) // Loop to create sheep.
            {
                Vector2 pos;
                // Find a valid position not in the goal.
                do
                {
                    int x = _random.Next(bounds.Left, bounds.Right - GameConfig.SHEEP_SIZE);
                    int y = _random.Next(bounds.Top, bounds.Bottom - GameConfig.SHEEP_SIZE);
                    pos = new Vector2(x, y);
                } while (goal.Contains(pos, GameConfig.SHEEP_SIZE)); // Ensure not spawning inside goal.

                Sheeps.Add(new Sheep(pos)); // Add new sheep.
            }
        }

        /// <summary>
        /// Spawns wolves in valid positions.
        /// </summary>
        public void SpawnWolves(int count, Rectangle bounds, GoalZone goal, float speed)
        {
            for (int i = 0; i < count; i++) // Loop to create wolves.
            {
                Vector2 pos;
                // Find a valid position not in the goal.
                do
                {
                    int x = _random.Next(bounds.Left, bounds.Right - GameConfig.WOLF_SIZE);
                    int y = _random.Next(bounds.Top, bounds.Bottom - GameConfig.WOLF_SIZE);
                    pos = new Vector2(x, y);
                } while (goal.Contains(pos, GameConfig.WOLF_SIZE)); // Ensure not spawning inside goal.

                Wolves.Add(new Wolf(pos, speed)); // Add new wolf.
            }
        }

        /// <summary>
        /// Updates all entities.
        /// </summary>
        public void Update(Rectangle bounds, GoalZone goal)
        {
            // Update all sheep.
            for (int i = 0; i < Sheeps.Count; i++)
            {
                Sheeps[i].UpdateLogic(bounds, goal);
            }

            // Update all wolves.
            for (int i = 0; i < Wolves.Count; i++)
            {
                Wolves[i].UpdateLogic(bounds, goal, Sheeps);
            }
        }

        /// <summary>
        /// Draws all entities.
        /// </summary>
        public void Draw(Graphics g)
        {
            foreach (var sheep in Sheeps) sheep.Draw(g); // Draw each sheep.
            foreach (var wolf in Wolves) wolf.Draw(g); // Draw each wolf.
        }

        /// <summary>
        /// Handles mouse click input to scare entities.
        /// </summary>
        public void HandleMouseClick(Vector2 clickPos)
        {
            // Check all sheep.
            foreach (var s in Sheeps) CheckClick(s, clickPos);
            // Check all wolves.
            foreach (var w in Wolves) CheckClick(w, clickPos);
        }

        /// <summary>
        /// Checks if a click impacts an entity.
        /// </summary>
        private void CheckClick(Entity e, Vector2 clickPos)
        {
            // Calculate distance from click to entity center.
            float dist = Vector2.Distance(
                new Vector2(e.Position.X + e.Size / 2, e.Position.Y + e.Size / 2),
                clickPos
            );

            if (dist <= e.Size) // Direct hit (approximate with size).
            {
                e.OnFlee(clickPos, true); // Trigger direct flee.
            }
            else if (dist <= GameConfig.NEAR_RADIUS) // Near hit.
            {
                e.OnFlee(clickPos, false); // Trigger indirect flee.
            }
        }

        /// <summary>
        /// Removes a specific sheep from the game (e.g., eaten by wolf).
        /// </summary>
        public void RemoveSheep(Sheep s)
        {
            if (Sheeps.Contains(s))
            {
                Sheeps.Remove(s); // Remove from list.
            }
        }
    }
}
