//Author: Ryan Snell
//Date: 8/26/2025
using System;

namespace Quadax_Exercise
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome!");
            Console.WriteLine("\nI have generated a random code:");
            Console.WriteLine(" - Each digit falls between 1 and 6.");
            Console.WriteLine(" - The code only is 4 digits long.");
            Console.WriteLine("You have up to 10 tries to guess my secret code.");
            Console.WriteLine("After each guess, I will give you a 4 character response:");
            Console.WriteLine(" - A '+' character means your guess was correct in that position.");
            Console.WriteLine(" - A '-' character means that digit is in the code, but not in that position.");
            Console.WriteLine(" - A ' ' means that digit is not in the code at all.");
            Console.WriteLine("\nPlease enter your first guess now.");

            var game = new Game();

            do
            {
                Console.Write("\n> ");
                var guess = Console.ReadLine();

                Console.WriteLine(game.Guess(guess));

            } while (!game.IsFinished);
        }   //End Main
    }   //End class
}   //End namespace
