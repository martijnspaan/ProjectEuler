using System;
using System.IO;
using System.Linq;
using AdventOfCode.Extensions;

namespace AdventOfCode.Year2021
{
    class Day1 : IPuzzle
    {
        public string ExampleInput => "";

        public object SolvePart1(string puzzleInput)
        {
            int largerMeasurements = 0;

            int[] input = puzzleInput.ReplaceLineEndings("\n").Split('\n').ToIntArray();

            for (int i = 0; i < input.Length - 1; i++)
            {
                if (input[i + 1] > input[i])
                    largerMeasurements++;
            }

            return largerMeasurements;
        }

        public object SolvePart2(string puzzleInput)
        {
            int largerMeasurements = 0;

            int[] input = puzzleInput.ReplaceLineEndings("\n").Split('\n').ToIntArray();

            for (int i = 2; i < input.Length - 1; i++)
            {
                if (input[i - 1] + input[i] + input[i + 1] > input[i - 2] + input[i - 1] + input[i])
                    largerMeasurements++;
            }

            return largerMeasurements;
        }
    }
}

namespace AdventOfCode.Extensions
{
    public static partial class StringExtensions
    {
        public static int[] ToIntArray(this string[] lines)
        {
            return [.. lines.Select(int.Parse)];
        }
        public static int[] ToIntArray(this string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return [];

            return [.. line.Split(",").Select(value => int.Parse(value.Trim()))];
        }
    }
}