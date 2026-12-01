using CsharpDotNetUtils;

namespace AdventOfCode2026.Day1;

public class Day1
{
    public static void Part1()
    {
        var idFrequencyTable = new Dictionary<string, int>();
        using (var ids = TextUtils.GetStreamReaderFromTextFile(@"Day1/input-1.txt"))
        {
            while (!ids.EndOfStream)
            {
                var id = ids.ReadLine();
                if (!idFrequencyTable.ContainsKey(id))
                {
                    idFrequencyTable.Add(id, 1);
                }
                else
                {
                    idFrequencyTable[id] += 1;
                }
            }
        }

        var firstMostCommonId = GetIdWithHighestFrequency(ref idFrequencyTable);
        idFrequencyTable.Remove(firstMostCommonId);
        var secondMostCommonId = GetIdWithHighestFrequency(ref idFrequencyTable);
        idFrequencyTable.Remove(secondMostCommonId);
        var thirdMostCommonId = GetIdWithHighestFrequency(ref idFrequencyTable);

        var idMultiplication =
            int.Parse(firstMostCommonId) * int.Parse(secondMostCommonId) * int.Parse(thirdMostCommonId);
        Console.WriteLine($"[Day1 / part 1]: Total = {idMultiplication}");
    }

    private static string GetIdWithHighestFrequency(ref Dictionary<string, int> idFrequencyTable)
    {
        var max = 0;
        var mostFrequentId = string.Empty;
        foreach (var id in idFrequencyTable.Keys)
        {
            if (idFrequencyTable[id] > max)
            {
                max = idFrequencyTable[id];
                mostFrequentId = id;
            }
        }

        return mostFrequentId;
    }
    
    /// <summary>
    /// Part 2 methods
    /// </summary>

    public static void Part2()
    {
        var idFrequencyTable = new Dictionary<string, int>();
        using (var ids = TextUtils.GetStreamReaderFromTextFile(@"Day1/input-1.txt"))
        {
            while (!ids.EndOfStream)
            {
                var id = ids.ReadLine();
                if (!idFrequencyTable.ContainsKey(id))
                {
                    idFrequencyTable.Add(id, 1);
                }
                else
                {
                    idFrequencyTable[id] += 1;
                }
            }
        }

        var firstLeastCommonId = GetIdWithLowestFrequency(ref idFrequencyTable);
        idFrequencyTable.Remove(firstLeastCommonId);
        var secondLeastCommonId = GetIdWithLowestFrequency(ref idFrequencyTable);
        idFrequencyTable.Remove(secondLeastCommonId);
        var thirdLeastCommonId = GetIdWithLowestFrequency(ref idFrequencyTable);

        var idMultiplication =
            int.Parse(firstLeastCommonId) * int.Parse(secondLeastCommonId) * int.Parse(thirdLeastCommonId);
        Console.WriteLine($"[Day1 / part 2]: Total = {idMultiplication}");
    }

    private static string GetIdWithLowestFrequency(ref Dictionary<string, int> idFrequencyTable)
    {
        var min = int.MaxValue;
        var leastFrequentId = string.Empty;
        foreach (var id in idFrequencyTable.Keys)
        {
            if (idFrequencyTable[id] < min)
            {
                min = idFrequencyTable[id];
                leastFrequentId = id;
            }
        }

        return leastFrequentId;       
    }
}