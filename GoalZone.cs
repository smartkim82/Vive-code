using System; // Import System namespace.
using System.Drawing; // Import System.Drawing for Rectangle and Graphics.
using System.Numerics; // Import System.Numerics for Vector2.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    /// <summary>
    /// Represents the target zone where sheep need to be herded.
    /// </summary>
    public class GoalZone // Class representing the goal zone.
    {
        public Rectangle Bounds { get; private set; } // The rectangular boundary of the goal zone.

        /// <summary>
        /// Constructor for the GoalZone.
        /// </summary>
        public GoalZone(Rectangle bounds) // Initialize with a specific rectangle.
        {
            Bounds = bounds; // Set the bounds property.
        }

        /// <summary>
        /// Checks if an entity is fully within the goal zone.
        /// </summary>
        public bool Contains(Vector2 position, int size) // Check if an entity with a given position and size is inside.
        {
            // Calculate the center point of the entity.
            float centerX = position.X + size / 2; // X-coordinate of the center.
            float centerY = position.Y + size / 2; // Y-coordinate of the center.

            // Check if the center point is within the bounds of the goal zone.
            return Bounds.Contains((int)centerX, (int)centerY); // Return true if contained, false otherwise.
        }

        /// <summary>
        /// Draws the goal zone on the screen.
        /// </summary>
        public void Draw(Graphics g) // Render the goal zone using Graphics object.
        {
            // Draw the goal zone with a semi-transparent green color.
            using (Brush brush = new SolidBrush(Color.FromArgb(100, 144, 238, 144))) // Create a light green brush.
            {
                g.FillRectangle(brush, Bounds); // Fill the rectangle area.
            }
            g.DrawRectangle(Pens.Green, Bounds); // Draw a solid green border.

            // Draw a label "GOAL" in the center.
            using (Font font = new Font("Arial", 12, FontStyle.Bold)) // Create a font for the label.
            {
                SizeF textSize = g.MeasureString("GOAL", font); // Measure the size of the text.
                // Draw the text centered in the goal zone.
                g.DrawString("GOAL", font, Brushes.Green,
                    Bounds.X + (Bounds.Width - textSize.Width) / 2,
                    Bounds.Y + (Bounds.Height - textSize.Height) / 2);
            }
        }
    }
}
