using System;
using AkvelonTask;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AkvelonTask.Tests
{
    [TestClass]
    public class FizzBuzzDetectorTests
    {
        [TestMethod]
        public void ExampleInput_ShouldReturnCorrectResult()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            string input =
                "Mary had a little lamb\n" +
                "Little lamb, little lamb\n" +
                "Mary had a little lamb\n" +
                "It's fleece was white as snow";

            FizzBuzzResult result = detector.GetOverlappings(input);

            string expected =
                "Mary had Fizz little Buzz\n" +
                "Fizz lamb, little Fizz\n" +
                "Buzz had Fizz little lamb\n" +
                "FizzBuzz fleece was Fizz as Buzz";

            Assert.AreEqual(expected, result.OutputString);
            Assert.AreEqual(9, result.Count);
        }

        [TestMethod]
        public void ThirdWord_ShouldBeFizz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzResult result =
                detector.GetOverlappings("one two three four");

            Assert.AreEqual("one two Fizz four", result.OutputString);
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void FifthWord_ShouldBeBuzz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzResult result =
                detector.GetOverlappings("one two three four five six seven");

            Assert.AreEqual("one two Fizz four Buzz Fizz seven", result.OutputString);
            Assert.AreEqual(3, result.Count);
        }

        [TestMethod]
        public void FifteenthWord_ShouldBeFizzBuzz()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            string input =
                "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            FizzBuzzResult result = detector.GetOverlappings(input);

            Assert.IsTrue(result.OutputString.EndsWith("FizzBuzz"));
            Assert.AreEqual(7, result.Count);
        }

        [TestMethod]
        public void Symbols_ShouldNotBeCountedAsWords()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            FizzBuzzResult result =
                detector.GetOverlappings("one, two! three? four.");

            Assert.AreEqual("one, two! Fizz? four.", result.OutputString);
            Assert.AreEqual(1, result.Count);
        }

        [TestMethod]
        public void NullInput_ShouldThrowException()
        {
            FizzBuzzDetector detector = new FizzBuzzDetector();

            bool exceptionThrown = false;

            try
            {
                detector.GetOverlappings(null);
            }
            catch (ArgumentNullException)
            {
                exceptionThrown = true;
            }

            Assert.IsTrue(exceptionThrown);
        }
    }
}