using System;
using System.Collections.Generic;

namespace PartB_Scenario01
{
    class Program
    {
        static FitnessTree tree = new FitnessTree();

        static void Main(string[] args)
        {
            // Initialize with sample data by default so user can test immediately
            tree.InitializeSampleTree();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Fitness Recommendation System (N-ary Tree) ===");
                Console.WriteLine("A. Take the Fitness Quiz");
                Console.WriteLine("B. Build/Extend the Decision Tree (Add Question at Leaf)");
                Console.WriteLine("C. View All Fitness Plans");
                Console.WriteLine("D. Search for a Fitness Plan or Question");
                Console.WriteLine("E. Remove a Fitness Plan");
                Console.WriteLine("X. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()?.ToUpper();

                switch (choice)
                {
                    case "A":
                        tree.StartQuiz();
                        break;
                    case "B":
                        ExtendTree();
                        break;
                    case "C":
                        tree.ViewAllPlans();
                        break;
                    case "D":
                        Search();
                        break;
                    case "E":
                        RemovePlan();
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

        static void ExtendTree()
        {
            Console.WriteLine("\n--- Extend Tree ---");
            Console.Write("Enter name of existing Plan to replace with a new Question: ");
            string targetPlan = Console.ReadLine();

            Console.Write("Enter new Question text: ");
            string newQuestion = Console.ReadLine();

            var newOptions = new Dictionary<string, string>();
            bool addingOptions = true;
            while (addingOptions)
            {
                Console.Write("Enter Option Text (e.g., 'High Intensity'): ");
                string opt = Console.ReadLine();
                Console.Write("Enter Resulting Plan Name (e.g., 'Crossfit'): ");
                string res = Console.ReadLine();
                
                if (!string.IsNullOrWhiteSpace(opt) && !string.IsNullOrWhiteSpace(res))
                {
                    newOptions.Add(opt, res);
                }

                Console.Write("Add another option? (y/n): ");
                if (Console.ReadLine()?.ToLower() != "y")
                    addingOptions = false;
            }

            if (newOptions.Count > 0)
            {
                bool success = tree.ReplacePlanWithQuestion(targetPlan, newQuestion, newOptions);
                if (success) Console.WriteLine("Tree extended successfully.");
                else Console.WriteLine("Could not find the specified Plan to replace.");
            }
            else
            {
                Console.WriteLine("Operation cancelled (no options provided).");
            }
        }

        static void Search()
        {
            Console.Write("Enter text to search: ");
            string q = Console.ReadLine();
            tree.SearchNode(q);
        }

        static void RemovePlan()
        {
            Console.Write("Enter exact name of Plan to remove: ");
            string p = Console.ReadLine();
            bool s = tree.RemovePlan(p);
            if (!s) Console.WriteLine("Plan not found.");
        }
    }
}
