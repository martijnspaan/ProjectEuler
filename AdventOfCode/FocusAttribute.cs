using System;

namespace AdventOfCode;

/// <summary>
/// Makes the runner run this puzzle instead of the newest day.
/// Command-line arguments (year day) still take precedence. Only one class may have it.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class FocusAttribute : Attribute;
