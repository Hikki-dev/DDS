using System;
using System.Collections.Generic;
using System.Linq;

namespace PartB_Scenario02
{
    public class RailwayGraph
    {
        // Adjacency List: Station Name -> List of Edges
        private Dictionary<string, List<Edge>> adjList;

        public RailwayGraph()
        {
            adjList = new Dictionary<string, List<Edge>>();
        }

        public void AddStation(string name)
        {
            if (!adjList.ContainsKey(name))
            {
                adjList[name] = new List<Edge>();
            }
        }

        public void AddRoute(string from, string to, int distance)
        {
            if (!adjList.ContainsKey(from)) AddStation(from);
            if (!adjList.ContainsKey(to)) AddStation(to);

            // Check if route already exists
            var existing = adjList[from].FirstOrDefault(e => e.TargetStation == to);
            if (existing != null)
            {
                existing.Distance = distance; // Update distance
            }
            else
            {
                adjList[from].Add(new Edge(to, distance));
            }
        }

        public void DisplayNetwork()
        {
            Console.WriteLine("\n--- Railway Network ---");
            foreach (var station in adjList)
            {
                Console.Write($"[{station.Key}] -> ");
                if (station.Value.Count == 0)
                {
                    Console.WriteLine("No outgoing routes");
                }
                else
                {
                    foreach (var edge in station.Value)
                    {
                        Console.Write($"({edge.TargetStation}, {edge.Distance}km) ");
                    }
                    Console.WriteLine();
                }
            }
        }

        public bool StationExists(string name)
        {
            return adjList.ContainsKey(name);
        }

        public void DeleteRoute(string from, string to)
        {
            if (adjList.ContainsKey(from))
            {
                var edge = adjList[from].FirstOrDefault(e => e.TargetStation == to);
                if (edge != null)
                {
                    adjList[from].Remove(edge);
                    Console.WriteLine($"Route {from} -> {to} removed.");
                }
            }
        }
        
        public void DeleteStation(string name)
        {
            if (adjList.ContainsKey(name))
            {
                // Remove all incoming edges first
                foreach (var station in adjList)
                {
                    station.Value.RemoveAll(e => e.TargetStation == name);
                }
                // Remove the station
                adjList.Remove(name);
                Console.WriteLine($"Station {name} and all associated routes deleted.");
            }
        }

        // Dijkstra's Algorithm
        private class PathResult
        {
            public List<string> Path { get; set; }
            public int Cost { get; set; }
        }

        private PathResult Dijkstra(string start, string end)
        {
            var distances = new Dictionary<string, int>();
            var previous = new Dictionary<string, string>();
            var priorityQueue = new SortedList<int, string>(new DuplicateKeyComparer<int>()); // Or simple logic

            // Initialize distances
            foreach (var station in adjList.Keys)
            {
                distances[station] = int.MaxValue;
            }
            distances[start] = 0;

            // Simple Priority Queue implementation using List for clarity without external dependencies
            var unvisited = new List<string>(adjList.Keys);

            while (unvisited.Count > 0)
            {
                // Get node with smallest distance
                string current = unvisited.OrderBy(n => distances[n]).First();
                unvisited.Remove(current);

                if (distances[current] == int.MaxValue) break; // Remaining are unreachable
                if (current == end) break; // Reached destination

                if (adjList.ContainsKey(current))
                {
                    foreach (var edge in adjList[current])
                    {
                        if (unvisited.Contains(edge.TargetStation))
                        {
                            int newDist = distances[current] + edge.Distance;
                            if (newDist < distances[edge.TargetStation])
                            {
                                distances[edge.TargetStation] = newDist;
                                previous[edge.TargetStation] = current;
                            }
                        }
                    }
                }
            }

            if (distances[end] == int.MaxValue) return null; // No path

            // Reconstruct path
            var path = new List<string>();
            string curr = end;
            while (curr != null)
            {
                path.Insert(0, curr);
                previous.TryGetValue(curr, out curr);
            }

            return new PathResult { Path = path, Cost = distances[end] };
        }

        // Handle mandatory stops
        // Since prompt says "mandatory stop stations that must be visited... (in an optimal order)", this is TSP.
        // However, usually for these assignments, if user gives stops A, B, we might just assume Sequence: Start -> A -> B -> End 
        // OR check Permutations. For N stops, N! permutations.
        // Given complexity, let's assume specific order OR simple permutation if N is small.
        // Let's implement simple permutation for "optimal order".
        public void FindPathWithStops(string start, List<string> stops, string end)
        {
            if (!distancesCache.Any()) 
            {
                // If we want to be fancy, we could cache Dijkstra results, but re-running is fine for small graph.
            }

            // Generate all permutations of stops
            var permutations = GetPermutations(stops, stops.Count).ToList();
            
            PathResult bestFullRoute = null;

            foreach (var perm in permutations)
            {
                // Route: Start -> Stop1 -> Stop2 ... -> End
                var currentSequence = new List<string>();
                currentSequence.Add(start);
                currentSequence.AddRange(perm);
                currentSequence.Add(end);

                int totalCost = 0;
                var fullPath = new List<string>();
                bool possible = true;

                // Segment by segment
                for (int i = 0; i < currentSequence.Count - 1; i++)
                {
                    var segStart = currentSequence[i];
                    var segEnd = currentSequence[i+1];

                    var segmentResult = Dijkstra(segStart, segEnd);
                    if (segmentResult == null)
                    {
                        possible = false;
                        break;
                    }

                    // Add to total
                    totalCost += segmentResult.Cost;
                    
                    // Add path nodes (avoiding duplicates at junctions)
                    if (i > 0) segmentResult.Path.RemoveAt(0); // Remove start of segment as it is end of prev
                    fullPath.AddRange(segmentResult.Path);
                }

                if (possible)
                {
                    if (bestFullRoute == null || totalCost < bestFullRoute.Cost)
                    {
                        bestFullRoute = new PathResult { Path = fullPath, Cost = totalCost };
                    }
                }
            }

            if (bestFullRoute != null)
            {
                Console.WriteLine($"\nShortest Path via Stops [{string.Join(", ", stops)}]:");
                Console.WriteLine(string.Join(" -> ", bestFullRoute.Path));
                Console.WriteLine($"Total Distance: {bestFullRoute.Cost} km");
            }
            else
            {
                Console.WriteLine("\nNo valid path found visiting all mandatory stops.");
            }
        }

        // Helper for Permutations
        private static IEnumerable<IEnumerable<T>> GetPermutations<T>(IEnumerable<T> list, int length)
        {
            if (length == 1) return list.Select(t => new T[] { t });

            return GetPermutations(list, length - 1)
                .SelectMany(t => list.Where(e => !t.Contains(e)),
                    (t1, t2) => t1.Concat(new T[] { t2 }));
        }

        // Helper internal
        private Dictionary<string, int> distancesCache = new Dictionary<string, int>();

        // Comparer specifically for SortedList to allow duplicates? 
        // Actually, typically explicit PriorityQueue implementation is cleaner, 
        // but since I used custom List Logic in Dijkstra above, I don't need this.
        public class DuplicateKeyComparer<TKey> : IComparer<TKey> where TKey : IComparable
        {
            public int Compare(TKey x, TKey y)
            {
                int result = x.CompareTo(y);
                if (result == 0) return 1; // Handle equality as being greater
                return result;
            }
        }
    }
}
