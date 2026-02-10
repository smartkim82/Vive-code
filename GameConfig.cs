using System; // Import the System namespace.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Configuration constants for the game.
    /// </summary>
    public static class GameConfig // Static class to hold game configuration constants.
    {
        public const int MAX_SHEEP_COUNT = 10; // Maximum number of sheep allowed in the game.
        public const int MAX_WOLF_COUNT = 5; // Maximum number of wolves allowed in the game.
        public const int WOLF_START_LEVEL = 5; // The level at which wolves start appearing.
        public const int BOOST_DURATION_MS = 1000; // Duration of the speed boost in milliseconds.
        public const float BOOST_MULTIPLIER = 2.0f; // Multiplier for speed during a boost.
        public const int SHEEP_SIZE = 30; // Diameter of the sheep entity in pixels.
        public const int WOLF_SIZE = 30; // Diameter of the wolf entity in pixels.
        public const int NEAR_RADIUS = 100; // Radius for near-click detection in pixels.
        public const float BASE_SHEEP_SPEED = 2.0f; // Base movement speed for sheep.
        public const float BASE_WOLF_SPEED = 2.5f; // Base movement speed for wolves.
        public const int SCREEN_WIDTH = 800; // Width of the game window.
        public const int SCREEN_HEIGHT = 600; // Height of the game window.
    }
}
