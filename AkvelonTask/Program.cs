using System;
using System.Threading.Channels;

namespace AkvelonTask
{
    class Program
    {
        static void Main(string[] args)
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            string input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" + 
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            FizzBuzzResult result = detector.GetOverlappings(input);

            Console.WriteLine(result.OutputString);
            Console.WriteLine("count: " + result.Count);

            Console.ReadLine();
        }

    }
}