namespace AdventOfCode;

/// <summary>
/// One Advent of Code day. Name the class <c>DayN</c> in namespace <c>AdventOfCode.YearNNNN</c>
/// and the runner in Program.cs picks it up automatically.
/// </summary>
/// <remarks>
/// For each input (example and real) the runner creates a fresh instance and calls
/// <see cref="SolvePart1"/> before <see cref="SolvePart2"/> on that same instance,
/// so part 2 can reuse state that part 1 stored in fields.
/// </remarks>
public interface IPuzzle
{
    string ExampleInput { get; }

    /// <summary>Example input for part 2, when the puzzle gives a different one.</summary>
    string ExampleInput2 => ExampleInput;

    /// <summary>Expected example answer for part 1; null means "not checked".</summary>
    object ExampleAnswer1 => null;

    /// <summary>Expected example answer for part 2; null means "not checked".</summary>
    object ExampleAnswer2 => null;

    object SolvePart1(string input);

    object SolvePart2(string input);
}
