using AdventOfCode.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventOfCode._2026;

internal class Day01 : DayRunner<int[]>
{
    public override int[] Parse(FileReference file)
    {
        return [.. file.GetLines().Select(s => s.AsSpan().ToInt())];
    }

    public override void Part1(int[] data, RunSettings settings)
    {
        var occurences = new Dictionary<int, int>();
        foreach (var id in data)
        {
            occurences[id] = occurences.GetValueOrDefault(id, 0) + 1;
        }
        var mostCommons = occurences.OrderByDescending(t => t.Value).Take(3).Select(t => t.Key).ToArray();
        if (settings.Verbose)
        {
            Console.WriteLine("Most commons are: " + string.Join(", ", mostCommons));
        }
        Console.WriteLine("The multiplication result is " + mostCommons.Aggregate((a, b) => a * b));
    }

    public override void Part2(int[] data, RunSettings settings)
    {
        var occurences = new Dictionary<int, int>();
        foreach (var id in data)
        {
            occurences[id] = occurences.GetValueOrDefault(id, 0) + 1;
        }
        var leastCommons = occurences.OrderBy(t => t.Value).Take(3).Select(t => t.Key).ToArray();
        if (settings.Verbose)
        {
            Console.WriteLine("Least commons are: " + string.Join(", ", leastCommons));
        }
        Console.WriteLine("The multiplication result is " + leastCommons.Aggregate((a, b) => a * b));
    }
}
