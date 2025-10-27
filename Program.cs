// Number Guessing Game
// Author: Nathaniel Fraser
// Purpose: Practice control flow, loops, and input validation.

using System; // Provides access to Console and Random

class Program
{
    static void Main()
    {
        // Create a Random object for generating numbers
        Random random = new Random();

        // The computer picks a random number between 1 and 100
        int targetNumber = random.Next(1, 101);

        int guess = 0; // Store user's current guess
        int attempts = 0; // Track how many tries the player takes

        Console.WriteLine("🎯 Welcome to the Number Guessing Game!");
        Console.WriteLine("I'm thinking of a number between 1 and 100...");

        // Keep looping until the user guesses correctly
        while (guess != targetNumber)
        {
            Console.Write("\nEnter your guess: ");
            string input = Console.ReadLine(); // Get user input as text

            // Check if input is a valid integer
            bool isValid = int.TryParse(input, out guess);

            if (!isValid || guess < 1 || guess > 100)
            {
                Console.WriteLine("❌ Please enter a valid number between 1 and 100.");
                continue; // Skip to next loop iteration
            }

            attempts++; // Increase attempt count

            // Check the guess
            if (guess < targetNumber)
            {
                Console.WriteLine("📉 Too low! Try again.");
            }
            else if (guess > targetNumber)
            {
                Console.WriteLine("📈 Too high! Try again.");
            }
            else
            {
                Console.WriteLine($"✅ Correct! The number was {targetNumber}.");
                Console.WriteLine($"You guessed it in {attempts} attempts!");
            }
        }

        Console.WriteLine("\nThanks for playing!");
    }
}
