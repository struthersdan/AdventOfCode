namespace AdventOfCode2026.Puzzle4;

public static class Puzzle
{
   
    public static long PartOne(string inputName)
    {
        long instructionCount = 0;

        var rows = HelperMethods.GetRows(inputName);

        foreach (var row in rows)
        {
            instructionCount += GetShortestInstruction(row);
        }

        return instructionCount;
    }

    private static long GetShortestInstruction(string row)
    {
        var chars = row.ToCharArray().Except(['?']).Distinct().ToList();
        if (chars.Count == 0)
        {
            Console.WriteLine($"{row}: anything");
            return 1;
        }
        if (chars.Count == 1)
        {
            Console.WriteLine($"{row}: {chars[0]}" );
            return 1;
        }


        var stack = new PriorityQueue<string, int>();
        foreach (var c in chars)
        {
            stack.Enqueue($"{c}", 1);
        }

        while (stack.TryDequeue(out var instruction, out var length))
        {
            if(!row.RowContains(instruction)) continue;
            if (Matches(row, instruction))
            {
                Console.WriteLine($"{row}: {instruction}");
                return length;
            }
            foreach (var c in chars)
            {
                stack.Enqueue($"{instruction}{c}", length+1);
            }
        }

        throw new Exception();
    }

    private static bool Matches(string row, string instructions)
    {
        Console.WriteLine(instructions);
        if (row.Length == 0 || (instructions.Length > row.Length && instructions.InstructionsContains(row))) return true;
        if (!row.RowContains(instructions)) return false;
        return Matches(row.Remove(0, instructions.Length), instructions);
    }


    public static bool RowContains(this string row, string instructions)
    {
        for (int i = 0; i < instructions.Length; i++)
        {
            if (!(row[i] == '?' || instructions[i] == '?' || row[i] == instructions[i])) return false;
           
        }
        return true;
    }

    public static bool InstructionsContains(this string instructions, string row)
    {
        for (int i = 0; i < row.Length; i++)
        {
            if (!(row[i] == '?' || row[i] == instructions[i])) return false;
           
        }
        return true;
    }

    public static long PartTwo(string inputName)
    {

        long instructionCount = 0;

        var row = HelperMethods.GetRows(inputName).Aggregate((a, b) => $"{a}{b}");

        instructionCount += GetShortestInstructionPart2(row);

        return instructionCount;
    }

    private static long GetShortestInstructionPart2(string row)
    {
        
        for (int i = 1; i < row.Length; i++)
        {
            var isRightLength = true;
            var chunks = row.Chunk(i).ToArray();
            var initialChunk = chunks[0];
            for (int j = 1; j < chunks.Length; j++)
            {
                var curr = chunks[j];
                if (!curr.RowContains(initialChunk))
                {

                    isRightLength = false;
                    break;
                }
            }

            if (isRightLength) return i;
        }

        return -1;
    }

    public static bool RowContains(this char[] row, char[] instructions)
    {
        var a = row.Length >= instructions.Length ? row : instructions;
        var b = row.Length < instructions.Length ? row : instructions;


        for (int i = 0; i < b.Length; i++)
        {
            if (!(a[i] == '?' || b[i] == '?' || a[i] == b[i])) return false;
        }
        return true;
    }

}