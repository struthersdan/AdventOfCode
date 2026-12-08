using Microsoft.VisualBasic;

namespace AdventOfCode2026.Puzzle5;

public static class Puzzle
{
    public static long PartOne(List<Button> inputName)
    {
        HashSet<long> values = new HashSet<long>();
        foreach (var button1 in inputName)
        {
            foreach (var button2 in inputName)
            {
                foreach (var button3 in inputName)
                {
                    long initial = 0;
                    initial = ApplyButton(initial, button1);
                    initial = ApplyButton(initial, button2);
                    initial = ApplyButton(initial, button3);

                    values.Add(initial);
                }
            }
        }

        return values.Sum();
    }

    private static long ApplyButton(long initial, Button button1)
    {
        switch (button1.ButtonType)
        {
            case ButtonType.Append:
                return initial * 10 + button1.Amount;
            case ButtonType.Multiply:
                return initial * button1.Amount;
            case ButtonType.Divide:
                return initial / button1.Amount;
            case ButtonType.Replace:
                var result = initial.ToString().Replace(button1.Target, button1.Amount.ToString().ToCharArray()[0]);
                return long.Parse(result);
            case ButtonType.Octal:
                return long.Parse(Convert.ToString(initial, 8));
            case ButtonType.Backspace:
                if (initial < 10) return 0;
                return initial / 10;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }


    public static long PartTwo(List<Button> inputName)
    {
        HashSet<long> found = new();

        var stack = new PriorityQueue<Button, long>();
        AddButtons(inputName, stack, 0);

        while (stack.TryDequeue(out var curr, out var init))
        {
            var result = ApplyButton(init, curr);
            if (result > 9999 || !found.Add(result)) continue;
            AddButtons(inputName, stack, result);
        }

        return found.Sum();
    }

    private static void AddButtons(List<Button> inputName, PriorityQueue<Button, long> stack, long init)
    {
        foreach (var button in inputName)
        {
            stack.Enqueue(button, init);
        }
    }

    public record Button(ButtonType ButtonType, int Amount = 0, char Target ='0')
    {
    }

    public enum ButtonType
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }
}