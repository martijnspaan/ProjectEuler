using System;
using System.Linq;

namespace AdventOfCode.Year2026;

// Template: copy to DayN.cs and rename the class to DayN (Day99 is ignored by the runner).
class Day99 : IPuzzle
{
    // Paste the example between the quotes (raw string: no escaping needed).
    public string ExampleInput => """
        replace with example input
        """;

    public object ExampleAnswer1 => null;
    public object ExampleAnswer2 => null;

    // State shared between part 1 and part 2 (same instance, part 1 always runs first).
    private string[] _lines;

    public object SolvePart1(string input)
    {
        _lines = input.Split('\n', StringSplitOptions.TrimEntries);

        return 0;
    }

    public object SolvePart2(string input)
    {
        return 0;
    }
}
