namespace AdventOfCode2026.Puzzle3;

public static class Puzzle
{
    public static long PartOne(string inputName)
    {
        var grid = HelperMethods.GetCharArray(inputName);

        long squareCount = 0;

        for (int i = 0; i < grid.Length - 1; i++)
        {
            var row = grid[i];
            for (int j = 0; j < row.Length - 1; j++)
            {
                var topLeft = row[j];
                if (topLeft != '#') continue;
                for (int k = j + 1; k < row.Length; k++)
                {
                    var topRight = row[k];
                    if (topRight != '#') continue;
                    var bottom = i + k - j;
                    if (bottom >= grid.Length) continue;
                    var bottomLeft = grid[i + k - j][j];
                    if (bottomLeft != '#') continue;
                    var bottomRight = grid[i + k - j][k];
                    if (bottomRight != '#') continue;
                    squareCount++;
                }
            }
        }

        return squareCount;
    }

    public static long PartTwo(string inputName)
    {
        var grid = HelperMethods.GetCharArray(inputName);

        long squareCount = 0;

        for (int y = 0; y < grid.Length - 1; y++)
        {
            var row = grid[y];
            for (int x = 0; x < row.Length - 1; x++)
            {
                var topLeft = row[x];
                if (topLeft != '#') continue;
                squareCount += CheckStraightCorners(grid, y, x);
                squareCount += CheckRotatedCorners(grid, y, x);
            }
        }

        return squareCount;
    }

    private static long CheckStraightCorners(char[][] grid, int y, int x)
    {
        var row = grid[y];
        long squareCount = 0;
        for (int x2 = x + 1; x2 < row.Length; x2++)
        {
            var topRight = row[x2];
            if (topRight != '#') continue;
            var bottom = y + x2 - x;
            if (bottom >= grid.Length) continue;
            var bottomLeft = grid[y + x2 - x][x];
            if (bottomLeft != '#') continue;
            var bottomRight = grid[y + x2 - x][x2];
            if (bottomRight != '#') continue;
            squareCount++;
        }

        return squareCount;
    }

    private static long CheckRotatedCorners(char[][] grid, int y, int x)
    {
        long squareCount = 0;
        for (int y1 = y + 1; y1 < grid.Length; y1++)
        {
            var nextRow = grid[y1];
            for (int x1 = x + 1; x1 < nextRow.Length; x1++)
            {
                var xTransform = x1 - x;
                var yTransform = y1 - y;
                var topRightCoordinates = new Coordinate(y + yTransform, x + xTransform); 
                if (!grid.SafeAccess(topRightCoordinates.y, topRightCoordinates.x, out var topRight) || topRight != '#') continue;
                var bottomRightCoordinates =
                    new Coordinate(topRightCoordinates.y + xTransform, topRightCoordinates.x - yTransform);
                if (!grid.SafeAccess(bottomRightCoordinates.y, bottomRightCoordinates.x, out var bottomRight) || bottomRight != '#') continue;
                var bottomLeftCoordinates = new Coordinate(bottomRightCoordinates.y - yTransform,
                    bottomRightCoordinates.x - xTransform);
                if (!grid.SafeAccess(bottomLeftCoordinates.y, bottomLeftCoordinates.x, out var bottomLeft) ||
                    bottomLeft != '#') continue;

                //PrintFoundSquare(grid, y, x, topRightCoordinates, bottomLeftCoordinates, bottomRightCoordinates);
                squareCount++;
            }
        }


        return squareCount;
    }

    private static void PrintFoundSquare(char[][] grid, int y, int x, Coordinate topRightCoordinates,
        Coordinate bottomLeftCoordinates, Coordinate bottomRightCoordinates)
    {
        grid[y][x] = '@';
        grid[topRightCoordinates.y][topRightCoordinates.x] = '@';
        grid[bottomLeftCoordinates.y][bottomLeftCoordinates.x] = '@';
        grid[bottomRightCoordinates.y][bottomRightCoordinates.x] = '@';
        grid.PrintGrid();
        Console.WriteLine();
        grid[y][x] = '#';
        grid[topRightCoordinates.y][topRightCoordinates.x] = '#';
        grid[bottomLeftCoordinates.y][bottomLeftCoordinates.x] = '#';
        grid[bottomRightCoordinates.y][bottomRightCoordinates.x] = '#';
    }

    public record Coordinate(int y, int x);

}