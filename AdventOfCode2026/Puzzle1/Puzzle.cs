namespace AdventOfCode2026.Puzzle1
{
    public static class Puzzle
    {
        private static string[][] GetColumns(string inputName) => File.ReadAllLines($"inputs/{inputName}")
            .Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries)).ToArray();

        public static long PartOne(string inputName)
        {
            var numbers = GetColumns(inputName).Select(x => int.Parse(x[0]));
            var numDict = new Dictionary<int, int>();
            foreach (var number in numbers)
            {
                if (!numDict.TryAdd(number, 1))
                    numDict[number]++;
            }

            return numDict.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).Aggregate((a, b) => a * b);
        }

        public static long PartTwo(string inputName)
        {
            var numbers = GetColumns(inputName).Select(x => int.Parse(x[0]));
            var numDict = new Dictionary<int, int>();
            foreach (var number in numbers)
            {
                if (!numDict.TryAdd(number, 1))
                    numDict[number]++;
            }

            return numDict.OrderBy(x => x.Value)
                .Take(3)
                .Select(x => x.Key)
                .Aggregate((a, b) => a * b);
        }
    }
}