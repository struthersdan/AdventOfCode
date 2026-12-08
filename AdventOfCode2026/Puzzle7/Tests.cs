namespace AdventOfCode2026.Puzzle7
{
    [TestFixture]
    internal class Tests
    {
        const string PuzzleName = "Puzzle7";
        [TestCase($"{PuzzleName}/sample.txt", "10185,13797")]
        [TestCase($"{PuzzleName}/input.txt", "15794,14080")]
        public void PartA(string inputName, string answer)
        {
            var result = Puzzle.PartOne(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
        
        [TestCase($"{PuzzleName}/input.txt", "10185,13797")]
        public void PartB(string inputName, string answer)
        {
            var result = Puzzle.PartTwo(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
    }
}