using System.Reflection.Metadata.Ecma335;

namespace AdventOfCode2026.Puzzle6;

public static class Puzzle
{
    
    public static long PartOne(string inputName)
    {
        var rows = HelperMethods.GetRows(inputName);
        var nodes = BuildNodes(rows);

        var outer =  nodes.Where(x => x.Value.Count < 4).ToList();
        while (nodes.Count > 1)
        {
            foreach (var (key, attachedNodes) in outer)
            {
                nodes.Remove(key);
                foreach (var attachedNode in attachedNodes)
                {
                    nodes[attachedNode].Remove(key);
                }
            }

            outer = nodes.Where(x => x.Value.Count < 4).ToList();
        }

       

        return long.Parse(nodes.First().Key);
    }

    private static Dictionary<string, HashSet<string>> BuildNodes(string[] rows)
    {
        var list = new Dictionary<string, HashSet<string>>();
        foreach (var row in rows)
        {
            var sections = row.Split("-");
            var first = sections[0];
            var second = sections[1].Split(",");
            if(list.TryGetValue(first, out var existingList))
            {
                foreach (var item in second)
                {
                    existingList.Add(item);
                }
            }
            else
            {
                list.Add(first, second.ToHashSet());
            }

            foreach (var item in second)
            {
                if(list.TryGetValue(item, out var itemList))
                {
                    itemList.Add(first);
                }
                else
                {
                    list.Add(item, [first]);
                }
            }

        }

        return list;
    }

    //public static string PartTwoSample(string inputName)
    //{
    //    var rows = HelperMethods.GetRows(inputName);
    //    var nodes = BuildNodes(rows);
    //    var outer =  nodes.Where(x => x.Value.Count < 4).ToList();
    //    var coordinates = new Dictionary<string, Coordinates>();

    //    var corners = nodes.Where(x => x.Value.Count == 2);

    //    foreach (var corner in corners)
    //    {
    //        if()
    //    }
    //    while (nodes.Count > 1)
    //    {
    //        foreach (var (key, attachedNodes) in outer)
    //        {
    //            nodes.Remove(key);
    //            foreach (var attachedNode in attachedNodes)
    //            {
    //                nodes[attachedNode].Remove(key);
    //            }
    //        }

    //        outer = nodes.Where(x => x.Value.Count < 4).ToList();
    //    }



    //    return coordinates["7"].ToString();
    //}


    //public static readonly Coordinates location1 = new Coordinates(47, 30);
    //public static readonly  Coordinates location2 = new Coordinates(29, 59);
    //public static readonly  Coordinates location3 = new Coordinates(56, 35);

    //public static string PartTwo(string inputName, string nodeKey)
    //{
        
    //    var rows = HelperMethods.GetRows(inputName);
    //    var nodes = BuildNodes(rows);
    //    var outer =  nodes.Where(x => x.Value.Count < 4).ToList();
    //    var coordinatesGroups = new List<Dictionary<string, Coordinates>>();

    //    var corners = nodes.Where(x => x.Value.Count == 2)
    //    {
    //        foreach (var corner in corners)
    //        {
    //            coordinatesGroups.Add(AlignNodes(nodes, corner, new Dictionary<string, Coordinates> {{corner.Key, new Coordinates(0,0)}}, Direction.Left));
    //            coordinatesGroups.Add(AlignNodes(nodes, corner, new Dictionary<string, Coordinates> {{corner.Key, new Coordinates(0,0)}}, Direction.Down));
    //        }
    //    }
    //}

    //private static Dictionary<string, Coordinates> AlignNodes(Dictionary<string, HashSet<string>> nodes, KeyValuePair<string, HashSet<string>> node, Dictionary<string, Coordinates> coordinates, Direction direction)
    //{
    //    switch (direction)
    //    {
    //        case Direction.Down:
    //            if (node.Value.Count == 2)
    //            {
    //                coordinates.Add(node.Value.ToArray[0], new Coordinates(coordinates.y+1, coordinates.x));
    //            }
    //            break;
    //        case Direction.Left:
    //            break;
    //        default:
    //            throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
    //    }
    //    return coordinates;
    //}

    //private static bool IsTopLeft(KeyValuePair<string, HashSet<string>> corner, out object answer)
    //{
    //    if(StartsLeft(corner, Direction.Down, out answer)){
    //        return answer;
    //    }
    //}

    //private static bool StartsLeft(KeyValuePair<string, HashSet<string>> corner, Direction direction, out object answer)
    //{

    //}


    public struct Node
    {
        public int Value { get; set; }
        public List<int> Neigh { get; set; }
        public Coordinates Coordinates { get; set; }
    }

    public enum Direction
    {
        Down,
        Left
    }

    public readonly record struct Coordinates(int y, int x)
    {
        public override string ToString()
        {
            return $"{y},{x}";
        }
    }
}