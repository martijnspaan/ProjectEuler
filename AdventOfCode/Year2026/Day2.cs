using System.Collections.Generic;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day2 : IPuzzle
{
    private IDictionary<(char,char),int> Distances => new Dictionary<(char,char),int>
    {
        // Starting at Red
        {('r','o'), 1}, {('r','y'), 2}, {('r','g'), 3}, {('r','b'), 4}, {('r','v'), 5}, {('r','r'), 6},
        // Starting at Orange
        {('o','o'), 6}, {('o','y'), 1}, {('o','g'), 2}, {('o','b'), 3}, {('o','v'), 4}, {('o','r'), 5},
        // Starting at Yellow
        {('y','o'), 5}, {('y','y'), 6}, {('y','g'), 1}, {('y','b'), 2}, {('y','v'), 3}, {('y','r'), 4},
        // Starting at Green
        {('g','o'), 4}, {('g','y'), 5}, {('g','g'), 6}, {('g','b'), 1}, {('g','v'), 2}, {('g','r'), 3},
        // Starting at Blue
        {('b','o'), 3}, {('b','y'), 4}, {('b','g'), 5}, {('b','b'), 6}, {('b','v'), 1}, {('b','r'), 2},
        // Starting at Violet
        {('v','o'), 2}, {('v','y'), 3}, {('v','g'), 4}, {('v','b'), 5}, {('v','v'), 6}, {('v','r'), 1},
    };  
    
    public string ExampleInput => "obbvb";
    public string ExampleInput2 => "rybryb";

    public object ExampleAnswer1 => 16;
    public object ExampleAnswer2 => 32;

    private string _program;
    private string _startingPoint = "r";

    public void Prepare(string input)
    {
        _program = input.ReplaceLineEndings("\n").Trim();
    }

    public object SolvePart1()
    {
        return _startingPoint.Concat(_program).Zip(_program, (a, b) => Distances[(a, b)]).Sum();
    }

    public object SolvePart2()
    {
        var remaining = new List<char>(_program);
        var orderedProgram = new List<char>();

        char current = _startingPoint[0];

        while (remaining.Count > 0)
        {
            orderedProgram.Add(current = remaining.MaxBy(c => Distances[(current, c)]));
            remaining.Remove(current);
        }
        
        return _startingPoint.Concat(orderedProgram).Zip(orderedProgram, (a, b) => Distances[(a, b)]).Sum();
    }
}
