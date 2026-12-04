using AdventOfCode.Utils;

namespace AdventOfCode._2026;

internal class Day04 : DayRunner<string[]>
{
    public override string[] Parse(FileReference file)
    {
        return [.. file.GetLines()];
    }

    public override void Part1(string[] data, RunSettings settings)
    {
        var count = 0;
        foreach (var line in data)
        {
            var colors = GetColors(line);
            if (colors.Count == 0)
            {
                if (settings.Verbose)
                    Console.WriteLine($"{line} => ? (size 1)");
                ++count;
                continue;
            }
            var found = false;
            for (var i = colors.Count; i <= line.Length; ++i)
            {
                var pattern = TryGeneratePattern(line, i);
                if (pattern == null)
                    continue;
                if (PatternMatch(line, pattern))
                {
                    if (settings.Verbose)
                        Console.WriteLine($"{line} => {string.Join("", pattern)} (size {i})");
                    count += i;
                    found = true;
                    break;
                }
            }
            if (!found)
                throw new InvalidOperationException($"Couldn't find pattern for {line}");
        }
        Console.WriteLine($"Instructions count is {count}");
    }

    public override void Part2(string[] data, RunSettings settings)
    {
        var actualData = string.Join("", data);
        var colors = GetColors(actualData);
        var count = 0;
        for (var i = colors.Count; i <= actualData.Length; ++i)
        {
            var pattern = TryGeneratePattern(actualData, i);
            if (pattern == null)
                continue;
            if (PatternMatch(actualData, pattern))
            {
                if (settings.Verbose)
                    Console.WriteLine($"Found {string.Join("", pattern)} (size {i})");
                count = i;
                break;
            }
        }
        if (count == 0)
            throw new InvalidOperationException($"Couldn't find pattern");
        Console.WriteLine($"Instructions count is {count}");
    }

    private static HashSet<char> GetColors(string sequence) 
        => [.. sequence.Except("?")];

    private static char[]? TryGeneratePattern(string sequence, int length)
    {
        var pattern = new char[length];
        for (var i = 0; i < length; ++i)
        {
            var potentials = ColorsAtInterval(sequence.Skip(i), length).ToHashSet();
            if (potentials.Count == 0) // No specific color
                pattern[i] = '?';
            else if (potentials.Count == 1) // Found a color
                pattern[i] = potentials.First();
            else // Failed because two or more colors are at the same position
                return null;
        }
        return pattern;
    }

    private static IEnumerable<char> ColorsAtInterval(IEnumerable<char> sequence, int interval)
    {
        foreach (var (i, ch) in sequence.Index())
        {
            if ((i % interval) == 0 && ch != '?')
                yield return ch;
        }
    }

    private static bool PatternMatch(string sequence, IEnumerable<char> pattern)
                    => sequence.Zip(RepeatString(pattern))
                       .All(p => p.First == '?' || p.First == p.Second);

    private static IEnumerable<char> RepeatString(IEnumerable<char> source)
    {
        while (true)
        {
            foreach (var ch in source)
                yield return ch;
        }
    }
}
