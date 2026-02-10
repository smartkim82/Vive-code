using System; // Import the System namespace for basic functionalities.
using System.Windows.Forms; // Import Windows Forms namespace for GUI applications.

namespace ShepherdGame // Define the namespace for the Shepherd Game application.
{
    static class Program // Declare a static class for the program entry point.
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread] // Indicate that the COM threading model for the application is single-threaded apartment.
        static void Main() // The main method where execution begins.
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize(); // Initialize application configuration like High DPI support.
            Application.Run(new MainForm()); // Start the application message loop with the main form.
        }
    }
}
