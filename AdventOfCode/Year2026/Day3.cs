using System;
using System.Linq;

namespace AdventOfCode.Year2026;

class Day3 : IPuzzle
{
    public string ExampleInput => """
                                  #.###
                                  .##.#
                                  ##.##
                                  .#.#.
                                  .##.#
                                  """;
    
    public string ExampleInput2 => """
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  #######
                                  """;

    public object ExampleAnswer1 => 1;
    public object ExampleAnswer2 => 196;

    private string _map;
    private int _mapWidth;

    public void Prepare(string input)
    {
        _map = input.Replace("\n", string.Empty);
        _mapWidth = (int)Math.Sqrt(_map.Length);
    }

    public object SolvePart1()
    {
        return _map.Select(FindSquares).Sum();
    }

    private int FindSquares(char treeChar , int currentTreeIndex)
    {
        int squaresFound = 0;
        
        if (treeChar != '#')
            return 0; // No tree found

        int nextTreeIndex = currentTreeIndex;
        
        while (nextTreeIndex != -1)
        {
            nextTreeIndex = _map.IndexOf('#', nextTreeIndex + 1);
            
            if (nextTreeIndex <= 0)
                continue; // No next tree found
            
            if ((nextTreeIndex / _mapWidth) != (currentTreeIndex / _mapWidth))
                continue; // Not in same row
            
            int distance = nextTreeIndex - currentTreeIndex;
            int bottomLeftIndex = currentTreeIndex + (distance * _mapWidth);
            int bottomRightIndex = currentTreeIndex + (distance * (_mapWidth+1));

            if (bottomRightIndex >= _map.Length)
                continue; // Square (partly) outside map
            
            if (_map[bottomLeftIndex] is not '#')
                continue; // No bottom-left tree
            
            if (_map[bottomRightIndex] is not '#')
                continue; // No bottom-right tree

            squaresFound++;
        }
        
        return squaresFound;
    }

    public object SolvePart2()
    {
        return _map.Select(FindSquaresAnyRotation).Sum();
    }
    
    private int FindSquaresAnyRotation(char treeChar , int currentTreeIndex)
    {
        int squaresFound = 0;
        
        if (treeChar != '#')
            return 0; // No tree found

        int currentTreeX = currentTreeIndex % _mapWidth;
        int currentTreeY = currentTreeIndex / _mapWidth;
        int nextTreeIndex = currentTreeIndex;
        
        while (nextTreeIndex != -1)
        {
            nextTreeIndex = _map.IndexOf('#', nextTreeIndex + 1);
            
            if (nextTreeIndex <= 0)
                continue; // No next tree found

            int xOffset = nextTreeIndex % _mapWidth - currentTreeX;
            int yOffset = nextTreeIndex / _mapWidth - currentTreeY;

            if (xOffset <= 0)
                continue; // Only sides pointing right-down, so every square is counted exactly once

            int thirdTreeX = currentTreeX - yOffset;
            int thirdTreeY = currentTreeY + xOffset;
            int lastTreeX = thirdTreeX + xOffset;
            int lastTreeY = thirdTreeY + yOffset;

            if (thirdTreeX < 0 || lastTreeY >= _mapWidth)
                continue; // Square (partly) outside map

            if (_map[thirdTreeY * _mapWidth + thirdTreeX] is not '#')
                continue; // No third tree

            if (_map[lastTreeY * _mapWidth + lastTreeX] is not '#')
                continue; // No last tree

            squaresFound++;
        }
        
        return squaresFound;
    }
}
