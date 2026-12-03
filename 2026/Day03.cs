using AdventOfCode.Utils;

namespace AdventOfCode._2026;

internal class Day03 : DayRunner<Array2D<bool>>
{
    public override Array2D<bool> Parse(FileReference file)
    {
        var lines = file.GetRectangle();
        var rows = new List<bool[]>();
        foreach (var line in lines)
        {
            rows.Add([.. line.Select(ch =>
            {
                return ch switch
                {
                    '#' => true,
                    '.' => false,
                    _ => throw new InvalidOperationException("Invalid character found: " + ch)
                };
            })]);
        }
        return Array2D<bool>.From(rows);
    }

    public override void Part1(Array2D<bool> data, RunSettings settings)
    {
        var count = 0;
        foreach (var pos in data.EnumeratePositions())
        {
            if (!data[pos])
                continue;
            var maxSize = Math.Min(data.Width - pos.X - 1, data.Height - pos.Y - 1);
            for (var i = 1; i <= maxSize; ++i)
            {
                if (HasSquareAt(data, pos, i))
                {
                    if (settings.Verbose)
                        Console.WriteLine($"Square at {pos} of size {i}");
                    ++count;
                }
            }
        }
        Console.WriteLine($"There are {count} squares.");
    }

    public override void Part2(Array2D<bool> data, RunSettings settings)
    {
        var count = 0;
        foreach (var pos in data.EnumeratePositions())
        {
            if (!data[pos])
                continue;
            for (var y = pos.Y; y < data.Height; ++y)
            {
                for (var x = pos.X + 1; x < data.Width; ++x)
                {
                    if (!data[x, y])
                        continue;
                    Position topRight = (x, y);
                    if (HasRotatedSquareAt(data, pos, topRight))
                    {
                        if (settings.Verbose)
                            Console.WriteLine($"Square at {pos} of size {pos.Distance(topRight)}");
                        ++count;
                    }
                }
            }
        }
        Console.WriteLine($"There are {count} squares.");
    }

    public override void InitSettings(ref RunSettings settings)
    {
        settings.File1 ??= FileReference.Resource(typeof(Day02), settings.Example ? "day03-example1.txt" : "day03-input.txt");
        settings.File2 ??= (settings.Example ? FileReference.Resource(typeof(Day02), "day03-example2.txt") : null);
    }

    private static bool HasSquareAt(Array2D<bool> map, Position topLeft, int size)
    {
        if (!map[topLeft])
            return false;
        var topRight = topLeft + (size, 0);
        if (!topRight.IsInside(map) || !map[topRight])
            return false;
        var bottomLeft = topLeft + (0, size);
        if (!bottomLeft.IsInside(map) || !map[bottomLeft])
            return false;
        var bottomRight = topLeft + (size, size);
        return map[bottomRight];
    }

    private static bool HasRotatedSquareAt(Array2D<bool> map, Position topLeft, Position topRight)
    {
        if (!map[topLeft] || !map[topRight])
            return false;
        var delta = topRight - topLeft;
        if (!topRight.IsInside(map) || !map[topRight])
            return false;
        var bottomLeft = topRight + (-delta.Y, delta.X);
        if (!bottomLeft.IsInside(map) || !map[bottomLeft])
            return false;
        var bottomRight = bottomLeft + (-delta.X, -delta.Y);
        return bottomRight.IsInside(map) && map[bottomRight];
    }
}
