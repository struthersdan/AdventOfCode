namespace AdventOfCode2026.Puzzle1
{
    [TestFixture]
    internal class Tests
    {
        [TestCase("Puzzle1/sample.txt", 186276)]

        [TestCase("Puzzle1/input.txt", 369234600)]
        public void PartA(string inputName, int answer)
        {
            var result = Puzzle.PartOne(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }

        [TestCase("Puzzle1/sample.txt", 193050)]

        [TestCase("Puzzle1/input.txt", 449414595)]
        public void PartB(string inputName, int answer)
        {
            var result = Puzzle.PartTwo(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
    }
}