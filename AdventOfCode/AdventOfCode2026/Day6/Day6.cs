using CsharpDotNetUtils;

namespace AdventOfCode2026.Day6;

public class Day6
{
    public static void Part1()
    {
        var adjacencyList = CreateGraph();
        var q = new Queue<int>();
        var visited = new HashSet<int>();
        var distances = new Dictionary<int, int>();
        
        // Scan adjacency list (graph) to find the four corner nodes, these will be the starting nodes for our multi-source BFS
        // Note: in the grid, all corner nodes have only 2 (orthogonal) neighbors
        var cornerNodes = new List<int>();
        foreach (var node in adjacencyList.Keys)
        {
            if (adjacencyList[node].Count == 2)
            {
                cornerNodes.Add(node);
            }
        }
        
        // Add all four corner nodes to the queue and start the BFS. The center node will be the node with the longest distance from the starting
        // nodes, i.e. from the corners. To start BFS, add corner nodes to visited and set distance to 0.
        cornerNodes.ForEach(node => q.Enqueue(node));
        cornerNodes.ForEach(node => visited.Add(node));
        cornerNodes.ForEach(node => distances.Add(node, 0));
        while (q.Count > 0)
        {
            var currentNode = q.Dequeue();
            // process node
            foreach (var neighbor in adjacencyList[currentNode])
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    distances.Add(neighbor, distances[currentNode] + 1);
                    q.Enqueue(neighbor);
                }
            }
        }
        
        // Get node with the greatest distance
        var maxDistance = distances.Values.Max();
        var centerNode = distances.Keys.Where(n => distances[n] == maxDistance).First();
        Console.WriteLine($"[Day6 | part 1]: center node is {centerNode}"); 
    }

    private static Dictionary<int, List<int>> CreateGraph()
    {
        using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day6/input.txt");
        var graph = new Dictionary<int, List<int>>();
        
        while (!reader.EndOfStream)
        {
            var line = reader.ReadLine();
            var nodeList = line!.Split(",");
            var twoNodes = nodeList[0].Split("-");
            var currentNode = int.Parse(twoNodes[0]);

            if (!graph.ContainsKey(currentNode))
            {
                graph.Add(currentNode, [int.Parse(twoNodes[1])]);
            }
            else
            {
                graph[currentNode].Add(int.Parse(twoNodes[1]));
            }
            
            if (!graph.ContainsKey(int.Parse(twoNodes[1])))
            {
                graph.Add(int.Parse(twoNodes[1]), [currentNode]);
            }
            else
            {
                graph[int.Parse(twoNodes[1])].Add(currentNode);
            }
            
            for (var i = 1; i < nodeList.Length; i++)
            {
                graph[currentNode].Add(int.Parse(nodeList[i]));
                if (!graph.ContainsKey(int.Parse(nodeList[i])))
                {
                    graph.Add(int.Parse(nodeList[i]), [currentNode]);
                }
                else
                {
                    graph[int.Parse(nodeList[i])].Add(currentNode);
                }
            }
        }
        return graph;
    }
}