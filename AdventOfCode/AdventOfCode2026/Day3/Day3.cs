using System.Numerics;
using CsharpDotNetUtils;

namespace AdventOfCode2026.Day3;

public class Day3
{
    private static readonly HashSet<Complex> TreeLocations = new();
    
    // Inspecting the puzzle input, the grid is 141x141
    private const int GridWidth = 141;
    private const int GridHeight = 141;
    
    public static void Part1()
    {
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day3/input.txt");
        FillTreeCoordinates(reader);
        var squaresCount = 0;
        
        foreach (var tree in TreeLocations)
        {
            var x = tree.Real;
            var y = tree.Imaginary;

            // "walk" to the East edge
            for (var xEast = x + 1; xEast < GridWidth; xEast++)
            {
                var travelDistance = xEast - x;
                if (TreeLocations.Contains(new Complex(xEast, y)))
                {
                    // "walk" South by the same distance to check if there's a tree
                    var ySouth = y + travelDistance;
                    if (ySouth < GridHeight && TreeLocations.Contains(new Complex(xEast, ySouth)))
                    {
                        // "walk" West by the same distance to check if there's a tree
                        var xWest = xEast - travelDistance;
                        if (xWest >= 0 && TreeLocations.Contains(new Complex(xWest, ySouth)))
                        {
                            squaresCount++;
                        }
                    }
                }
            }
        }
        Console.WriteLine($"[Day 3 / Part 1]: Total squares count = {squaresCount}");
    }

    public static void Part2()
    {
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day3/input.txt");
        FillTreeCoordinates(reader);
        var squaresCount = 0;

        foreach (var tree1 in TreeLocations)
        {
            foreach (var tree2 in TreeLocations)
            {
                if (tree1 == tree2)
                    continue;

                var tiltedSideVector = tree2 - tree1;
                if (!(tiltedSideVector.Real >= 1 && tiltedSideVector.Imaginary >= 0))
                    continue;

                var tree3Coordinates = tree1 + (tiltedSideVector * Complex.ImaginaryOne);
                var tree4Coordinates = tree2 + (tiltedSideVector * Complex.ImaginaryOne);
                if (TreeLocations.Contains(tree3Coordinates) && TreeLocations.Contains(tree4Coordinates))
                {
                    squaresCount++;
                }
            }
        }
        Console.WriteLine($"[Day 3 / Part 2]: Total squares count = {squaresCount}");
    }
    
    private static void FillTreeCoordinates(StreamReader reader)
    {
        while (!reader.EndOfStream)
        {
            for (var y = 0; y < GridHeight; y++)
            {
                var line = reader.ReadLine();
                if (line == null)
                    break;
                
                var lineChars = line.ToCharArray();
                for (var x = 0; x < GridWidth; x++)
                {
                    var positionContent = lineChars[x];
                    if (positionContent == '#')
                    {
                        TreeLocations.Add(new Complex(x, y));
                    }
                }
            }    
        }
        
    }
}