using System;

namespace AdventOfCode.Year2026;

class Day9 : IPuzzle
{
    public string ExampleInput => """
        ...#..
        ......
        F...F.
        L..7..
        ......
        ...#..
        """;

    public object ExampleAnswer1 => 290521;
    public object ExampleAnswer2 => 662985;

    private char[,] _mainboard;
    private int _closedLoopTraceCount;

    public void Prepare(string input)
    {
        var lines = input.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        _mainboard = new char[lines[0].Length, lines.Length];
        _closedLoopTraceCount = 0;
        for (var y = 0; y < lines.Length; y++)
            for (var x = 0; x < lines[y].Length; x++)
            {
                _mainboard[x, y] = lines[y][x];
                if (_mainboard[x, y] != '#')
                    _closedLoopTraceCount++;
            }
    }

    public object SolvePart1()
    {
        FixTraces();

        return CalculatePrintingTime();
    }

    private void FixTraces()
    {
        int printedInThisRound;

        do
        {
            printedInThisRound = 0;
            
            for (var y = 0; y < _mainboard.GetLength(1); y++)
            {
                for (var x = 0; x < _mainboard.GetLength(0); x++)
                {
                    var trace = _mainboard[x, y];
                    if (trace == '.')
                    {
                        char foundTrace = TryFixTrace(x, y);
                        if (foundTrace != '.')
                        {
                            _mainboard[x, y] = foundTrace;
                            printedInThisRound++;
                        }
                    }
                }
            }
        } while (printedInThisRound != 0);
    }

    private char TryFixTrace(int x, int y)
    {
        bool? canConnectLeft   = TraceAt(x - 1, y) == '#' ? false : null;
        bool? canConnectRight  = TraceAt(x + 1, y) == '#' ? false : null;
        bool? canConnectTop    = TraceAt(x, y - 1) == '#' ? false : null;
        bool? canConnectBottom = TraceAt(x, y + 1) == '#' ? false : null;

        if (canConnectLeft is null)
            canConnectLeft = ConnectsRight(TraceAt(x - 1, y)) ? true : TraceAt(x - 1, y) == '.' ? null : false;

        if (canConnectRight is null)
            canConnectRight = ConnectsLeft(TraceAt(x + 1, y)) ? true : TraceAt(x + 1, y) == '.' ? null : false;

        if (canConnectTop is null)
            canConnectTop = ConnectsBottom(TraceAt(x, y - 1)) ? true : TraceAt(x, y - 1) == '.' ? null : false;

        if (canConnectBottom is null)
            canConnectBottom = ConnectsTop(TraceAt(x, y + 1)) ? true : TraceAt(x, y + 1) == '.' ? null : false;

        if (canConnectRight is false && canConnectTop is false)
            return '7';
        if (canConnectLeft is false && canConnectTop is false)
            return 'F';
        if (canConnectRight is false && canConnectBottom is false)
            return 'J';
        if (canConnectLeft is false && canConnectBottom is false)
            return 'L';
        if (canConnectLeft is false && canConnectRight is false)
            return '|';
        if (canConnectTop is false && canConnectBottom is false)
            return '-';

        if (canConnectLeft is true && canConnectRight is true)
            return '-';
        if (canConnectTop is true && canConnectBottom is true)
            return '|';
        if (canConnectRight is true && canConnectTop is true)
            return 'L';
        if (canConnectLeft is true && canConnectTop is true)
            return 'J';
        if (canConnectRight is true && canConnectBottom is true)
            return 'F';
        if (canConnectLeft is true && canConnectBottom is true)
            return '7';
        
        return '.';
    }

    private object CalculatePrintingTime()
    {
        long printingTime = 0;
        for (var y = 0; y < _mainboard.GetLength(1); y++)
        {
            for (var x = 0; x < _mainboard.GetLength(0); x++)
            {
                var trace = _mainboard[x, y];
                if (trace != '.' && trace != '#')
                {
                    printingTime += GetPrintingTime(x, y, trace);
                }
            }
        }
        
        return printingTime;
    }

    private long GetPrintingTime(int x, int y, char foundTrace)
    {
        return foundTrace switch
        {
            '|' => 2 * PositionFactor(x, y),
            '-' => 3 * PositionFactor(x, y),
            'F' => 5 * PositionFactor(x, y),
            '7' => 7 * PositionFactor(x, y),
            'L' => 11 * PositionFactor(x, y),
            'J' => 13 * PositionFactor(x, y),
            _ => throw new ArgumentOutOfRangeException(nameof(foundTrace), foundTrace, null)
        };
    }

    private static long PositionFactor(int x, int y) => 1 + 1000 * x + y;

    public object SolvePart2()
    {
        if (!TryRepairBoard())
            throw new InvalidOperationException("No single loop found");

        return CalculatePrintingTime();
    }

    private bool TryRepairBoard()
    {
        FixTraces();
        
        if (!IsBoardValid() || HasIncompleteLoop())
            return false;

        for (var y = 0; y < _mainboard.GetLength(1); y++)
        {
            for (var x = 0; x < _mainboard.GetLength(0); x++)
            {
                if (_mainboard[x, y] != '.')
                    continue;

                foreach (var guess in "|-F7LJ")
                {
                    var backup = (char[,])_mainboard.Clone();
                    _mainboard[x, y] = guess;
                    if (TryRepairBoard())
                        return true;
                    _mainboard = backup;
                }

                return false;
            }
        }

        return true;
    }

    private bool IsBoardValid()
    {
        var width = _mainboard.GetLength(0);
        var height = _mainboard.GetLength(1);

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var trace = _mainboard[x, y];
                if (trace == '#')
                    continue;

                var left = TraceAt(x - 1, y);
                var right = TraceAt(x + 1, y);
                var top = TraceAt(x, y - 1);
                var bottom = TraceAt(x, y + 1);

                bool? connectLeft   = left == '#'   ? false : left == '.'   ? null : ConnectsRight(left);
                bool? connectRight  = right == '#'  ? false : right == '.'  ? null : ConnectsLeft(right);
                bool? connectTop    = top == '#'    ? false : top == '.'    ? null : ConnectsBottom(top);
                bool? connectBottom = bottom == '#' ? false : bottom == '.' ? null : ConnectsTop(bottom);

                if (trace == '.')
                {
                    var mustConnect = 0;
                    var mightConnect = 0;
                    foreach (var side in new[] { connectLeft, connectRight, connectTop, connectBottom })
                    {
                        if (side is true)
                            mustConnect++;
                        if (side is not false)
                            mightConnect++;
                    }

                    if (mustConnect > 2 || mightConnect < 2)
                        return false;
                    continue;
                }

                if (connectLeft is not null && connectLeft != ConnectsLeft(trace))
                    return false;
                if (connectRight is not null && connectRight != ConnectsRight(trace))
                    return false;
                if (connectTop is not null && connectTop != ConnectsTop(trace))
                    return false;
                if (connectBottom is not null && connectBottom != ConnectsBottom(trace))
                    return false;
            }
        }

        return true;
    }

    private bool HasIncompleteLoop()
    {
        var width = _mainboard.GetLength(0);
        var height = _mainboard.GetLength(1);

        var visited = new bool[width, height];
        for (var startY = 0; startY < height; startY++)
        {
            for (var startX = 0; startX < width; startX++)
            {
                if (visited[startX, startY] || _mainboard[startX, startY] is '#' or '.')
                    continue;

                int previousX = -1, previousY = -1;
                int x = startX, y = startY;
                var loopLength = 0;

                while (true)
                {
                    visited[x, y] = true;
                    loopLength++;

                    var trace = _mainboard[x, y];
                    int nextX = x, nextY = y;
                    if (ConnectsLeft(trace) && !(x - 1 == previousX && y == previousY))
                        nextX = x - 1;
                    else if (ConnectsRight(trace) && !(x + 1 == previousX && y == previousY))
                        nextX = x + 1;
                    else if (ConnectsTop(trace) && !(x == previousX && y - 1 == previousY))
                        nextY = y - 1;
                    else if (ConnectsBottom(trace) && !(x == previousX && y + 1 == previousY))
                        nextY = y + 1;

                    if (nextX == startX && nextY == startY)
                    {
                        if (loopLength != _closedLoopTraceCount)
                            return true;
                        break;
                    }

                    if (TraceAt(nextX, nextY) is '#' or '.')
                        break;

                    previousX = x;
                    previousY = y;
                    x = nextX;
                    y = nextY;
                }
            }
        }

        return false;
    }

    private char TraceAt(int x, int y) =>
        x < 0 || y < 0 || x >= _mainboard.GetLength(0) || y >= _mainboard.GetLength(1) ? '#' : _mainboard[x, y];

    private static bool ConnectsLeft(char trace) => trace is '-' or 'J' or '7';
    private static bool ConnectsRight(char trace) => trace is '-' or 'F' or 'L';
    private static bool ConnectsTop(char trace) => trace is '|' or 'L' or 'J';
    private static bool ConnectsBottom(char trace) => trace is '|' or 'F' or '7';
}
