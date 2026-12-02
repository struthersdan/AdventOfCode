namespace AdventOfCode2026.Puzzle2
{
    public static class Puzzle
    {
        private static string[][] GetColumns(string inputName) => File.ReadAllLines($"inputs/{inputName}")
            .Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries)).ToArray();

        public static long PartOne(string inputName)
        {
             long total = 0;

            var dict = BuildDictionary();
            var input = GetColumns(inputName)[0][0].ToCharArray();

            var init = 'r';

            foreach (var range in input)
            {
                total += dict[(init, range)];
                init = range;
            }
            return  total;
        }

        private static Dictionary<(char, char), int> BuildDictionary()
        {
            char[] chars = ['r', 'o', 'y', 'g', 'b', 'v'];
            var dict = new Dictionary<(char, char), int>();
            for (int i = 0; i < chars.Length; i++)
            {
                for (int j = 0; j < chars.Length; j++)
                {
                    var a = chars[i];
                    var b = chars[j];
                    if (i == j)
                    {
                        dict.Add((a, b), 6);
                    }

                    else if (i < j)
                    {
                        dict.Add((a, b), j - i);
                    }
                    else
                    {
                        dict.Add((a, b), 6 - (i - j));
                    }
                }
            }

            return dict;
        }


        public static long PartTwo(string inputName)
        {
            long total = 0;

            var dict = BuildDictionary();
            var input = GetColumns(inputName)[0][0].ToCharArray();

            input = RearrangeInput(input.ToList());

            var init = 'r';

            foreach (var range in input)
            {
                total += dict[(init, range)];
                init = range;
            }
            return  total;
        }

        private static char[] RearrangeInput(List<char> input)
        {
            return input.OrderByDescending(x => x == 'r')
                .ThenByDescending(x => x == 'v')
                .ThenByDescending(x => x == 'b')
                .ThenByDescending(x => x == 'g')
                .ThenByDescending(x => x == 'y')
                .ThenByDescending(x => x == 'o')
                .ToArray();
        }
    }
}