using AdventOfCode.Utils;

namespace AdventOfCode._2026;

internal class Day02 : DayRunner<Day02.Colors[]>
{
    public override Colors[] Parse(FileReference file)
    {
        return [.. file.GetText().TrimEnd().Select(ch => ch switch
        {
            'r' => Colors.Red,
            'o' => Colors.Orange,
            'y' => Colors.Yellow,
            'g' => Colors.Green,
            'b' => Colors.Blue,
            'v' => Colors.Violet,
            _ => throw new InvalidDataException($"Invalid color: {ch}")
        })];
    }

    public override void Part1(Colors[] data, RunSettings settings)
    {
        var pos = Colors.Red;
        var totalDistance = 0;
        foreach (var instruction in data)
        {
            var distance = CalculateDistance(pos, instruction);
            if (settings.Verbose)
                Console.WriteLine($"From {Enum.GetName(pos)} to {Enum.GetName(instruction)} => {distance}");
            pos = instruction;
            totalDistance += distance;
        }
        Console.WriteLine("Total distance is " + totalDistance);
    }

    public override void Part2(Colors[] data, RunSettings settings)
    {
        var freq = data.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        var pos = Colors.Red;
        var totalDistance = 0;
        while (freq.Count > 0)
        {
            var bestColor = freq.MaxBy(c => CalculateDistance(pos, c.Key));
            var distance = CalculateDistance(pos, bestColor.Key) + (bestColor.Value - 1) * MAX_DISTANCE;
            if (settings.Verbose)
                Console.WriteLine($"From {Enum.GetName(pos)} to {Enum.GetName(bestColor.Key)} * {bestColor.Value} => {distance}");
            freq.Remove(bestColor.Key);
            pos = bestColor.Key;
            totalDistance += distance;
        }
        Console.WriteLine("Total distance is " + totalDistance);
    }

    public override void InitSettings(ref RunSettings settings)
    {
        settings.File1 ??= FileReference.Resource(typeof(Day02), settings.Example ? "day02-example1.txt" : "day02-input.txt");
        settings.File2 ??= (settings.Example ? FileReference.Resource(typeof(Day02), "day02-example2.txt") : null);
    }

    private static int CalculateDistance(Colors from, Colors to)
    {
        var distance = (int)to - (int)from;
        if (distance <= 0)
            distance += MAX_DISTANCE;
        return distance;
    }

    private const int MAX_DISTANCE = 6;

    internal enum Colors
    {
        Red,
        Orange,
        Yellow,
        Green,
        Blue,
        Violet
    }
}
