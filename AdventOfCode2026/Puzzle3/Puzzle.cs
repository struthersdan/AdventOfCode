namespace AdventOfCode2026.Puzzle3;

public static class Puzzle
{
    public static long PartOne(string inputName)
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
                squareCount += CheckAllCorners(grid, y, x);
            }
        }

        return squareCount;
    }


   

    private static HashSet<Coordinate> FindPoints(char[][] grid)
    {
        var points = new HashSet<Coordinate>();
        for (int y = 0; y < grid.Length; y++)
        {
            var row = grid[y];
            for (int x = 0; x < row.Length; x++)
            {
                if (row[x] == '#') points.Add(new Coordinate(y, x));

            }
        }

        return points;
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

    private static long CheckAllCorners(char[][] grid, int y, int x)
    {
        long squareCount = 0;
        for (int y1 = y; y1 < grid.Length; y1++)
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

    public static long PartTwoFast(string inputName)
    {
        var grid = HelperMethods.GetCharArray(inputName);

        var points = FindPoints(grid);
        

        long squareCount = 0;

        foreach (var point1 in points)
        {
            foreach (var point2 in points)
            {
                if( point2.y <= point1.y || point2.x < point1.x) continue;

                var xDist = point2.x - point1.x;
                var yDist = point2.y - point1.y;
                if(!points.Contains(new Coordinate(point2.y + xDist, point2.x - yDist))) continue;
                if (!points.Contains(new Coordinate(point1.y + xDist, point1.x - yDist))) continue;
                squareCount++;
            }
        }

        return squareCount;
    }

    public static long PartOneFast(string inputName)
    {
        var grid = HelperMethods.GetCharArray(inputName);

        var points = FindPoints(grid);
        

        long squareCount = 0;

        foreach (var point1 in points)
        {
            foreach (var point2 in points)
            {
                if(point2 == point1) continue;
                if( point2.y != point1.y || point2.x < point1.x) continue;

                var xDist = point2.x - point1.x;
                if(!points.Contains(point2 with {y = point2.y + xDist})) continue;
                if (!points.Contains(point1 with {y = point1.y + xDist})) continue;
                squareCount++;
            }
        }

        return squareCount;
    }

    private static void PrintFoundSquare(char[][] grid, Coordinate topLeftCoordinates, Coordinate topRightCoordinates,
        Coordinate bottomLeftCoordinates, Coordinate bottomRightCoordinates)
    {
        grid[topLeftCoordinates.y][topLeftCoordinates.x] = '@';
        grid[topRightCoordinates.y][topRightCoordinates.x] = '@';
        grid[bottomLeftCoordinates.y][bottomLeftCoordinates.x] = '@';
        grid[bottomRightCoordinates.y][bottomRightCoordinates.x] = '@';
        grid.PrintGrid();
        Console.WriteLine();
        grid[topLeftCoordinates.y][topLeftCoordinates.x] = '#';
        grid[topRightCoordinates.y][topRightCoordinates.x] = '#';
        grid[bottomLeftCoordinates.y][bottomLeftCoordinates.x] = '#';
        grid[bottomRightCoordinates.y][bottomRightCoordinates.x] = '#';
    }

    private record struct Coordinate(int y, int x)
    {
    }

}