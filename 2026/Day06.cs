using AdventOfCode.Utils;

namespace AdventOfCode._2026;

internal class Day06 : DayRunner<Day06.Light[]>
{
    public override Light[] Parse(FileReference file)
    {
        var lights = new List<Light>();
        foreach (var line in file.GetLines())
        {
            var parts = line.Split('-', 2);
            if (parts.Length != 2)
                throw new InvalidOperationException($"Couldn't find separator: {line}");
            var id = parts[0].ToInt();
            var connections = parts[1].SplitInts(',');
            lights.Add(new(id, [.. connections]));
        }
        return [.. lights];
    }

    public override void Part1(Light[] data, RunSettings settings)
    {
        var allConnections = GetAllConnections(data);
        var size = GetSquareSize(allConnections);
        var corners = FindCorners(allConnections);
        var map = new Array2D<int>(size, size);
        var locations = new Dictionary<int, Position>();
        FillMapEdges(map, corners[0], allConnections, locations);
        FillMapCenter(map, allConnections, locations);
        var center = GetCenter(map);
        Console.WriteLine($"The center is {center}");
    }

    public override void Part2(Light[] data, RunSettings settings)
    {
        var allConnections = GetAllConnections(data);
        var size = GetSquareSize(allConnections);
        var corners = FindCorners(allConnections);
        var map = new Array2D<int>(size, size);
        var locations = new Dictionary<int, Position>();
        FillMapEdges(map, corners[0], allConnections, locations);
        FillMapCenter(map, allConnections, locations);

        var adjustedMap = AdjustOrientation(map);
        var pos1 = adjustedMap.FindPositions(1).FirstOrDefault((-1, -1));
        var pos2026 = adjustedMap.FindPositions(2026).FirstOrDefault((-1, -1));
        if (pos1.X < 0 || pos2026.X < 0)
            throw new InvalidOperationException("Couldn't find lights 1 & 2026");
        Console.WriteLine($"Light 2026 is at {pos2026 - pos1 + LIGHT1_POS}");
    }

    private static Array2D<int> AdjustOrientation(Array2D<int> map)
    {
        for (var i = 0; i < 4; ++i)
        {
            if (IsValidOrientation(map))
                return map;
            var flipX = map.AsFlippedX();
            if (IsValidOrientation(flipX))
                return flipX;
            var flipY = map.AsFlippedY();
            if (IsValidOrientation(flipY))
                return flipY;
            var transposed = map.AsTransposed();
            if (IsValidOrientation(transposed))
                return transposed;
            map = map.AsClockwiseRotated();
        }
        throw new InvalidOperationException("No valid orientation found");
    }

    private static bool IsValidOrientation(Array2D<int> map)
    {
        // Find light 1
        var pos1 = map.FindPositions(1).FirstOrDefault((-1, -1));
        if (pos1.X < 0)
            throw new InvalidOperationException("Couldn't find light 1");
        // Check if light 2 is at the correct position
        var pos2 = pos1 + (LIGHT2_POS - LIGHT1_POS);
        if (!pos2.IsInside(map) || map[pos2] != 2)
            return false;
        // Check if light 3 is at the correct position
        var pos3 = pos1 + (LIGHT3_POS - LIGHT1_POS);
        return pos3.IsInside(map) && map[pos3] == 3;
    }

    private static int GetCenter(Array2D<int> map)
    {
        return map[map.Width / 2, map.Height / 2];
    }

    private static void FillMapCenter(Array2D<int> map, Dictionary<int, HashSet<int>> allConnections, Dictionary<int, Position> locations)
    {
        var queue = new Queue<int>();
        // Starts with unlocated neighbors for the light at 1,0
        foreach (var neighbor in allConnections[map[1, 0]])
        {
            if (!locations.ContainsKey(neighbor))
                queue.Enqueue(neighbor);
        }
        while (queue.Count > 0)
        {
            var id = queue.Dequeue();

            // Get positions that are in common with all neighboring lights' neighboring free positions
            var positions = new HashSet<Position>();
            foreach (var neighbor in allConnections[id])
            {
                if (locations.TryGetValue(neighbor, out var location))
                {
                    var freePositions = Directions.All.Select(dir => location + dir).Where(pos => pos.IsInside(map) && map[pos] == 0);
                    if (positions.Count == 0)
                    {
                        // Init set of positions
                        foreach (var pos in freePositions)
                            positions.Add(pos);
                    }
                    else
                    {
                        positions.IntersectWith(freePositions);
                        if (positions.Count == 0) // No position available, stop early
                            break;
                    }
                }
            }
            if (positions.Count != 1) // This light cannot be specifically located
                continue;
            // Found location
            var newPosition = positions.First();
            map[newPosition] = id;
            locations[id] = newPosition;
            // Clear queue since there should only be at most one locatable neighbor per id
            queue.Clear();
            // Try next unlocated neighbors
            foreach (var neighbor in allConnections[id].Where(neighbor => !locations.ContainsKey(neighbor)))
                queue.Enqueue(neighbor);
        }
    }

    private static void FillMapEdges(Array2D<int> map, int topLeftCorner, Dictionary<int, HashSet<int>> allConnections, Dictionary<int, Position> locations)
    {
        var id = topLeftCorner;
        map[0, 0] = id;
        locations[id] = (0, 0);
        var location = new Position();
        var shift = Direction.East;
        do
        {
            var newLocation = location + shift;
            var connections = allConnections[id];
            var edge = connections.FirstOrDefault(otherId => !locations.ContainsKey(otherId) && allConnections[otherId].Count == 3);
            if (edge != 0)
            {
                if (!locations.TryAdd(edge, newLocation))
                    break;
                map[newLocation] = edge;
                location = newLocation;
                id = edge;
                continue;
            }
            var nextCorner = connections.FirstOrDefault(otherId => !locations.ContainsKey(otherId) && allConnections[otherId].Count == 2);
            if (nextCorner != 0)
            {
                if (!locations.TryAdd(nextCorner, newLocation))
                    break;
                map[newLocation] = nextCorner;
                shift = shift.RotateRight();
                location = newLocation;
                id = nextCorner;
                continue;
            }
            if (connections.Contains(topLeftCorner))
                break;
            throw new InvalidOperationException($"Couldn't find next light for {id}");
        } while (true);
    }

    private static int GetSquareSize(Dictionary<int, HashSet<int>> connections)
    {
        var size = (int)Math.Sqrt(connections.Count);
        if ((size * size) != connections.Count)
            throw new InvalidOperationException();
        return size;
    }

    private static int[] FindCorners(Dictionary<int, HashSet<int>> connections)
    {
        var corners = connections.Where(l => l.Value.Count == 2).ToList();
        if (corners.Count != 4)
            throw new InvalidOperationException($"Failed to determine corners");
        return [.. corners.Select(l => l.Key)];
    }

    private static Dictionary<int, HashSet<int>> GetAllConnections(Light[] data)
    {
        var dict = new Dictionary<int, HashSet<int>>();
        foreach (var light in data)
        {
            if (!dict.TryGetValue(light.ID, out var connections))
                dict[light.ID] = connections = [];
            foreach (var id in light.Connections)
            {
                connections.Add(id);
                if (!dict.TryGetValue(id, out var otherConnections))
                    dict[id] = otherConnections = [];
                otherConnections.Add(light.ID);
            }
        }
        return dict;
    }

    public struct Light(int id, int[] connections)
    {
        public int ID = id;
        public int[] Connections = connections;
    }

    private static readonly Position LIGHT1_POS = (47, 30);
    private static readonly Position LIGHT2_POS = (29, 59);
    private static readonly Position LIGHT3_POS = (56, 35);
}
