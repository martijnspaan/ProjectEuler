<#
  Downloads an Advent of Code puzzle description and personal input next to the puzzle classes:
    AdventOfCode\Year{year}\Input\Day{day}.puzzle.html   (puzzle articles only, refreshed every run)
    AdventOfCode\Year{year}\Input\Day{day}.txt           (input, downloaded once; the runner reads it too)
  These Input folders are git-ignored: Advent of Code asks not to publish inputs or puzzle text.
  Without arguments it uses "today" in US Eastern time (puzzles unlock at midnight EST).
  Requires the AoC-Session environment variable; AoC-UserAgent is sent as User-Agent when set.
  Prints KEY=VALUE lines; never prints the session cookie.
#>
param([int]$Year, [int]$Day)

$ErrorActionPreference = 'Stop'

$est = [DateTime]::UtcNow.AddHours(-5)
if (-not $Year) { $Year = $est.Year }
if (-not $Day) {
    if ($est.Month -ne 12) {
        Write-Output "ERROR=It is $($est.ToString('yyyy-MM-dd HH:mm')) in US Eastern time, not December. Pass year and day explicitly."
        exit 2
    }
    $Day = $est.Day
}

# Fall back to the user-level value so a freshly set variable works without restarting the parent app.
function Get-Setting([string]$Name) {
    $value = [Environment]::GetEnvironmentVariable($Name)
    if ([string]::IsNullOrWhiteSpace($value)) { $value = [Environment]::GetEnvironmentVariable($Name, 'User') }
    return $value
}

$session = Get-Setting 'AoC-Session'
if ([string]::IsNullOrWhiteSpace($session)) {
    Write-Output 'ERROR=The AoC-Session environment variable is not set.'
    exit 2
}
$userAgent = Get-Setting 'AoC-UserAgent'
if ([string]::IsNullOrWhiteSpace($userAgent)) { $userAgent = 'AdventOfCode-dotnet-runner' }

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..\..\..')).Path
$dir = Join-Path $repoRoot "AdventOfCode\Year$Year\Input"
New-Item -ItemType Directory -Force -Path $dir | Out-Null
$name = "Day$Day"
$puzzleFile = Join-Path $dir "$name.puzzle.html"
$inputFile = Join-Path $dir "$name.txt"
$url = "https://adventofcode.com/$Year/day/$Day"

function Get-AocFile([string]$Url, [string]$OutFile) {
    $tmp = "$OutFile.tmp"
    $code = & curl.exe -s -o $tmp -w '%{http_code}' -H "Cookie: session=$session" -A $userAgent $Url
    if ($code -ne '200') {
        Remove-Item -LiteralPath $tmp -ErrorAction SilentlyContinue
        return $code
    }
    Move-Item -Force -LiteralPath $tmp -Destination $OutFile
    return '200'
}

$rawPage = "$puzzleFile.raw"
$code = Get-AocFile $url $rawPage
if ($code -ne '200') {
    $reason = switch ($code) {
        '404' { 'puzzle not unlocked yet, or no such day' }
        { $_ -in '400', '500' } { 'the AoC-Session cookie is invalid or expired' }
        default { 'unexpected response' }
    }
    Write-Output "ERROR=Puzzle page $url returned HTTP $code ($reason)."
    exit 1
}

$utf8 = New-Object System.Text.UTF8Encoding($false)
$html = [IO.File]::ReadAllText($rawPage, $utf8)
Remove-Item -LiteralPath $rawPage
$title = [Net.WebUtility]::HtmlDecode([regex]::Match($html, '<h2>--- Day \d+: (.*?) ---</h2>').Groups[1].Value)
$articles = [regex]::Matches($html, '(?s)<article class="day-desc">.*?</article>')
[IO.File]::WriteAllText($puzzleFile, (($articles | ForEach-Object { $_.Value }) -join "`n`n"), $utf8)

if (-not (Test-Path -LiteralPath $inputFile)) {
    $code = Get-AocFile "$url/input" $inputFile
    if ($code -ne '200') {
        Write-Output "ERROR=Input download returned HTTP $code (session cookie missing or expired?)."
        exit 1
    }
    $inputStatus = 'downloaded'
} else {
    $inputStatus = 'cached'
}

$lines = [IO.File]::ReadAllText($inputFile).TrimEnd("`r", "`n") -split "`r?`n"

Write-Output "YEAR=$Year"
Write-Output "DAY=$Day"
Write-Output "TITLE=$title"
Write-Output "PARTS_AVAILABLE=$($articles.Count)"
Write-Output "PUZZLE_FILE=$puzzleFile"
Write-Output "INPUT_FILE=$inputFile"
Write-Output "INPUT_STATUS=$inputStatus"
Write-Output "INPUT_LINES=$($lines.Count)"
Write-Output "INPUT_MAX_LINE_LENGTH=$(($lines | Measure-Object -Property Length -Maximum).Maximum)"
