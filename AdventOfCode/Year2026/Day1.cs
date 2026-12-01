using System;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day1 : IPuzzle
{
    public string ExampleInput => """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    public object ExampleAnswer1 => 186276;
    public object ExampleAnswer2 => 193050;

    private int[] _ids;

    public void Prepare(string input)
    {
        _ids = input.ReplaceLineEndings("\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToArray();
    }

    public object SolvePart1()
    {
        return _ids.GroupBy(x => x).OrderByDescending(x => x.Count()).Take(3).Select(x => x.Max()).Aggregate((a, b) => a * b);
    }

    public object SolvePart2()
    {
        return _ids.GroupBy(x => x).OrderBy(x => x.Count()).Take(3).Select(x => x.Max()).Aggregate((a, b) => a * b);
    }
}
