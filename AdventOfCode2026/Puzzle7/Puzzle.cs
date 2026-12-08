using System.Collections;
using System.Data;

namespace AdventOfCode2026.Puzzle7;

public static class Puzzle
{
    public static string PartOne(string inputName)
    {
        var instructions = BuildInstructions(inputName);
        var location = FindLocation(instructions, "SHOVEL");
        return $"{location.y},{location.x}";
    }

    private static Coordinates FindLocation(List<Instruction> instructions, string location)
    {
        var knownLocations = new Dictionary<string, Coordinates>();

        foreach (var locationInstruction in instructions.OfType<LocationInstruction>())
        {
            knownLocations.Add(locationInstruction.location, locationInstruction.coordinates);
        }

        var locations = instructions.Except(instructions.OfType<LocationInstruction>()).ToList();

        var stack = new Stack<Instruction>();
        var startingLocation = locations.FirstOrDefault(x => x.location == location);
        if(startingLocation != null)stack.Push(startingLocation);
        while (stack.Count > 0 && !knownLocations.ContainsKey(location))
        {
            var curr = stack.Peek();
            switch (curr)
            {
                case DistanceInstruction di when knownLocations.TryGetValue(di.fromLocation, out var fromLocation):
                    knownLocations.Add(di.location, AddCoordinates(di.distances, fromLocation));
                    stack.Pop();
                    break;
                case DistanceInstruction di:
                    var next = locations
                        .FirstOrDefault(x => x.location == di.fromLocation);
                    if(next != null) stack.Push(next);
                    break;
                case BetweenInstruction bi when knownLocations.TryGetValue(bi.firstLocation, out var firstLocation) &&
                                                knownLocations.TryGetValue(bi.secondLocation, out var secondLocation):
                    knownLocations.Add(bi.location, GetMiddle(firstLocation, secondLocation));
                    stack.Pop();
                    break;
                case BetweenInstruction bi:
                    var first = locations
                        .FirstOrDefault(x => x.location == bi.firstLocation);
                    if(first != null) stack.Push(first);
                    var second = locations
                        .FirstOrDefault(x => x.location == bi.secondLocation);
                    if(second != null) stack.Push(second);
                    break;
                default:
                    stack.Pop();
                    break;
            }
        }

        return knownLocations[location];
    }

    private static Coordinates GetMiddle(Coordinates firstLocation, Coordinates secondLocation)
    {
        return new Coordinates((firstLocation.y + secondLocation.y) / 2,
            (firstLocation.x + secondLocation.x) / 2);
    }

    private static Coordinates AddCoordinates(Coordinates distances, Coordinates fromLocation)
    {
        return new Coordinates(fromLocation.y + distances.y, fromLocation.x + distances.x);
    }

    private static List<Instruction> BuildInstructions(string inputName)
    {
        var instructions = new List<Instruction>();
        var rows = HelperMethods.GetRows(inputName);

        foreach (var row in rows)
        {
            var sections = row.Split(" ");
            var location = sections[0];

            if (row.Contains("is at"))
            {
                instructions.Add(new LocationInstruction(location, ParseCoordinates(sections[3])));
            }
            else if (row.Contains("from"))
            {
                instructions.Add(new DistanceInstruction(location, sections[4], ParseCoordinates(sections[2])));
            }
            else if (row.Contains("between"))
            {
                instructions.Add(new BetweenInstruction(location, sections[3], sections[5]));
            }
        }

        return instructions;
    }

    private static Coordinates ParseCoordinates(string section)
    {
        var parts = section.Split(",").Select(int.Parse).ToArray();
        return new Coordinates(parts[0], parts[1]);
    }

    public static string PartTwo(string inputName)
    {
        var instructions = BuildInstructions(inputName);
        var location = FindLocation(instructions, "X");
        return $"{location.y},{location.x}";
    }


    public record Coordinates(int y, int x);

    public abstract record Instruction(string location);

    public record LocationInstruction(string location, Coordinates coordinates) : Instruction(location);

    public record DistanceInstruction(string location, string fromLocation, Coordinates distances)
        : Instruction(location);

    public record BetweenInstruction(string location, string firstLocation, string secondLocation)
        : Instruction(location);
}