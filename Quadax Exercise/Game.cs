//Author: Ryan Snell
//Date: 8/26/2025

using System;
using System.Collections.Generic;
using System.Text;

namespace Quadax_Exercise
{
    class Game
    {
        private static Random _randomizer = new Random();
        private GuessAnalyzer _analyzer;
        private List<Turn> _turns = new List<Turn>();

        public Game() : this(GenerateCode()) { }

        public Game(string code)
        {
            Code = code;
            _analyzer = new GuessAnalyzer(Code);
        }//End Game

        //Generates the random code
        private static string GenerateCode(int length = 4)
        {
            var builder = new StringBuilder(length);
            for (var index = 0; index < length; index++)
                builder.Append(_randomizer.Next(1, 6));
            return builder.ToString();
        }   //End Generate Code

        public string Code { get; set; }
        public bool IsFinished { get; private set; }

        public string Guess(string guess)
        {
            var turn = new Turn
            {
                Number = _turns.Count + 1,
                Guess = guess,
                Response = _analyzer.Analyze(guess)
            }; 
            _turns.Add(turn);

            if (turn.Response == "++++")
            {
                IsFinished = true;
                return $"Congratulations, you won!\n(in only {turn.Number} turns)";
            }   //End If

            if (turn.Number > 9)
            {
                IsFinished = true;
                return $"Sorry, you didn't correctly guess the code.\n(the code was \"{Code}\")";
            }   //End If

            return turn.Response;
        }   //End Guess
    }   //End Class
}   //End namespace
