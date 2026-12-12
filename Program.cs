
/*
 * Author: Victor Baez
 * Date: December 10, 2026
 * Description: A Top 10 Scoreboard that allows users to
 * enter usernames and scores. New scores are automatically
 * organized from highest to lowest.
 */

using System;

class Program
{
    static void Main()
    {
        // Initial usernames and scores.
        string[] playerNames =
        {
            "Luiz",
            "Anthony",
            "Henry",
            "Hacniel",
            "Jandy",
            "Jacob",
            "Robert",
            "Gabriel",
            "Daniel",
            "Rafael"
        };

        int[] playerScores =
        {
            9000, 8888, 7777, 6666, 5555,
            1234, 444, 333, 222, 111
        };

        bool running = true;

        // Main program loop.
        while (running)
        {
            Console.Clear();

            // Scoreboard presentation.
            Console.WriteLine("Welcome to Victor's Score Board!\n");
            Console.WriteLine();

            for (int i = 0; i < playerNames.Length; i++)
            {
                Console.WriteLine(
                    "{0,-16} {1,4}",
                    playerNames[i],
                    playerScores[i]
                );
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.Write("Enter [N] New Score or [X] Exit: ");

            string choice = Console.ReadLine() ?? "";
            choice = choice.ToUpper();

            // Exit option.
            if (choice == "X")
            {
                running = false;

                Console.WriteLine();
                Console.WriteLine(
                    "Thank you for using Victor's Score Board! Have a nice day!"
                );
            }

            // New score option.
            else if (choice == "N")
            {
                string username;

                // Username validation.
                while (true)
                {
                    Console.Write("Username: ");
                    username = (Console.ReadLine() ?? "").Trim();

                    if (username.Length < 1 ||
                        username.Length > 16)
                    {
                        Console.WriteLine(
                            "Invalid username. Enter 1 to 16 characters."
                        );

                        continue;
                    }

                    // Check if username already exists.
                    bool usernameExists = false;

                    for (int i = 0; i < playerNames.Length; i++)
                    {
                        if (string.Equals(
                            username,
                            playerNames[i],
                            StringComparison.OrdinalIgnoreCase))
                        {
                            usernameExists = true;
                            break;
                        }
                    }

                    if (usernameExists)
                    {
                        Console.WriteLine("Username already in use.");
                        continue;
                    }

                    break;
                }

                int newScore;

                // Score validation.
                while (true)
                {
                    Console.Write("Score: ");

                    string scoreInput = Console.ReadLine() ?? "";

                    if (int.TryParse(scoreInput, out newScore) &&
                        newScore >= 0 &&
                        newScore <= 9999)
                    {
                        break;
                    }

                    Console.WriteLine(
                        "Invalid score. Enter a number from 0 to 9999."
                    );
                }

                // Find the correct position.
                int position = 9;

                while (position >= 0 &&
                       newScore > playerScores[position])
                {
                    position--;
                }

                position++;

                // Determine if the score qualifies.
                if (position >= 10)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Your score did not make the Top 10."
                    );
                }
                else
                {
                    // Shift existing players down.
                    for (int i = 9; i > position; i--)
                    {
                        playerNames[i] = playerNames[i - 1];
                        playerScores[i] = playerScores[i - 1];
                    }

                    // Insert the new player.
                    playerNames[position] = username;
                    playerScores[position] = newScore;

                    Console.WriteLine();
                    Console.WriteLine(
                        "New score successfully added to the Top 10!"
                    );
                }

                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
            }

            // Invalid menu selection.
            else
            {
                Console.WriteLine();
                Console.WriteLine(
                    "Invalid option. Please enter N or X."
                );

                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue...");
                Console.ReadLine();
            }
        }
    }
}
