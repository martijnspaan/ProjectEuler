using System;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AdventOfCode;

/// <summary>
/// Fetches puzzle inputs once and caches them in the project's source folder as
/// Year{year}\Input\Day{day}.txt. These folders are git-ignored: Advent of Code asks
/// not to publish inputs, and not to download them repeatedly.
/// </summary>
/// <remarks>
/// Environment variables:
///   AoC-Session    your adventofcode.com session cookie value (required for downloading)
///   AoC-UserAgent  contact info sent as User-Agent, e.g. "github.com/you/repo by you@example.com"
/// </remarks>
internal static class PuzzleInput
{
    public static async Task<string> GetAsync(int year, int day)
    {
        var file = Path.Combine(ProjectDirectory(), $"Year{year}", "Input", $"Day{day}.txt");

        if (!File.Exists(file))
        {
            var session = Setting("AoC-Session");
            if (string.IsNullOrWhiteSpace(session))
                throw new InvalidOperationException(
                    $"No cached input at {file} and the AoC-Session environment variable is not set.");

            using var http = new HttpClient();
            http.DefaultRequestHeaders.Add("Cookie", $"session={session}");
            // Added without validation: free-form contact text isn't a valid "product/version" token.
            http.DefaultRequestHeaders.TryAddWithoutValidation(
                "User-Agent", Setting("AoC-UserAgent") ?? "AdventOfCode-dotnet-runner");

            // Throws (and caches nothing) if the puzzle isn't unlocked yet or the session expired.
            var text = await http.GetStringAsync($"https://adventofcode.com/{year}/day/{day}/input");

            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllTextAsync(file, text);
        }

        // Only trim trailing newlines: leading whitespace can be significant.
        return (await File.ReadAllTextAsync(file)).TrimEnd('\r', '\n');
    }

    // The folder containing this source file, i.e. the AdventOfCode project folder (resolved at compile time).
    private static string ProjectDirectory([CallerFilePath] string sourceFile = "") =>
        Path.GetDirectoryName(sourceFile)!;

    // Falls back to the user-level value so a freshly set variable works without restarting the IDE.
    private static string Setting(string name)
    {
        var value = Environment.GetEnvironmentVariable(name);
        return string.IsNullOrWhiteSpace(value)
            ? Environment.GetEnvironmentVariable(name, EnvironmentVariableTarget.User)
            : value;
    }
}
