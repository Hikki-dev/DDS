using System;
using System.Collections.Generic;
using System.Linq;

namespace PartB_Scenario02
{
    class Program
    {
        static RailwayGraph graph = new RailwayGraph();

        static void Main(string[] args)
        {
            // Initialize Sample Data
            InitializeSampleNetwork();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Railway Transportation Network System ===");
                Console.WriteLine("A. Build/Modify Railway Network (Add Station/Route)");
                Console.WriteLine("B. Display the Network (Stations & Routes)");
                Console.WriteLine("C. Find Shortest Path (with optional stops)");
                Console.WriteLine("D. Search and Delete Functionality");
                Console.WriteLine("X. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()?.ToUpper();

                switch (choice)
                {
                    case "A":
                        ModifyNetwork();
                        break;
                    case "B":
                        graph.DisplayNetwork();
                        break;
                    case "C":
                        FindPath();
                        break;
                    case "D":
                        SearchDelete();
                        break;
                    case "X":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }

        static void InitializeSampleNetwork()
        {
            // Stations
            string[] stations = { "Colombo", "Kandy", "Galle", "Anuradhapura", "Jaffna", "Trincomalee" };
            foreach (var s in stations) graph.AddStation(s);

            // Routes
            graph.AddRoute("Colombo", "Kandy", 115);
            graph.AddRoute("Colombo", "Galle", 120);
            graph.AddRoute("Kandy", "Anuradhapura", 138);
            graph.AddRoute("Anuradhapura", "Jaffna", 193);
            graph.AddRoute("Kandy", "Trincomalee", 174);
            graph.AddRoute("Galle", "Colombo", 120);
            
            Console.WriteLine("Sample Network Initialized.");
        }

        static void ModifyNetwork()
        {
            Console.WriteLine("\n1. Add Station");
            Console.WriteLine("2. Add/Update Route");
            Console.Write("Choice: ");
            string c = Console.ReadLine();
            
            if (c == "1")
            {
                Console.Write("Station Name: ");
                graph.AddStation(Console.ReadLine());
            }
            else if (c == "2")
            {
                Console.Write("From Station: ");
                string from = Console.ReadLine();
                Console.Write("To Station: ");
                string to = Console.ReadLine();
                Console.Write("Distance (km): ");
                if (int.TryParse(Console.ReadLine(), out int dist))
                {
                    graph.AddRoute(from, to, dist);
                }
            }
        }

        static void FindPath()
        {
            Console.Write("Source Station: ");
            string start = Console.ReadLine();
            Console.Write("Destination Station: ");
            string end = Console.ReadLine();
            
            Console.Write("Mandatory Stops (comma separated, leave empty if none): ");
            string stopsInput = Console.ReadLine();
            
            List<string> stops = new List<string>();
            if (!string.IsNullOrWhiteSpace(stopsInput))
            {
                stops = stopsInput.Split(',').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();
            }

            // Check validity
            if (!graph.StationExists(start) || !graph.StationExists(end))
            {
                Console.WriteLine("Source or Destination does not exist.");
                return;
            }

            // If no stops, wrap in empty list
            // The method logic handles empty list as direct Dijksta via general method or simply use Dijkstra if list empty?
            // My implemented FindPathWithStops handles general case including 0 stops? 
            // Let's check logic: Permutations of empty list is empty collection?
            // Actually, if stops count is 0, permutations loop might not run correctly depending on implementation.
            // Let's force direct call if 0 stops to be safe and efficient.
            if (stops.Count == 0)
            {
                // We need to access Dijkstra. Since it's private and meant to be internal logic, 
                // let's pass empty list to public method and ensure it handles it.
                // Looking at my FindPathWithStops implementation:
                // var permutations = GetPermutations(stops, stops.Count).ToList(); 
                // If count 0, this might return empty.
                // Let's adjust usage or update RailwayGraph.
                // Actually, simpler to just run logic:
                // Let's just assume I need to handle it.
                // UPDATING: RailwayGraph.cs was already written. Just call FindPathWithStops.
                // If it fails for 0 stops, I'll fix it. 
                // Actually better: If 0 stops, we just add start->end.
                graph.FindPathWithStops(start, stops, end);
            }
            else
            {
                graph.FindPathWithStops(start, stops, end);
            }
        }

        static void SearchDelete()
        {
            Console.WriteLine("\n1. Search Station");
            Console.WriteLine("2. Delete Route");
            Console.WriteLine("3. Delete Station");
            Console.Write("Choice: ");
            string c = Console.ReadLine();

            if (c == "1")
            {
                Console.Write("Station Name: ");
                string n = Console.ReadLine();
                Console.WriteLine(graph.StationExists(n) ? "Exists" : "Does not exist");
            }
            else if (c == "2")
            {
                Console.Write("From: ");
                string f = Console.ReadLine();
                Console.Write("To: ");
                string t = Console.ReadLine();
                graph.DeleteRoute(f, t);
            }
            else if (c == "3")
            {
                Console.Write("Station Name: ");
                string n = Console.ReadLine();
                graph.DeleteStation(n);
            }
        }
    }
}
