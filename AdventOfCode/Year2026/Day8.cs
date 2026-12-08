using System;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day8 : IPuzzle
{
    public string ExampleInput => """
        Seed: abcde
        Password start: 60
        Password length: 8
        """;

    public object ExampleAnswer1 => "dceacbed";
    public object ExampleAnswer2 => "edebcaac";

    private string _seed;
    private long _passwordStart;
    private int _passwordLength;

    public void Prepare(string input)
    {
        var lines = input.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        _seed = lines[0].Split(':')[1].Trim();
        _passwordStart = int.Parse(lines[1].Split(':')[1]);
        _passwordLength = int.Parse(lines[2].Split(':')[1]);
    }

    public object SolvePart1()
    {
        int step = 0;
        string passwordWord = _seed;

        do
        {
            passwordWord += new string(passwordWord.Substring(step, ++step).Reverse().ToArray());
            
        } while (passwordWord.Length < _passwordStart + _passwordLength);
        return passwordWord.Substring((int)_passwordStart - 1, _passwordLength);
    }

    public object SolvePart2()
    {
        long start = _passwordStart + 100000000000000;
        string password = "";
        
        for (int i = 0; i < _passwordLength; i++)
            password += LetterAt(start + i);
        
        return password;
    }
    
    char LetterAt(long position)
    {
        // Replay each steps backwards
        while (position > _seed.Length)
        {
            long lengthBeforeStep = _seed.Length;
            long foundStep = 0;
            
            while (true)
            {
                foundStep++;
                if (position <= lengthBeforeStep + foundStep)
                    break;
                lengthBeforeStep += foundStep;
            }

            long positionInCopied = position - lengthBeforeStep;
            
            long copyStart = foundStep;
            long copyEnd  = copyStart + foundStep - 1;
            position = copyEnd - (positionInCopied - 1);
        }
        return _seed[(int)position - 1];
    }
}
