using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumeberGuess
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            int randomNum;
            int playerGuess;
            int attempts;
            bool game = true;
            String firstName;
            String lastName;
            String fullName;
            String respond;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Enter Firstname: ");
            Console.ResetColor();
            firstName = Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Enter Lastname: ");
            Console.ResetColor();
            lastName = Console.ReadLine();
            Console.WriteLine();

            fullName = firstName + " " + lastName;
            Console.WriteLine("Welcome to number guessing game " + fullName + "!");

            while (game)
            {
                randomNum = random.Next(1, 100);
                attempts = 0;
                playerGuess = 0;
                respond = "";

                while (playerGuess != randomNum)
                {
                    try
                    {
                        Console.WriteLine();
                        Console.Write("Guess a random number from 1-100: ");
                        playerGuess = Convert.ToInt32(Console.ReadLine());

                        if (playerGuess < randomNum)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine();
                            Console.WriteLine("\tToo Low!");
                            Console.ResetColor();
                        }
                        else if (playerGuess > randomNum)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine();
                            Console.WriteLine("\tToo High!");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine();
                            Console.WriteLine("\tCorrect!");
                            Console.ResetColor();
                        }
                    }
                    catch (FormatException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("Please enter a valid number!");
                        Console.ResetColor();
                    }
                    attempts++;
                }
                Console.WriteLine();
                Console.WriteLine("\tAttempts: " + attempts);

                while (respond != "YES" && respond != "NO")
                {
                    Console.WriteLine();
                    Console.Write("Do you want to play again? yes/no - ");
                    respond = Console.ReadLine();
                    respond = respond.ToUpper();

                    if (respond == "YES")
                    {
                        game = true;
                    }
                    else if (respond == "NO")
                    {
                        game = false;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine();
                        Console.WriteLine("Please enter yes/no only!");
                        Console.ResetColor();
                    }
                }
            }
            Console.WriteLine();
            Console.WriteLine("----->Thanks for playing<-----");

            Console.ReadKey();
        }
    }
}
