using System;
using System.Text;

namespace AkvelonTask
{
    public class FizzBuzzDetector
    {
        public FizzBuzzResult GetOverlappings(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input));
            }

            if (input.Length < 7 || input.Length > 100)
            {
                throw new ArgumentException("Input length must be from 7 to 100 symbols.");
            }

            StringBuilder result = new StringBuilder();

            int wordNumber = 0;
            int count = 0;
            int i = 0;

            while (i < input.Length)
            {
                if (!IsWordChar(input[i]))
                {
                    result.Append(input[i]);
                    i++;
                }
                else
                {
                    string word = "";

                    while (i < input.Length && IsWordChar(input[i]))
                    {
                        word += input[i];
                        i++;
                    }

                    wordNumber++;

                    if (wordNumber % 15 == 0)
                    {
                        result.Append("FizzBuzz");
                        count++;
                    }
                    else if (wordNumber % 3 == 0)
                    {
                        result.Append("Fizz");
                        count++;
                    }
                    else if (wordNumber % 5 == 0)
                    {
                        result.Append("Buzz");
                        count++;
                    }
                    else
                    {
                        result.Append(word);
                    }
                }
            }

            FizzBuzzResult fizzBuzzResult = new FizzBuzzResult();
            fizzBuzzResult.OutputString = result.ToString();
            fizzBuzzResult.Count = count;

            return fizzBuzzResult;
        }

        private bool IsWordChar(char symbol)
        {
            if (symbol >= 'A' && symbol <= 'Z')
            {
                return true;
            }

            if (symbol >= 'a' && symbol <= 'z')
            {
                return true;
            }

            if (symbol >= '0' && symbol <= '9')
            {
                return true;
            }

            if (symbol == '\'')
            {
                return true;
            }

            return false;
        }
    }
}