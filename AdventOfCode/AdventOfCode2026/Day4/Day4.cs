using CsharpDotNetUtils;

namespace AdventOfCode2026.Day4;

public class Day4
{
    public static void Part1()
    {
        // TODO: debug solution, result is too high (8891)
        
        var totalInstructionCount = 0;
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day4/input.txt");

        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            if (line == null)
                continue;

            var barcode = line.ToCharArray();
            var length = barcode.Length;
            var uniqueChars = new HashSet<char>(barcode);

            // Remove '?' from the set of unique characters
            uniqueChars.Remove('?');

            // Special case: barcode contains no '?' characters
            if (!(barcode.Contains('?') || uniqueChars.Count == 1))
            {
                if (uniqueChars.Count == line.Length)
                {
                    totalInstructionCount += uniqueChars.Count;   
                }
                else
                {
                    Console.WriteLine($"{line}");    
                }
                continue;
            }

            // Other special cases:
            // 1) All characters were '?'
            // 2) Only one unique character
            if (uniqueChars.Count == 0 || uniqueChars.Count == 1)
            {
                totalInstructionCount ++;
                continue;
            }

            var minimumInstructions = uniqueChars.Count;
            var p2 = minimumInstructions;
            while (p2 < length)
            {
                var done = false;
                for (var i = p2; i < length; i++)
                {
                    if (barcode[i] != '?')
                    {
                        // check if left side partition can fit a char in position (i - p2)
                        // and that left side partition has a '?' in the required position (i - p2)
                        if (!((p2 - 1) >= (i - p2) && barcode[i - p2] == '?'))
                        {
                            done = false;
                            break;
                        }
                    }
                    if (i == length - 1)
                    {
                        done = true;
                    }
                }
                if (done)
                    break;
                p2++;
            }
            totalInstructionCount += p2;
        }
        Console.WriteLine($"[Day 4 | Part 1] Instruction count: {totalInstructionCount}");
    }
}