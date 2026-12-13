using System.Reflection.Metadata.Ecma335;
using CsharpDotNetUtils;

namespace AdventOfCode2026.Day5;

public class Day5
{
   /// <summary>
   ///  Use BFS to find all the numbers that can be made with at most 3 buttons. The nodes are the numbers (starting from 0)
   /// and each edge is the button press, i.e. the operation on the node (number). If a node has already been "visited",
   /// i.e. the number was already obtained, then we don't continue to explore that node.
   /// At the end just add the unique nodes
   /// </summary>
   public static void Part1()
   {
      var buttonsList = GetButtons();
      var q = new Queue<long>();
      var visited = new HashSet<long>();
      var adjacencyList = new Dictionary<long, List<long>>();
      
      // These are the distances from the root node (i.e. 0) to every other node. Here we want only the child, or neighbor 
      // nodes that are at most 3 hops in distance. I.e. we're only interested in the numbers (nodes) reached by at most
      // three button presses.
      var distances = new Dictionary<long, int>();

      visited.Add(0);
      q.Enqueue(0);
      distances[0] = 0;
      while (q.Count > 0)
      {
         var currentNumber = q.Dequeue();
         adjacencyList.Add(currentNumber, new List<long>());
         
         // Process current node (i.e. number). Each button press represents an "edge" that takes us to the next node.
         // we need to press each button in the buttons list to know what are the nodes in the next level. In this way, we're 
         // creating the graph as we go
         foreach (var button in buttonsList)
         {
            var buttonPressResult = PressButton(currentNumber, button);
            
            // If we already have the number, we don't process it anymore. Thus pruning all paths that make repeated numbers.
            if (!visited.Contains(buttonPressResult))
            {
               adjacencyList[currentNumber].Add(buttonPressResult);    
            }
         }

         foreach (var neighbor in adjacencyList[currentNumber])
         {
            if (!visited.Contains(neighbor))
            {
               visited.Add(neighbor);
               if (distances.ContainsKey(neighbor))
               {
                  distances[neighbor] = distances[currentNumber] + 1;
               }
               else
               {
                  distances.Add(neighbor, distances[currentNumber] + 1);
               }

               // We're only interested in neighbors at most 3 distances apart
               if (distances[neighbor] < 3)
               {
                  q.Enqueue(neighbor);     
               }
            }
         }
      }
      var sumOfNumbers = visited.Sum();
      Console.WriteLine($"[Day 5 | Part 1]: {sumOfNumbers}");
   }

   public static void Part2()
   {
      var buttonsList = GetButtons();
      var q = new Queue<long>();
      var visited = new HashSet<long>();
      var adjacencyList = new Dictionary<long, List<long>>();
      
      // These are the distances from the root node (i.e. 0) to every other node.
      var distances = new Dictionary<long, int>();

      visited.Add(0);
      q.Enqueue(0);
      distances[0] = 0;
      while (q.Count > 0)
      {
         var currentNumber = q.Dequeue();
         adjacencyList.Add(currentNumber, new List<long>());
         
         // Process current node (i.e. number). Each button press represents an "edge" that takes us to the next node.
         // we need to press each button in the buttons list to know what are the nodes in the next level. In this way, we're 
         // creating the graph as we go
         foreach (var button in buttonsList)
         {
            var buttonPressResult = PressButton(currentNumber, button);
            
            // Since the "microwave's display" can only show at most four digits, i.e. 9999 is the highest number we can reach, we don't consider higher numbers
            var nextNumber = buttonPressResult < 10000 ? buttonPressResult : currentNumber;
            
            // If we already have the number, we don't process it anymore. Thus pruning all paths that make repeated numbers.
            if (!visited.Contains(nextNumber))
            {
               adjacencyList[currentNumber].Add(nextNumber);    
            }
         }

         foreach (var neighbor in adjacencyList[currentNumber])
         {
            if (!visited.Contains(neighbor))
            {
               visited.Add(neighbor);
               if (distances.ContainsKey(neighbor))
               {
                  distances[neighbor] = distances[currentNumber] + 1;
               }
               else
               {
                  distances.Add(neighbor, distances[currentNumber] + 1);
               }
               q.Enqueue(neighbor);     
            }
         }
      }
      var sumOfNumbers = visited.Sum();
      Console.WriteLine($"[Day 5 | Part 2]: {sumOfNumbers}");     
   }

   private static List<string> GetButtons()
   {
      using var reader = TextUtils.GetStreamReaderFromTextFile(@"Day5/input.txt");
      var line = reader.ReadLine();
      var buttons = line!.Split(" ");
      
      return buttons.ToList();
   }

   private static long PressButton(long currentNumber, string button)
   {
      long result = 0;
      var numberString = string.Empty;
      
      switch (button)
      {
         case "[oct]":
            numberString = Convert.ToString(currentNumber, 8);
            result = long.Parse(numberString);
            break;
         case "[bksp]":
            // This operation performs a Python's style integer division.
            // Difference: C# truncates toward zero; Python’s // floors toward negative infinity. So C# -7 / 2 is -3, while Python -7 // 2 is -4.
            result = (long)Math.Floor((double)currentNumber / 10);
            break;
         case "[6]":
            if (currentNumber == 0)
            {
               result = 6;
            }
            else
            {
               numberString = $"{currentNumber}6";
               result = long.Parse(numberString);
            }
            break;
         case "[*9]":
            result = currentNumber * 9;
            break;
         case "[1->9]":
            numberString = currentNumber.ToString();
            var newString = numberString.Replace('1', '9'); 
            result = long.Parse(newString);
            break;
         case "[/3]":
            // This operation performs a Python's style integer division (see [bksp]).
            result = (long)Math.Floor((double)currentNumber / 3);
            break;
         case "[*7]":
            result = currentNumber * 7;
            break;
         case "[0->9]":
            numberString = currentNumber.ToString();
            var newStr = numberString.Replace('0', '9'); 
            result = long.Parse(newStr);
            break;
         case "[3]":
            if (currentNumber == 0)
            {
               result = 3;
            }
            else
            {
               numberString = $"{currentNumber}3";
               result = long.Parse(numberString);
            }
            break;            
         case "[9]":
            if (currentNumber == 0)
            {
               result = 9;
            }
            else
            {
               numberString = $"{currentNumber}9";
               result = long.Parse(numberString);
            }
            break;
         case "[/2]":
            // This operation performs a Python's style integer division (see [bksp]).
            result = (long)Math.Floor((double)currentNumber / 2);
            break;
      }
      return result;
   }
}