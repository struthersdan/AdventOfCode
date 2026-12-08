namespace AdventOfCode2026.Puzzle4
{
    [TestFixture]
    internal class Tests
    {
        const string PuzzleName = "Puzzle4";
        [TestCase($"{PuzzleName}/sample.txt", 16)]
        [TestCase($"{PuzzleName}/input.txt", 7931)]
        public void PartA(string inputName, long answer)
        {
            var result = Puzzle.PartOne(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }

        [TestCase($"{PuzzleName}/sample2.txt", 16)]
        [TestCase($"{PuzzleName}/input.txt", 1591)]
        public void PartB(string inputName, long answer)
        {
            var result = Puzzle.PartTwo(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
    }
}