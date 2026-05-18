using System;
using System.Collections.Generic;
using System.Linq;

namespace wisielec
{
    public class HangmanGame
    {
        private static readonly Random _random = new Random();
        private readonly HashSet<char> _guessedCorrect = new HashSet<char>();
        private readonly HashSet<char> _guessedWrong = new HashSet<char>();

        private static readonly string[] _wordPool =
        {
            "KOMPUTER", "TELEWIZOR", "SAMOCHOD", "ROWER", "TELEFON",
            "OKNO", "DRZWI", "KWIATEK", "ZEGAREK", "LODZ",
            "PIWO", "WODA", "KSIĄŻKA", "SZKOLA", "PRACA"
        };

        public string SecretWord { get; }
        public int WrongGuesses => _guessedWrong.Count;
        public int MaxWrongGuesses => 6;

        public bool IsWon => SecretWord.All(c => c == ' ' || _guessedCorrect.Contains(c));
        public bool IsLost => WrongGuesses >= MaxWrongGuesses;
        public bool IsGameOver => IsWon || IsLost;

        public string DisplayWord
        {
            get
            {
                return string.Join(" ", SecretWord.Select(c =>
                    c == ' ' ? "/" : (_guessedCorrect.Contains(c) ? c.ToString() : "_")));
            }
        }

        public HangmanGame()
        {
            SecretWord = GetRandomWord().ToUpper();
        }

        private string GetRandomWord()
        {
            return _wordPool[_random.Next(_wordPool.Length)];
        }

        public bool Guess(char letter)
        {
            if (IsGameOver)
                return false;

            letter = char.ToUpperInvariant(letter);

            if (_guessedCorrect.Contains(letter) || _guessedWrong.Contains(letter))
                return false;

            if (SecretWord.Contains(letter))
            {
                _guessedCorrect.Add(letter);
                return true;
            }
            else
            {
                _guessedWrong.Add(letter);
                return false;
            }
        }
    }
}