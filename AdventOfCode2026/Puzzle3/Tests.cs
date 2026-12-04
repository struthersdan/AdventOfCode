namespace AdventOfCode2026.Puzzle3
{
    [TestFixture]
    internal class Tests
    {
        const string PuzzleName = "Puzzle3";
        [TestCase($"{PuzzleName}/sample.txt", 5)]
        [TestCase($"{PuzzleName}/input.txt", 298)]
        public void PartA(string inputName, long answer)
        {
            var result = Puzzle.PartOneFast(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }

        [TestCase($"{PuzzleName}/sample2.txt", 6)]
        [TestCase($"{PuzzleName}/input.txt", 1119)]
        public void PartB(string inputName, long answer)
        {
            var result = Puzzle.PartTwoFast(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
    }
}