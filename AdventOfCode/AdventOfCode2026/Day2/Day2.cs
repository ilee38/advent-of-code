using CsharpDotNetUtils;

namespace AdventOfCode2026.Day2;

public class Day2
{
    private static readonly List<char> Waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
    
    public static void Part1()
    {
        var currentWaypointIndex = 0;
        var totalDistance = 0;
        
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day2/input.txt");
        while (!reader.EndOfStream)
        {
            var travelDistanceToNextWaypoint = 0;
            var nextWaypoint = reader.Read();
            do
            {
                travelDistanceToNextWaypoint++;
                currentWaypointIndex = (currentWaypointIndex + 1) % Waypoints.Count;
            } while (nextWaypoint != Waypoints[currentWaypointIndex]);

            totalDistance += travelDistanceToNextWaypoint;
        }
        
        Console.WriteLine($"[Day2 / Part 1] Total Distance: {totalDistance}");
    }

    public static void Part2()
    {
        var currentWaypointIndex = 0;
        var totalDistance = 0;
        
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day2/input.txt");
        var travelDistanceToNextWaypoint = 0;
        
        var program = reader.ReadToEnd().ToList();
        while (program.Count > 0)
        {
            for (var i = 0; i < Waypoints.Count; i++)
            {
                var bestNext = Waypoints[(currentWaypointIndex - i + Waypoints.Count) % Waypoints.Count];
                var bestNextFoundIndex = program.IndexOf(bestNext);
                if (bestNextFoundIndex >= 0)
                {
                    program.RemoveAt(bestNextFoundIndex);
                    do
                    {
                        travelDistanceToNextWaypoint++;
                        currentWaypointIndex = (currentWaypointIndex + 1) % Waypoints.Count;
                    } while (bestNext != Waypoints[currentWaypointIndex]); 
                    break;
                }
            }    
            totalDistance += travelDistanceToNextWaypoint;
            travelDistanceToNextWaypoint = 0;
        }
        Console.WriteLine($"[Day2 / Part 2] Total Distance: {totalDistance}");
    }
}