using System;

namespace PartA_Q1
{
    class Program
    {
        static StartupManager manager = new StartupManager();

        static void Main(string[] args)
        {
            // Pre-load data from example if needed, or just start empty.
            // Let's add an option to load test data.
            
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Venture Capital Startup Management System ===");
                Console.WriteLine("A. Register a new startup");
                Console.WriteLine("B. Add an investor allocation and perform matching");
                Console.WriteLine("C. Complete a funding deal");
                Console.WriteLine("D. View all startups in the pipeline");
                Console.WriteLine("E. Check whether any startup is currently matched");
                Console.WriteLine("T. Run Test Scenario (from prompt)");
                Console.WriteLine("X. Exit");
                Console.Write("Select an option: ");
                
                string choice = Console.ReadLine()?.ToUpper();

                switch (choice)
                {
                    case "A":
                        RegisterStartup();
                        break;
                    case "B":
                        MatchInvestor();
                        break;
                    case "C":
                        CompleteFunding();
                        break;
                    case "D":
                        ViewStartups();
                        break;
                    case "E":
                        CheckMatched();
                        break;
                    case "T":
                        RunTestScenario();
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

        static void RegisterStartup()
        {
            Console.Write("Enter ID: ");
            string id = Console.ReadLine();
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Sector: ");
            string sector = Console.ReadLine();
            Console.Write("Enter Stage: ");
            string stage = Console.ReadLine();
            Console.Write("Enter Urgency (1-10): ");
            if (int.TryParse(Console.ReadLine(), out int urgency))
            {
                manager.RegisterStartup(id, name, sector, stage, urgency);
            }
            else
            {
                Console.WriteLine("Invalid urgency.");
            }
        }

        static void MatchInvestor()
        {
            Console.Write("Enter Investor Sector: ");
            string sector = Console.ReadLine();
            Console.Write("Enter Investor Stage Preference: ");
            string stage = Console.ReadLine();

            var match = manager.MatchInvestor(sector, stage);
            if (match != null)
            {
                Console.WriteLine($"\nMatch Found: {match.Name} (ID: {match.Id})");
                Console.WriteLine("Status updated to Matched.");
            }
            else
            {
                Console.WriteLine("\nNo suitable match found.");
            }
        }

        static void CompleteFunding()
        {
            Console.Write("Enter Startup ID to fund: ");
            string id = Console.ReadLine();
            if (manager.CompleteFunding(id))
            {
                Console.WriteLine("Funding completed! Startup removed from active pipeline.");
            }
            else
            {
                Console.WriteLine("Startup not found or not in Matched status.");
            }
        }

        static void ViewStartups()
        {
            Console.WriteLine("\n--- Current Pipeline ---");
            var shutdowns = manager.GetStartups();
            foreach (var s in shutdowns)
            {
                Console.WriteLine(s);
            }
        }

        static void CheckMatched()
        {
            if (manager.AnyStartupMatched())
            {
                Console.WriteLine("There are startups currently Matched pending funding.");
            }
            else
            {
                Console.WriteLine("No startups are currently matched.");
            }
        }

        static void RunTestScenario()
        {
            Console.WriteLine("\nRunning Test Scenario...");
            // Clear existing or start fresh
            manager = new StartupManager();
            
            // 1. Register Startups
            manager.RegisterStartup("S001", "PayFlow", "Fintech", "Seed", 2);
            manager.RegisterStartup("S002", "HealthMax", "Healthtech", "Seed", 3);
            manager.RegisterStartup("S003", "LearnX", "Edtech", "Pre-seed", 1);
            manager.RegisterStartup("S004", "SkillHub", "Edtech", "Pre-seed", 1);
            manager.RegisterStartup("S005", "MediLink", "Healthtech", "Seed", 2);

            ViewStartups();

            // 2. Investor Allocation: Edtech, Pre-seed
            Console.WriteLine("\nInvestor Allocation: Edtech, Pre-seed");
            var match1 = manager.MatchInvestor("Edtech", "Pre-seed");
            Console.WriteLine($"Result: {match1?.Name} selected."); // Expected LearnX (S003)

            ViewStartups();

            // 3. Complete Funding for S003
            Console.WriteLine("\nFunding S003...");
            manager.CompleteFunding("S003");
            
            // 4. Another Allocation
            Console.WriteLine("\nInvestor Allocation 2: Edtech, Pre-seed");
            var match2 = manager.MatchInvestor("Edtech", "Pre-seed");
            Console.WriteLine($"Result: {match2?.Name} selected."); // Expected SkillHub (S004)
            
            ViewStartups();
        }
    }
}
