using System; // Import System namespace for basic types.
using System.Drawing; // Import System.Drawing for graphics and points.
using System.Numerics; // Import System.Numerics for Vector2 operations.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Abstract base class for all moving entities (Sheep and Wolves).
    /// </summary>
    public abstract class Entity // Abstract class representing a game entity.
    {
        // Properties defining the state of the entity.
        public Vector2 Position { get; set; } // The current position of the entity as a 2D vector.
        public Vector2 Velocity { get; set; } // The current velocity vector of the entity.
        public float Speed { get; set; } // The current movement speed magnitude.
        public float BaseSpeed { get; set; } // The base speed of the entity without boosts.
        public int Size { get; set; } // The diameter of the entity in pixels.

        protected bool _isBoosted; // Flag indicating if the entity has a speed boost.
        protected DateTime _boostStartTime; // The time when the boost started.
        protected Random _random; // Random number generator for movement logic.

        // Constructor to initialize common properties.
        protected Entity(Vector2 startPos, float baseSpeed, int size)
        {
            Position = startPos; // Set the initial position.
            BaseSpeed = baseSpeed; // Set the base speed.
            Speed = BaseSpeed; // Initialize current speed to base speed.
            Size = size; // Set the size of the entity.
            _random = new Random(); // Initialize the random number generator.

            // Set an initial random velocity.
            float angle = (float)(_random.NextDouble() * Math.PI * 2); // Generate a random angle in radians.
            Velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * Speed; // calculate velocity vector from angle and speed.
        }

        /// <summary>
        /// Updates the entity's state, including position and speed.
        /// </summary>
        public virtual void Update(Rectangle bounds)
        {
            CheckBoostStatus(); // Check if speed boost has expired and reset if necessary.
            UpdateMove(bounds); // Calculate new position based on velocity and bounds.
        }

        /// <summary>
        /// Moves the entity and handles boundary collisions.
        /// </summary>
        protected virtual void UpdateMove(Rectangle bounds)
        {
            // Apply velocity to position.
            Position += Velocity; // Add velocity vector to current position.

            // Check for collision with screen boundaries and bounce.
            if (Position.X < bounds.Left || Position.X + Size > bounds.Right) // Check horizontal bounds.
            {
                Velocity = new Vector2(-Velocity.X, Velocity.Y); // Reverse X velocity component.
                Position = new Vector2(Math.Clamp(Position.X, bounds.Left, bounds.Right - Size), Position.Y); // Clamp position within bounds.
            }
            if (Position.Y < bounds.Top || Position.Y + Size > bounds.Bottom) // Check vertical bounds.
            {
                Velocity = new Vector2(Velocity.X, -Velocity.Y); // Reverse Y velocity component.
                Position = new Vector2(Position.X, Math.Clamp(Position.Y, bounds.Top, bounds.Bottom - Size)); // Clamp position within bounds.
            }

            // Randomly slightly adjust direction to simulate natural movement.
            if (_random.NextDouble() < 0.05) // 5% chance per frame to change direction slightly.
            {
                float angleChange = (float)((_random.NextDouble() - 0.5) * 0.5); // Generate a small angle change.
                Velocity = RotateVector(Velocity, angleChange); // Rotate velocity vector.
            }

            // Ensure velocity magnitude matches current Speed.
            if (Velocity.Length() > 0) // Check if velocity is non-zero.
            {
                 Velocity = Vector2.Normalize(Velocity) * Speed; // Normalize and scale velocity to current speed.
            }
        }

        /// <summary>
        /// Handles the flee behavior when clicked or scared.
        /// </summary>
        public virtual void OnFlee(Vector2 sourcePos, bool isDirectHit)
        {
            // Set speed boost.
            Speed = BaseSpeed * GameConfig.BOOST_MULTIPLIER; // Increase speed by the boost multiplier.
            _isBoosted = true; // Set boost flag.
            _boostStartTime = DateTime.Now; // Record boost start time.

            // Calculate flee direction.
            if (isDirectHit) // If clicked directly.
            {
                // Move in a completely random direction.
                float angle = (float)(_random.NextDouble() * Math.PI * 2); // Generate random angle.
                Velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * Speed; // Set new random velocity.
            }
            else // If clicked nearby.
            {
                // Move away from the source position.
                Vector2 direction = Position - sourcePos; // Calculate vector from source to entity.
                if (direction.Length() > 0) // Avoid division by zero.
                {
                    Velocity = Vector2.Normalize(direction) * Speed; // Set velocity away from source.
                }
            }
        }

        /// <summary>
        /// Resets speed after boost duration expires.
        /// </summary>
        protected void CheckBoostStatus()
        {
            if (_isBoosted) // If currently boosted.
            {
                TimeSpan elapsed = DateTime.Now - _boostStartTime; // Calculate elapsed time since boost start.
                if (elapsed.TotalMilliseconds >= GameConfig.BOOST_DURATION_MS) // Check if duration exceeded.
                {
                    Speed = BaseSpeed; // Reset speed to base speed.
                    _isBoosted = false; // Clear boost flag.
                    if (Velocity.Length() > 0)
                        Velocity = Vector2.Normalize(Velocity) * Speed; // Update velocity magnitude.
                }
            }
        }

        /// <summary>
        /// Helper to rotate a vector by an angle.
        /// </summary>
        protected Vector2 RotateVector(Vector2 v, float angle)
        {
            float cos = (float)Math.Cos(angle); // Calculate cosine of angle.
            float sin = (float)Math.Sin(angle); // Calculate sine of angle.
            return new Vector2(v.X * cos - v.Y * sin, v.X * sin + v.Y * cos); // Return rotated vector.
        }

        /// <summary>
        /// Abstract method to draw the entity.
        /// </summary>
        public abstract void Draw(Graphics g);
    }
}
