using System;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day99 : IPuzzle
{
    public string ExampleInput => """
        replace with example input
        """;

    public object ExampleAnswer1 => null;
    public object ExampleAnswer2 => null;

    private string[] _lines;

    public void Prepare(string input)
    {
        _lines = input.ReplaceLineEndings("\n").Split('\n');
    }

    public object SolvePart1()
    {
        return 0;
    }

    public object SolvePart2()
    {
        return 0;
    }
}
