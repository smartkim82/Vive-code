// Import the System namespace to use classes like Console and Random
using System;

// Define the main class for our application
class Program
{
    // The entry point of our application, where execution begins
    static void Main(string[] args)
    {
        // Create a new instance of the Random class to generate random numbers
        Random random = new Random();

        // Generate a random integer between 1 and 100 (101 is exclusive) and store it in 'targetNumber'
        int targetNumber = random.Next(1, 101);

        // Initialize a variable to keep track of the number of attempts the user makes, starting at 0
        int attempts = 0;

        // Initialize a boolean variable to control the game loop, initially set to false (game not won yet)
        bool isCorrect = false;

        // Print a welcome message to the console
        Console.WriteLine("Welcome to the Number Guessing Game!");

        // Print instructions telling the user to guess a number between 1 and 100
        Console.WriteLine("I have picked a number between 1 and 100. Try to guess it!");

        // Start a loop that continues running as long as 'isCorrect' is false
        while (!isCorrect)
        {
            // Ask the user to enter their guess
            Console.Write("Enter your guess: ");

            // Read the line of text entered by the user
            string? input = Console.ReadLine();

            // Check if input is null (End of File/Stream) and exit if so
            if (input == null)
            {
                break;
            }

            // Declare an integer variable to store the parsed number
            int guess;

            // Try to parse the user's input string into an integer.
            // If successful, 'guess' will hold the number and the method returns true.
            // If it fails (e.g., user entered "abc"), it returns false.
            bool isValidNumber = int.TryParse(input, out guess);

            // Check if the input was NOT a valid number
            if (!isValidNumber)
            {
                // Inform the user that their input was invalid
                Console.WriteLine("That's not a valid number. Please enter a number.");

                // Skip the rest of the loop iteration and start over
                continue;
            }

            // Increment the attempts counter by 1 since we have a valid guess
            attempts++;

            // Check if the user's guess is less than the target number
            if (guess < targetNumber)
            {
                // If it is, give the hint "Up!"
                Console.WriteLine("Up!");
            }
            // Check if the user's guess is greater than the target number
            else if (guess > targetNumber)
            {
                // If it is, give the hint "Down!"
                Console.WriteLine("Down!");
            }
            // If the guess is neither less nor greater, it must be equal to the target number
            else
            {
                // Print a success message including the total number of attempts
                Console.WriteLine("Success! You guessed the number in " + attempts + " attempts.");

                // Set 'isCorrect' to true to exit the loop
                isCorrect = true;
            }
        }

        // Wait for the user to press a key before closing the console window (optional, good for direct execution)
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
