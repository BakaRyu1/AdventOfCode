using AdventOfCode.Utils;

namespace AdventOfCode._2026;

internal class Day08 : DayRunner<Day08.Data>
{
    public override Data Parse(FileReference file)
    {
        string? seed = null;
        int start = -1;
        int length = -1;
        foreach (var line in file.GetLines())
        {
            var parts = line.Split(':', 2);
            var field  = parts[0].Trim();
            var value = parts[1].Trim();
            switch (field)
            {
                case "Seed":
                    seed = value;
                    break;
                case "Password start":
                    start = value.ToInt();
                    break;
                case "Password length":
                    length = value.ToInt();
                    break;
                default:
                    throw new InvalidOperationException($"Unknown field: {field}");
            }
        }
        if (seed == null || start < 0 || length < 0)
            throw new InvalidOperationException("Missing some fields in the input");
        return new()
        {
            Seed = seed,
            Start = start,
            Length = length
        };
    }

    public override void Part1(Data data, RunSettings settings)
    {
        var password = GetPassword(data.Seed, data.Start, data.Length, settings.Verbose);
        Console.WriteLine($"Password is {password}");

    }

    public override void Part2(Data data, RunSettings settings)
    {
        var password = GetPassword(data.Seed, 100000000000000L + data.Start, data.Length, settings.Verbose);
        Console.WriteLine($"Password is {password}");
    }

    private static (long length, int steps) GetStringExtensionInfo(long seedLength, long minLength)
    {
        var stringLength = seedLength;
        var step = 0;
        while (stringLength < minLength)
            stringLength += ++step;
        return (stringLength, step);
    }

    private static char GetCharacterAt(string seed, long pos, long totalLength, int steps)
    {
        var curLength = totalLength;
        var curPos = pos;
        for (var curStep = steps; curStep >= 1; --curStep)
        {
            var stepStart = curLength - curStep;
            if (curPos >= stepStart && curPos < curLength)
            {
                var stepIndex = curPos - stepStart;
                var reversedIndex = (curStep - 1) - stepIndex;
                curPos = (curStep - 1) + reversedIndex;
                if (curPos < seed.Length)
                    break;
            }
            curLength = stepStart;
        }
        if (curPos < 0 || curPos >= seed.Length)
            throw new InvalidOperationException($"Failed to deduce character for {pos}");
        return seed[(int)curPos];
    }

    private static string GetPassword(string seed, long start, int length, bool verbose)
    {
        var (stringLength, steps) = GetStringExtensionInfo(seed.Length, (start - 1) + length);
        if (verbose)
            Console.WriteLine($"String extension length is {stringLength}, with {steps} steps");
        var password = new char[length];
        for (var i = 0; i < length; ++i)
            password[i] = GetCharacterAt(seed, (start - 1) + i, stringLength, steps);
        return new string(password);
    }

    public struct Data
    {
        public string Seed;
        public int Start;
        public int Length;
    }
}
