namespace Utilities;

public static class HelperMethods
{

    public static string ReadSingleLine(string inputName) => File.ReadAllText($"inputs/{inputName}").Trim();

    public static string[] GetRows(string inputName) => File.ReadAllLines($"inputs/{inputName}");

    public static string[][] GetColumns(string inputName) => File.ReadAllLines($"inputs/{inputName}")
        .Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries)).ToArray();

    public static char[][] GetCharArray(string inputName) =>  HelperMethods.GetColumns(inputName).Select(x=> x[0].ToCharArray()).ToArray();

    public static char[][] Transpose(this char[][] original)
    {
        var transposed = new List<char[]>();

        for (int i = 0; i < original[0].Length; i++)
        {
            var transpose = new List<char>();
            foreach (var originalArray in original)
            {
                transpose.Add(originalArray[i]);
            }

            transposed.Add(transpose.ToArray());
        }

        return transposed.ToArray();
    }

    public static TCell[][] Transpose<TCell>(this TCell[][] original)
    {
        var transposed = new List<TCell[]>();

        for (int i = 0; i < original[0].Length; i++)
        {
            transposed.Add(original.Select(originalArray => originalArray[i]).ToArray());
        }

        return transposed.ToArray();
    }

    public static bool ContainsCoordinates<T>(this T[][] input, int i, int j)
    {
        return i >= 0 && i < input.Length && j >= 0 && j < input[i].Length;
    }

    public static bool SafeAccess(this char[][] input, int y, int x, out char c)
    {
        c = default;
        if (!input.ContainsCoordinates(y, x)) return false;
        c = input[y][x];
        return true;

    }

    public static void PrintGrid<TCell>(this TCell[][] input)
    {
        foreach (var t in input)
        {
            for (int j = 0; j < input[0].Length; j++)
            {
                Console.Write(t[j]);
            }

            Console.WriteLine();
        }
    }

    public enum GridDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    public static GridDirection RotateClockWise(GridDirection direction)
    {
        return direction switch
        {
            GridDirection.Up => GridDirection.Right,
            GridDirection.Down => GridDirection.Left,
            GridDirection.Left => GridDirection.Up,
            GridDirection.Right => GridDirection.Down,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }

    public static GridDirection RotateCounter(GridDirection direction)
    {
        return direction switch
        {
            GridDirection.Up => GridDirection.Left,
            GridDirection.Down => GridDirection.Right,
            GridDirection.Left => GridDirection.Down,
            GridDirection.Right => GridDirection.Up,
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }

    public static void WriteInput(this char[][] input)
    {
        foreach (var t in input)
        {
            for (int j = 0; j < input[0].Length; j++)
            {
                Console.Write(t[j]);
            }

            Console.WriteLine();
        }
    }

    public static (int i, int j) FindStart(char[][] maze, char c)
    {
        (int i, int j) start = (0, 0);

        for (int i = 0; i < maze.Length; i++)
        {
            for (int j = 0; j < maze[i].Length; j++)
            {
                if (maze[i][j] == c) return (i, j);
            }
        }

        return start;
    }



    public static int ManhattanDistance((int x, int y) point1, (int x, int y) point2)
    {
        return Math.Abs(point2.x - point1.x) + Math.Abs(point2.y - point1.y);
    }
}