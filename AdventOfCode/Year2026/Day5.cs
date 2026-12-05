using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AdventOfCode.Year2026;

class Day5 : IPuzzle
{
    public string ExampleInput => """
        [9] [*9] [/2] [1->9] [oct] [bksp]
        """;

    public object ExampleAnswer1 => 4268;
    public object ExampleAnswer2 => null;

    private Button[] _buttons;

    public void Prepare(string input)
    {
        _buttons = input
            .ReplaceLineEndings("\n")
            .Split([' ', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Select(Button.Create)
            .ToArray();
    }

    public object SolvePart1()
    {
        HashSet<int> found = new();
        for (int a = 0; a < _buttons.Length; a++)
        {
            var displayA = "0";
            displayA = _buttons[a].Operate(displayA);
            found.Add(int.Parse(displayA));
            
            for (int b = 0; b < _buttons.Length; b++)
            {
                var displayB = "0";
                displayB = _buttons[a].Operate(displayB);
                displayB = _buttons[b].Operate(displayB);
                found.Add(int.Parse(displayB));
                
                for (int c = 0; c < _buttons.Length; c++)
                {
                    var displayC = "0";
                    displayC = _buttons[a].Operate(displayC);
                    displayC = _buttons[b].Operate(displayC);
                    displayC = _buttons[c].Operate(displayC);
                    found.Add(int.Parse(displayC));
                }
            }
        }
        
        return found.Sum();
    }

    public object SolvePart2()
    {
        HashSet<string> visited = ["0"];
        HashSet<int> found = new();
        Queue<string> queue = new();
        queue.Enqueue("0");

        while (queue.TryDequeue(out var display))
        {
            foreach (var button in _buttons)
            {
                var updatedDisplay = button.Operate(display);
                if (updatedDisplay.Length > 4 || !visited.Add(updatedDisplay))
                    continue;

                found.Add(int.Parse(updatedDisplay));
                queue.Enqueue(updatedDisplay);
            }
        }

        return found.Sum();
    }

    internal class Button
    {
        private Button(Operator op, int value, int value2)
        {
            _operator = op;
            _value = value;
            _value2 = value2;
        }
        
        Operator _operator;
        int _value;
        int _value2;
        
        public string Operate(string display)
        {
            var updatedDisplay = _operator switch
            {
                Operator.Set => display == "0" ? _value.ToString() : display + _value,
                Operator.Octal => Convert.ToString(int.Parse(display), 8),
                Operator.Backspace => display.Length <= 1 ? "0" : display[..^1],
                Operator.Multiply => (long.Parse(display) * _value).ToString(),
                Operator.Divide => (long.Parse(display) / _value).ToString(),
                Operator.Replace => display.Replace(_value.ToString(), _value2.ToString()),
                _ => display
            };

            return updatedDisplay;
        }
        
        public static Button Create(string arg)
        {
            var (op, value, value2) = arg switch
            {
                "[oct]" => (Operator.Octal, -1, -1),
                "[bksp]" => (Operator.Backspace, -1, -1),

                var s when Regex.IsMatch(s, @"^\[\*\d+\]$")
                    => (Operator.Multiply, int.Parse("" + arg[2]), -1),

                var s when Regex.IsMatch(s, @"^\[/\d+\]$")
                    => (Operator.Divide, int.Parse("" + arg[2]), -1),

                var s when Regex.IsMatch(s, @"^\[\d+->\d+\]$")
                    => (Operator.Replace, int.Parse("" + arg[1]), int.Parse("" + arg[4])),

                _ => (Operator.Set, int.Parse("" + arg[1]), -1)
            };

            return new Button(op, value, value2);
        }
    }

    private enum Operator
    {
        Set,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace,
    }
}
