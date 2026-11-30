using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace AdventOfCode;

/// <summary>
/// Fetches puzzle inputs once and caches them in %LOCALAPPDATA%\AdventOfCode\{year}\dayNN.txt,
/// outside the repository (Advent of Code asks not to publish inputs or re-download them).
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
        var file = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AdventOfCode", year.ToString(), $"day{day:00}.txt");

        if (!File.Exists(file))
        {
            var session = Environment.GetEnvironmentVariable("AoC-Session");
            if (string.IsNullOrWhiteSpace(session))
                throw new InvalidOperationException(
                    $"No cached input at {file} and the AoC-Session environment variable is not set.");

            using var http = new HttpClient();
            http.DefaultRequestHeaders.Add("Cookie", $"session={session}");
            http.DefaultRequestHeaders.UserAgent.ParseAdd(
                Environment.GetEnvironmentVariable("AoC-UserAgent") ?? "AdventOfCode-dotnet-runner");

            // Throws (and caches nothing) if the puzzle isn't unlocked yet or the session expired.
            var text = await http.GetStringAsync($"https://adventofcode.com/{year}/day/{day}/input");

            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            await File.WriteAllTextAsync(file, text);
        }

        // Only trim trailing newlines: leading whitespace can be significant.
        return (await File.ReadAllTextAsync(file)).TrimEnd('\r', '\n');
    }
}
