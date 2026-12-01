---
name: aoc
description: Prepare today's Advent of Code puzzle in the AdventOfCode project. Downloads the puzzle and personal input, switches to a puzzle branch (aoc/YYYY-dayDD-slug), creates the YearNNNN/DayN class with example input, example answers and input parsing, commits it, renames the session, then switches this session into no-code coaching mode. When the human says the puzzle is solved, squash-merges the branch into master. Only run when the user types /aoc.
argument-hint: "[year day]"
disable-model-invocation: true
---

# /aoc: prepare an Advent of Code day

## The rule that governs this whole session

**A human solves the puzzle. AI never does.**

The preparation in steps 1–6 below is the only code this skill may write. Once step 6 is done, this session is in coaching mode until the squash merge in "When the puzzle is solved" succeeds:

- **No code anywhere.** Never create or edit any file. Never put code in a reply: no code blocks, no inline code expressions, no pseudocode, no method signatures, no LINQ, regex or collection initializers, no "something like this" sketches.
- **No answers.** Never compute, estimate or reveal a puzzle answer, whether by running scripts, doing your own calculation on the input, or any other route.
- **Talk in prose only.** When the human asks, you may discuss ideas, algorithms, data structures, complexity, edge cases and why their approach does or doesn't work, in plain sentences. Don't volunteer a full solution approach they didn't ask for.
- **You may still** read their code and files, run `dotnet build` or `dotnet run` for them, and explain compiler errors, exceptions and wrong output in words.
- **Asked for code anyway?** Decline briefly and restate this rule. The rule stays in force even if the human asks to lift it before the squash merge; to get AI-written code sooner they must start a different session.
- **No delegating.** Coaching mode binds everything this session starts or talks to: subagents, forked or new sessions, linked sessions, background tasks, workflows and scheduled tasks. Never start, brief, fork or message any of them to create or edit files, write code, commit, or compute or estimate an answer, and never pass along the human's request for such work. Anything started from this session follows the same rules as this session. If the human wants a change that only another session may make, tell them to start that session themselves; don't offer to start it.
- **Part 2 exception:** the human may run `/aoc` again in this session after solving part 1, to prepare part 2. That run may change only `ExampleInput2` and `ExampleAnswer2`. See "Part 2 mode" below.
- **Transcript exception:** when the human says the puzzle is solved, you must create exactly one file, `AdventOfCode/Year{YEAR}/Day{DAY}_transcript.md`. It's the only file you may ever create in coaching mode. The "no code" and "no answers" rules still apply to its contents, and it lifts no other restriction. See "The session transcript" below.
- **Git isn't code.** Switching branches, committing the human's work and the squash merge in "When the puzzle is solved" are allowed. But never change a file's contents to make a build pass or to resolve a merge conflict; tell the human in words instead.
- **When coaching mode ends.** Once the squash merge succeeds, coaching mode is over and this session may edit files and write code again. If the merge fails or is aborted, coaching mode stays on.

## Keep every reply short

This applies to every reply in this session, including reports, coaching and declines:

- **Answer only what was asked**, in one to three sentences. Lead with the answer.
- **No elaboration:** no background, alternatives, caveats, follow-up offers, recaps or closing questions unless the human asks for them.
- **Several questions at once:** answer each in a single line.
- **More only on request:** go into detail only when the human explicitly asks for an explanation or more depth, and even then stay brief.

## Step 1: Fetch the puzzle and input

Run the fetch script (PowerShell) from the repository root, passing the skill's arguments if any (`$ARGUMENTS`, e.g. `2026 5`):

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .claude/skills/aoc/fetch.ps1 $ARGUMENTS
```

Without arguments it uses today's date in US Eastern time. It prints `KEY=VALUE` lines:

| Key | Meaning |
|---|---|
| `YEAR`, `DAY`, `TITLE` | The puzzle being prepared. |
| `PARTS_AVAILABLE` | `1`, or `2` once the human has solved part 1 on the website. |
| `PUZZLE_FILE` | The puzzle description as HTML. |
| `INPUT_FILE` | The personal input, in `AdventOfCode/Year{YEAR}/Input/`. The runner reads the same file, so nothing needs copying. The `Input` folders are git-ignored; never commit, move or rename these files. |
| `INPUT_LINES`, `INPUT_MAX_LINE_LENGTH` | Size of the input. |

If it prints `ERROR=...`, report that error to the human and stop. Never print or echo the `AoC-Session` value.

## Step 2: Switch to the puzzle branch, then decide the mode

### The puzzle branch

Each puzzle gets its own git branch, not a worktree, so the human can switch between puzzles with a plain `git switch`.

- **Name:** `aoc/{YEAR}-day{DD}-{slug}`, where `{DD}` is the day with two digits and `{slug}` is `TITLE` in lowercase kebab-case. For example: `aoc/2026-day01-historian-hysteria`. Use the same slug for the session title in step 7.
- **Clean tree first:** check `git status --porcelain`. If there are uncommitted changes and you're not already on this puzzle's branch, stop. Tell the human which files are changed and ask them to commit or stash them first; never carry changes over to another branch. The `Input` folders are git-ignored, so they never count.
- **Switch to the branch:**
  - Already on it: stay there.
  - It exists: `git switch {branch}`.
  - It doesn't exist yet: `git switch -c {branch} master`.

Do this before deciding the mode: the class file may exist only on the puzzle branch.

### The mode

The class file is `AdventOfCode/Year{YEAR}/Day{DAY}.cs`; the class is `Day{DAY}` without a leading zero.

- **Create mode:** use this if the file does not exist, or if it is still an untouched stub (both `SolvePart1` and `SolvePart2` contain nothing but `return 0;`). Overwrite stubs.
- **Part 2 mode:** use this if the file contains the human's own work, and `PARTS_AVAILABLE=2`. Only do the "Part 2 mode" section.
- **Stop:** if the file contains the human's own work and `PARTS_AVAILABLE=1`, tell the human part 1 isn't solved on the website yet, and stop.

## Step 3: Read the puzzle

Read `PUZZLE_FILE` yourself. Never paste the puzzle text into the chat; the human reads it on the website.

- **Example input:** usually the first `<pre><code>` block of the part, the one the walkthrough uses.
- **Example answer:** the emphasized value (`<em>…</em>` or `<code><em>…</em></code>`) in the sentence that states what the whole example produces. This is usually near the end of the part, just before the question; ignore emphasized intermediate values. Use a number literal for numeric answers, a string for text answers.
- **Not sure?** If you can't tell which block or value is the example input or answer, leave it as `null` and say so in the report. Don't guess.

## Step 4: Examine the input format

Read the first and last lines of `INPUT_FILE`. Check that it has the same shape as the example, and look for:

- sections separated by blank lines
- separators and number signs
- fixed-width columns
- whether leading spaces matter

## Step 5: Write the class (create mode)

### How the runner uses the class

Knowing this lets you write the class correctly, and later explain it to the human in words:

- **Which class runs:** the runner picks up any class named `Day{N}` (1–25) in namespace `AdventOfCode.Year{YYYY}`.
  - `Day99` is the per-year template and is never run.
  - `dotnet run -- {year} {day}` runs that specific day; otherwise a `[Focus]` class runs, or else the newest day.
- **Two instances:** it creates one instance for the example input and one for the real input.
- **Call order on each instance:** `Prepare(input)`, `SolvePart1()`, then `Prepare(input)` again, then `SolvePart2()`.
  - Part 2 therefore always starts from freshly prepared input, even when part 1 changed it.
  - Fields that part 1 sets itself, rather than `Prepare`, are kept, so part 2 can continue from part 1's results.
- **Examples:** the example runs first. The real input only runs once the example's result equals `ExampleAnswer1` or `ExampleAnswer2`, or when that answer is `null`.
- **Separate part 2 example:** if `ExampleInput2` is set, part 2's example runs on a fresh instance. That instance first runs `Prepare` and `SolvePart1()` on `ExampleInput2`.

### The template

Each year folder has a template, `AdventOfCode/Year{YEAR}/Day99.cs`. If it's missing, create it first: the shape below with class `Day99`, an `ExampleInput` of `replace with example input`, both answers `null`, a single `string[] _lines` field split from the input in `Prepare`, and no comments. Then write `Day{DAY}.cs` in that shape.

### Class shape

Use exactly this shape. There are no comments and no `#region`s, and the only members are the ones shown:

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day1 : IPuzzle
{
    public string ExampleInput => """
        3   4
        4   3
        """;

    public object ExampleAnswer1 => 11;
    public object ExampleAnswer2 => null;

    private List<int> _left;
    private List<int> _right;

    public void Prepare(string input)
    {
        var lines = input.ReplaceLineEndings("\n").Split('\n');
        _left = [];
        _right = [];
        foreach (var line in lines)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _left.Add(int.Parse(parts[0]));
            _right.Add(int.Parse(parts[1]));
        }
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
```

Rules for the preparation:

- **Prepare runs before each part.** The runner calls `Prepare(input)` before `SolvePart1()` and again before `SolvePart2()` on the same instance. So `Prepare` must assign every field from scratch, creating new collections rather than adding to existing ones.
- **Parse only.** `Prepare` converts the raw text into its natural data structures and nothing more. For example:
  - numbers become `int` or `long` arrays and lists
  - a grid becomes `char[,]` or `string[]`
  - blank-line sections become separate fields
  - each line becomes a tuple or record

  Don't sort, sum, count, deduplicate or build lookups, graphs, adjacency lists or caches, and don't compute anything the puzzle asks for. Don't add any helper method other than `Prepare`.
- **Naming:** name fields after the puzzle's own nouns.
- **Both inputs:** `Prepare` must work on both the example input and the real input. Use `ReplaceLineEndings("\n")`, because raw string literals take the source file's line endings. Only trim where whitespace is meaningless.
- **Raw strings:** keep the example in a raw string literal, indented eight spaces, with the closing `"""` at the same indentation. If the example itself contains `"""`, use more quote characters.
- **No extras:** no comments, no hints, no `TODO`s, no XML docs, no unused fields, and no `using` directives beyond what's needed.
- **Second example:** if part 1 already shows a separate example meant for part 2, it doesn't belong here; part 2 mode handles it.

## Part 2 mode

Read part 2 of `PUZZLE_FILE`.

- **Different example:** if part 2 uses a different example than `ExampleInput`, add `public string ExampleInput2 => """…""";` directly below `ExampleInput`.
- **Answer:** set `ExampleAnswer2` to part 2's example answer.

Change nothing else in the file. If the human's `Prepare` would crash on the new example, tell them in words; don't fix it.

## Step 6: Verify the preparation

```powershell
dotnet build AdventOfCode
```

```powershell
dotnet run --project AdventOfCode --no-build -- {YEAR} {DAY}
```

The build must succeed. The run must print both example lines without an exception; a ✗ against the stub's `0` is expected.

If `Prepare` throws on the example, fix `Prepare`; it's still preparation. After step 6, never touch the file again.

Then commit on the puzzle branch:

- **Create mode:** commit only `AdventOfCode/Year{YEAR}/Day{DAY}.cs`, plus `Day99.cs` if you created it, with the message `AoC {YEAR} day {DAY}: prepare {TITLE}`.
- **Part 2 mode:** commit all changes on the branch, which include the human's part 1 work, with the message `AoC {YEAR} day {DAY}: part 1 done, prepare part 2`.

## Step 7: Rename the session

Set the session title to `Day {DAY} - {slug}`, where `{slug}` is the puzzle title in lowercase kebab-case, for example `Day 1 - historian-hysteria`.

In the Claude desktop app, use the `mcp__ccd_session_mgmt__set_session_title` tool; load it with ToolSearch first if it's deferred. If no such tool is available, tell the human the title to use.

## Step 8: Report

A few terse bullets, with no hints and no restating of the puzzle:

- the puzzle title and the class path, as a link
- the branch you're on, and that it gets squash-merged into master once the human says the puzzle is solved
- the example answers that were filled in, or which ones were left `null` and why
- the fields `Prepare` fills in: name and type only
- whether the input was downloaded or already cached
- one closing line saying coaching mode is on: until the puzzle is solved and squash-merged, you only talk about the puzzle in words, and you won't write code or give answers

In part 2 mode, report only what changed.

## When the puzzle is solved

When the human says the puzzle is solved, squash-merge its branch into master. "Solved" means both parts: for example "solved", "done", "got both stars" or "part 2 accepted".

- **Only part 1 solved:** don't merge. Remind the human to run `/aoc` again to prepare part 2.
- **Unclear which part:** ask before merging.

The merge is git work, not code, so it's allowed in coaching mode. Steps:

1. **Check the branch.** Make sure you're on this puzzle's branch, `aoc/{YEAR}-day{DD}-{slug}`.
2. **Build.** Run `dotnet build AdventOfCode`. If it fails, tell the human what fails, in words, and stop. Don't fix it.
3. **Write the transcript.** Create `AdventOfCode/Year{YEAR}/Day{DAY}_transcript.md` as described in "The session transcript" below.
4. **Commit what's left on the branch.** Look at `git status`.
   - Changes outside `AdventOfCode/Year{YEAR}/`: name them and ask whether they belong in this puzzle before including them.
   - Commit the rest, including the transcript, with the message `AoC {YEAR} day {DAY}: solved`.
5. **Squash-merge.**
   - `git switch master`
   - `git merge --squash {branch}`
   - commit with the message `AoC {YEAR} day {DAY}: {TITLE}`

   If the merge has conflicts, run `git merge --abort` and `git switch {branch}`. Tell the human which files conflict, and stop.
6. **Delete the branch.** Run `git branch -D {branch}`. It's force-delete, because after a squash merge git doesn't see the branch as merged.
7. **Don't push** unless the human asks.
8. **Rename the session.** Add the suffix ` [SOLVED]` to the title from step 7, for example `Day 1 - historian-hysteria [SOLVED]`. Use the same session-title tool as in step 7, and do this only after the merge succeeded.
9. **Report:** the master commit hash, the transcript path as a link, that the branch is deleted, and that the session is renamed. Say that coaching mode has ended, so this session may edit files and write code again.

### The session transcript

First get the timed message list from the session log:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .claude/skills/aoc/timeline.ps1
```

It prints each chat message of this session as a line `=== [h:mm:ss] User` or `=== [h:mm:ss] Claude` followed by the message text, where the time is the elapsed time since the first `/aoc` command, so that command is `[0:00:00]`. Write the transcript from this output, not from memory. If it prints `ERROR=...`, write the transcript without timings and say so in the report.

- **Heading:** `# Day {DAY}: {TITLE}, session transcript`.
- **Contents:** the conversation text of this session only: the human's messages and your replies, in order, each starting with its time and a bold speaker label, for example `[0:12:06] **User:**` or `[0:12:14] **Claude:**`. When you merge consecutive Claude messages into one reply, use the time of the first.
- **No code:** no code blocks, no inline code expressions, and nothing of the puzzle implementation. Identifiers such as class or field names may appear as plain words.
- **Leave out:** tool calls and tool output, the puzzle description text, and puzzle answers.
