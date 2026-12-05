using AdventOfCode.Utils;
using System.Text.RegularExpressions;

namespace AdventOfCode._2026;

internal partial class Day05 : DayRunner<Day05.Button[]>
{
    public override Button[] Parse(FileReference file)
    {
        var buttons = new List<Button>();
        foreach (var token in file.GetText().SplitAsStrings())
        {
            var match = ButtonPattern().Match(token);
            if (!match.Success)
                throw new InvalidOperationException($"Failed to parse button: {token}");
            var value = match.Groups["value"];
            if (value.Success)
            {
                var symbol = match.Groups["symbol"];
                if (symbol.Success)
                {
                    if (symbol.Value == "*")
                        buttons.Add(new(Action.Multiply, value.ValueSpan.ToInt()));
                    else if (symbol.Value == "/")
                        buttons.Add(new(Action.Divide, value.ValueSpan.ToInt()));
                }
                else
                {
                    var replacement = match.Groups["replacement"];
                    if (replacement.Success)
                        buttons.Add(new(Action.Replace, value.ValueSpan.ToInt(), replacement.ValueSpan.ToInt()));
                    else
                        buttons.Add(new(Action.Append, value.ValueSpan.ToInt()));
                }
            }
            else if (match.Groups["octal"].Success)
                buttons.Add(new(Action.Octal));
            else if (match.Groups["backspace"].Success)
                buttons.Add(new(Action.Backspace));
            else
                throw new InvalidOperationException();
        }
        return [.. buttons];
    }

    public override void Part1(Button[] data, RunSettings settings)
    {
        var sum = 0;
        var visited = new HashSet<int>();
        var queue = new Queue<(int value, int steps)>();
        queue.Enqueue((0, 3));
        while (queue.Count > 0)
        {
            var (value, steps) = queue.Dequeue();
            var newSteps = steps - 1;
            foreach (var button in data)
            {
                var newValue = ApplyButton(value, button);
                if (visited.Add(newValue))
                {
                    if (settings.Verbose)
                        Console.WriteLine($"Found {newValue}");
                    sum += value;
                }
                if (newSteps <= 0)
                    continue;
                queue.Enqueue((newValue, newSteps));
            }
        }
        Console.WriteLine($"The sum of numbers is {sum}");
    }

    public override void Part2(Button[] data, RunSettings settings)
    {
        var sum = 0;
        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(0);
        while (queue.Count > 0)
        {
            var value = queue.Dequeue();
            foreach (var button in data)
            {
                var newValue = ApplyButton(value, button);
                if (newValue >= 10000) // Too many digits
                    continue;
                if (!visited.Add(newValue))
                    continue;
                sum += newValue;
                queue.Enqueue(newValue);
            }
        }
        Console.WriteLine($"The sum of numbers is {sum}");
    }

    private static int ApplyButton(int value, Button button)
    {
        return button.Action switch
        {
            Action.Append => value * 10 + button.Value,
            Action.Multiply => value * button.Value,
            Action.Divide => value / button.Value,
            Action.Replace => value.ToString().Replace((char)('0' + button.Value), (char)('0' + button.Replacement)).ToInt(),
            Action.Octal => Convert.ToString(value, 8).ToInt(),
            Action.Backspace => value / 10,
            _ => throw new InvalidOperationException(),
        };
    }

    public enum Action
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }
    public readonly struct Button(Action action, int value = -1, int replacement = -1)
    {
        public readonly Action Action = action;
        public readonly int Value = value;
        public readonly int Replacement = replacement;
    }

    [GeneratedRegex(@"\s*\[(?:(?<symbol>[\*/])?(?<value>\d)|(?<value>\d)->(?<replacement>\d)|(?<octal>oct)|(?<backspace>bksp))\]\s*", RegexOptions.CultureInvariant)]
    private static partial Regex ButtonPattern();
}
