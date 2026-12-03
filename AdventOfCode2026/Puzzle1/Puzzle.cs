namespace AdventOfCode2026.Puzzle1
{
    public static class Puzzle
    {
        

        public static long PartOne(string inputName)
        {
            var numbers = HelperMethods.GetRows(inputName).Select(int.Parse);
            return numbers.CountBy(x => x)
                .OrderByDescending(x => x.Value)
                .Take(3)
                .Select(x => x.Key)
                .Aggregate((a, b) => a * b);
        }

        public static long PartTwo(string inputName)
        {
            var numbers = HelperMethods.GetRows(inputName).Select(int.Parse);

            return numbers.CountBy(x=>x).
                OrderBy(x=>x.Value)
                .Take(3)
                .Select(x => x.Key)
                .Aggregate((a, b) => a * b);
        }
    }
}