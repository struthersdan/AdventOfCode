namespace AdventOfCode2026.Puzzle2
{
    public static class Puzzle
    {
        private static string[][] GetColumns(string inputName) => File.ReadAllLines($"inputs/{inputName}")
            .Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries)).ToArray();

        public static long PartOne(string inputName)
        {
            var colors = GetColumns(inputName)[0][0].ToCharArray();
            return TravelColors(colors);
        }

        private static long TravelColors(char[] colors)
        {
            var colorDistances = BuildDictionary();

            var currentColor = 'r';


            long total = 0;
            foreach (var color in colors)
            {
                total += colorDistances[(currentColor, color)];
                currentColor = color;
            }

            return total;
        }

        private static Dictionary<(char, char), int>  BuildDictionary()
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

            
            var colors = GetColumns(inputName)[0][0].ToCharArray();

            colors = OrderFurthestFirst(colors.ToList());

            return TravelColors(colors);
        }

        private static char[] OrderFurthestFirst(List<char> input)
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