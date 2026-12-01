<#
  Prints the chat messages of a Claude Code session with the time elapsed since the first /aoc command,
  read from the session log (~/.claude/projects/*/{session id}.jsonl). Used for the /aoc session transcript.
  Without arguments it reads the current session, from the CLAUDE_CODE_SESSION_ID environment variable.
  Output: one block per message, starting with a line "=== [h:mm:ss] User" or "=== [h:mm:ss] Claude",
  followed by the message text. Tool calls, tool output and system messages are left out.
#>
param([string]$SessionId = $env:CLAUDE_CODE_SESSION_ID)

$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false)

if ([string]::IsNullOrWhiteSpace($SessionId)) {
    Write-Output 'ERROR=No session id: CLAUDE_CODE_SESSION_ID is not set. Pass the session id as an argument.'
    exit 2
}

$configDir = if ($env:CLAUDE_CONFIG_DIR) { $env:CLAUDE_CONFIG_DIR } else { Join-Path $HOME '.claude' }
$log = Get-ChildItem -Path (Join-Path $configDir 'projects') -Filter "$SessionId.jsonl" -Recurse -File -ErrorAction SilentlyContinue |
    Select-Object -First 1
if (-not $log) {
    Write-Output "ERROR=No session log $SessionId.jsonl under $configDir\projects."
    exit 1
}

function Get-Text($content) {
    if ($content -is [string]) { return $content }
    return (@($content | Where-Object { $_.type -eq 'text' } | ForEach-Object { $_.text }) -join "`n`n")
}

function Format-Elapsed([TimeSpan]$span) {
    $s = [Math]::Max(0, [int][Math]::Floor($span.TotalSeconds))
    return '{0}:{1:00}:{2:00}' -f [Math]::Floor($s / 3600), [Math]::Floor(($s % 3600) / 60), ($s % 60)
}

$messages = New-Object System.Collections.Generic.List[object]
foreach ($line in [IO.File]::ReadLines($log.FullName)) {
    if ($line -notmatch '"type":"(user|assistant)"') { continue }
    try { $entry = $line | ConvertFrom-Json } catch { continue }
    if ($entry.type -notin 'user', 'assistant') { continue }
    if ($entry.isSidechain -or $entry.isMeta -or $entry.isCompactSummary -or $entry.isVisibleInTranscriptOnly) { continue }

    $text = (Get-Text $entry.message.content).Trim()
    if (-not $text) { continue }

    if ($entry.type -eq 'user') {
        $command = [regex]::Match($text, '<command-name>(.*?)</command-name>')
        if ($command.Success) {
            $commandArgs = [regex]::Match($text, '(?s)<command-args>(.*?)</command-args>').Groups[1].Value.Trim()
            $text = ($command.Groups[1].Value + ' ' + $commandArgs).Trim()
        } elseif ($text.StartsWith('<') -or $text.StartsWith('[Request interrupted')) {
            continue
        }
    }

    $stamp = $entry.timestamp
    $time = if ($stamp -is [DateTime]) { [DateTimeOffset]$stamp.ToUniversalTime() }
            else { [DateTimeOffset]::Parse($stamp, [Globalization.CultureInfo]::InvariantCulture) }
    $messages.Add([pscustomobject]@{ Time = $time; Speaker = $(if ($entry.type -eq 'user') { 'User' } else { 'Claude' }); Text = $text })
}

$start = $messages | Where-Object { $_.Speaker -eq 'User' -and $_.Text -match '^/aoc\b' } | Select-Object -First 1
if (-not $start) {
    Write-Output 'ERROR=No /aoc command found in this session.'
    exit 1
}

$started = $false
foreach ($m in $messages) {
    if ($m -eq $start) { $started = $true }
    if (-not $started) { continue }
    Write-Output "=== [$(Format-Elapsed ($m.Time - $start.Time))] $($m.Speaker)"
    Write-Output $m.Text
    Write-Output ''
}
