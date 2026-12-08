using static AdventOfCode2026.Puzzle5.Puzzle;

namespace AdventOfCode2026.Puzzle5
{
    [TestFixture]
    internal class Tests
    {
        public static readonly List<Button> SampleButtons = new()
        {
            new Button(ButtonType.Append, 9),
            new Button(ButtonType.Multiply, 9),
            new Button(ButtonType.Divide, 2),
            new Button(ButtonType.Replace, 9, '1'),
            new Button(ButtonType.Octal), new Button(ButtonType.Backspace)
        };

        public static readonly List<Button> PuzzleButtons = new()
        {
            new(ButtonType.Multiply, 9),
            new(ButtonType.Backspace),
            new(ButtonType.Octal),
            new(ButtonType.Divide, 2),
            new(ButtonType.Append, 9),
            new(ButtonType.Replace, 1, '0'),
            new(ButtonType.Multiply, 7),
            new(ButtonType.Append, 5),
            new(ButtonType.Replace, 9, '1')
        };

        public static IEnumerable<TestCaseData> PartATestCases =>
        [
            new TestCaseData(SampleButtons, 4268L),
            new TestCaseData(PuzzleButtons, 21813L)
        ];

        const string PuzzleName = "Puzzle5";

        [TestCaseSource(nameof(PartATestCases))]
        public void PartA(List<Button> inputName, long answer)
        {
            var result = Puzzle.PartOne(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }

        public static IEnumerable<TestCaseData> PartBTestCases =>
        [
            new TestCaseData(SampleButtons, 35332647L),
            new TestCaseData(PuzzleButtons, 840L)
        ];

        [TestCaseSource(nameof(PartBTestCases))]
        public void PartB(List<Button> inputName, long answer)
        {
            var result = Puzzle.PartTwo(inputName);
            Assert.That(result, Is.EqualTo(answer));
            Console.WriteLine(result);
        }
    }
}