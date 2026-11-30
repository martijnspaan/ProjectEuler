namespace AdventOfCode;

/// <summary>
/// One Advent of Code day. Name the class <c>DayN</c> in namespace <c>AdventOfCode.YearNNNN</c>
/// and the runner in Program.cs picks it up automatically.
/// </summary>
/// <remarks>
/// For each input (example and real) the runner uses one instance and calls
/// <c>Prepare(input)</c>, <see cref="SolvePart1"/>, <c>Prepare(input)</c>, <see cref="SolvePart2"/>.
/// Prepare runs again before part 2 so part 2 starts from unmodified input even when part 1
/// changed it. So Prepare must (re)assign all input fields from scratch; anything part 1 stores
/// in other fields is kept, letting part 2 continue from part 1's results.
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

    /// <summary>Turns the raw puzzle input into the fields the Solve methods work on.</summary>
    void Prepare(string input);

    object SolvePart1();

    object SolvePart2();
}
