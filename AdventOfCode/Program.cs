using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using AdventOfCode;

Console.OutputEncoding = System.Text.Encoding.UTF8; // so ✓/✗ render in the Windows console

// Which puzzle runs, in order of precedence:
//   dotnet run -- 2026 5   -> that specific day
//   [Focus] on a class     -> that puzzle (only one class may have it)
//   dotnet run             -> the newest DayN in the newest YearNNNN (the day you're working on)
var puzzles = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IPuzzle).IsAssignableFrom(t))
    .Select(t => (Type: t, Match: Regex.Match(t.FullName!, @"\.Year(\d{4})\.Day0?([1-9]|1\d|2[0-5])$")))
    .Where(x => x.Match.Success) // also skips the Day99 template
    .Select(x => (x.Type, Year: int.Parse(x.Match.Groups[1].Value), Day: int.Parse(x.Match.Groups[2].Value)))
    .ToList();

var focused = puzzles.Where(p => p.Type.IsDefined(typeof(FocusAttribute), inherit: false)).ToList();
if (args.Length < 2 && focused.Count > 1)
{
    Console.WriteLine("[Focus] is on more than one puzzle; keep it on one:");
    focused.ForEach(p => Console.WriteLine($"  {p.Type.FullName}"));
    return;
}

var target = args.Length >= 2
    ? puzzles.FirstOrDefault(p => p.Year == int.Parse(args[0]) && p.Day == int.Parse(args[1]))
    : focused.Count == 1
        ? focused[0]
        : puzzles.OrderBy(p => p.Year).ThenBy(p => p.Day).LastOrDefault();

if (target.Type is null)
{
    Console.WriteLine(args.Length >= 2
        ? $"No IPuzzle class found for {args[0]} day {args[1]}."
        : "No IPuzzle classes found. Copy Year2026/Day99.cs to DayN.cs to get started.");
    return;
}

if (args.Length < 2 && focused.Count == 1)
    Console.WriteLine($">>> FOCUS: {target.Year} day {target.Day} (remove [Focus] from {target.Type.Name} to return to the newest day) <<<");
Console.WriteLine($"=== Advent of Code {target.Year} - Day {target.Day} ({target.Type.FullName}) ===");

string input = null;
try
{
    input = await PuzzleInput.GetAsync(target.Year, target.Day);
}
catch (Exception ex)
{
    Console.WriteLine($"Puzzle input unavailable: {ex.Message}");
}

// Separate instances for the example and the real input, so part 2 can continue on part 1's state.
// Before each part the runner calls Prepare(input), so part 2 starts from freshly prepared input.
var example = (IPuzzle)Activator.CreateInstance(target.Type)!;
var real = (IPuzzle)Activator.CreateInstance(target.Type)!;
var realPart1Ran = false;

// When part 2 has its own example, give it a fresh instance that first runs part 1 on that example.
var example2 = example;
if (!string.IsNullOrEmpty(example.ExampleInput2) && example.ExampleInput2 != example.ExampleInput)
{
    example2 = (IPuzzle)Activator.CreateInstance(target.Type)!;
    try { example2.Prepare(example.ExampleInput2); example2.SolvePart1(); }
    catch { /* part 1 may not apply to the part 2 example */ }
}

Console.WriteLine();
Run("Part 1", p => p.SolvePart1(), example.ExampleAnswer1, example, example.ExampleInput);
Console.WriteLine();
Run("Part 2", p => p.SolvePart2(), example.ExampleAnswer2, example2, example.ExampleInput2);

void Run(string label, Func<IPuzzle, object> solve, object expected, IPuzzle exampleInstance, string exampleInput)
{
    var passed = true;
    if (string.IsNullOrEmpty(exampleInput))
    {
        Console.WriteLine($"{label} example: (none)");
    }
    else
    {
        var exampleResult = Time(() => { exampleInstance.Prepare(exampleInput); return solve(exampleInstance); }, out var exampleMs);
        passed = expected is null || exampleResult?.ToString() == expected.ToString();
        var verdict = expected is null ? "(not checked)" : passed ? "✓" : $"✗ expected {expected}";
        Console.WriteLine($"{label} example: {exampleResult} {verdict}   [{exampleMs:0.###} ms]");
    }

    if (!passed || input is null)
        return; // don't run the real input until the example passes

    // Part 2 relies on part 1 having run on the same instance.
    if (label == "Part 2" && !realPart1Ran)
    {
        real.Prepare(input);
        real.SolvePart1();
    }

    var answer = Time(() => { real.Prepare(input); return solve(real); }, out var answerMs);
    if (label == "Part 1")
        realPart1Ran = true;

    Console.WriteLine($"{label} answer:  {answer}   [{answerMs:0.###} ms]");

    if (answer is not null && answer.ToString() != "0")
        TextCopy.ClipboardService.SetText(answer.ToString()!);
}

static object Time(Func<object> action, out double milliseconds)
{
    var start = Stopwatch.GetTimestamp();
    var result = action();
    milliseconds = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    return result;
}
