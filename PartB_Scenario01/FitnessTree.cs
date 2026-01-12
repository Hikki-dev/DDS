using System;
using System.Collections.Generic;
using System.Linq;

namespace PartB_Scenario01
{
    public class FitnessTree
    {
        public TreeNode Root { get; set; }

        public FitnessTree()
        {
            // Initialize with a placeholder or empty
            Root = null;
        }

        // A. Take the Quiz
        public void StartQuiz()
        {
            if (Root == null)
            {
                Console.WriteLine("Decision tree is empty. Please initialize it first.");
                return;
            }

            TreeNode current = Root;
            
            while (current != null)
            {
                if (current.Type == NodeType.Plan)
                {
                    Console.WriteLine($"\nRecommended Plan: {current.Text}");
                    return;
                }

                Console.WriteLine($"\n{current.Text}");
                int index = 1;
                var options = current.Children.Keys.ToList();
                
                if (options.Count == 0)
                {
                    Console.WriteLine("Error: Question node has no options. Ending.");
                    return;
                }

                foreach (var opt in options)
                {
                    Console.WriteLine($"{index}. {opt}");
                    index++;
                }

                Console.Write("Enter your choice (number): ");
                if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= options.Count)
                {
                    string selectedOption = options[choice - 1];
                    current = current.Children[selectedOption];
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }
            }
        }

        // B. Build/Extend Tree (Helper to setup sample)
        public void InitializeSampleTree()
        {
            Root = new TreeNode(NodeType.Question, "What is your primary fitness goal?");

            // Level 1 Nodes
            var q2 = new TreeNode(NodeType.Question, "Q2 (Weight Loss): What is your preferred activity style?");
            var q3 = new TreeNode(NodeType.Question, "Q3 (Muscle Gain): Which training style suits you best?");
            var planA = new TreeNode(NodeType.Plan, "Plan A: Yoga & Meditation Routine");
            var planB = new TreeNode(NodeType.Plan, "Plan B: Balanced Lifestyle Plan");

            Root.AddChild("Weight Loss", q2);
            Root.AddChild("Muscle Gain", q3);
            Root.AddChild("Flexibility & Mindfulness", planA);
            Root.AddChild("Overall Health & Balance", planB);

            // Level 2 Nodes (Children of Q2)
            q2.AddChild("Cardio Intensive", new TreeNode(NodeType.Plan, "Plan C: HIIT & Running Schedule"));
            q2.AddChild("Low-Impact", new TreeNode(NodeType.Plan, "Plan D: Swimming & Cycling Routine"));
            q2.AddChild("Diet-Centric", new TreeNode(NodeType.Plan, "Plan E: Calorie Deficit + Nutrition Guidance"));

            // Level 2 Nodes (Children of Q3)
            q3.AddChild("Strength Training", new TreeNode(NodeType.Plan, "Plan F: Powerlifting Program"));
            q3.AddChild("Functional Fitness", new TreeNode(NodeType.Plan, "Plan G: CrossFit/Calisthenics Plan"));
            q3.AddChild("Progressive Hypertrophy", new TreeNode(NodeType.Plan, "Plan H: Bodybuilding Split Routine"));
            
            Console.WriteLine("Sample Tree Initialized Successfully.");
        }

        // B. Add new question at leaf
        // This requires finding a leaf node first. For MVP simplicity, we might ask user for Plan Name to replace.
        public bool ReplacePlanWithQuestion(string planName, string newQuestionText, Dictionary<string, string> newOptionsAndPlans)
        {
            TreeNode parent = null;
            TreeNode target = null;
            string targetKey = "";

            FindNodeParent(Root, planName, ref parent, ref target, ref targetKey);

            if (target != null && target.Type == NodeType.Plan)
            {
                // Create new Question Node
                TreeNode newQ = new TreeNode(NodeType.Question, newQuestionText);
                foreach (var entry in newOptionsAndPlans)
                {
                    newQ.AddChild(entry.Key, new TreeNode(NodeType.Plan, entry.Value));
                }

                // Replace in parent
                if (parent != null)
                {
                    parent.Children[targetKey] = newQ;
                }
                else
                {
                    // If replacing root (unlikely for Plan, but possible if tree had 1 node)
                    Root = newQ;
                }
                return true;
            }
            return false;
        }

        // C. View All functionality (DFS traversal)
        public void ViewAllPlans()
        {
             Console.WriteLine("\n--- All Fitness Plans ---");
             TraverseAndPrint(Root, "");
        }

        private void TraverseAndPrint(TreeNode node, string prefix)
        {
            if (node == null) return;

            if (node.Type == NodeType.Plan)
            {
                Console.WriteLine($"{prefix}- [PLAN] {node.Text}");
            }
            else
            {
                Console.WriteLine($"{prefix}- [Q] {node.Text}");
                foreach (var child in node.Children)
                {
                    TraverseAndPrint(child.Value, prefix + "  ");
                }
            }
        }

        // D. Search
        public void SearchNode(string query)
        {
            bool found = SearchRecursive(Root, query);
            if (found)
                Console.WriteLine($"Found: '{query}' exists in the tree.");
            else
                Console.WriteLine($"Not Found: '{query}' does not exist.");
        }

        private bool SearchRecursive(TreeNode node, string query)
        {
            if (node == null) return false;
            if (node.Text.Contains(query, StringComparison.OrdinalIgnoreCase)) return true;

            foreach (var child in node.Children.Values)
            {
                if (SearchRecursive(child, query)) return true;
            }
            return false;
        }

        // Helper to find node and its parent
        private void FindNodeParent(TreeNode current, string targetText, ref TreeNode parent, ref TreeNode target, ref string childKey)
        {
            if (current == null || target != null) return;

            // Check children
            foreach (var kvp in current.Children)
            {
                if (kvp.Value.Text.Equals(targetText, StringComparison.OrdinalIgnoreCase))
                {
                    parent = current;
                    target = kvp.Value;
                    childKey = kvp.Key;
                    return;
                }
                // Recurse
                FindNodeParent(kvp.Value, targetText, ref parent, ref target, ref childKey);
                if (target != null) return;
            }
        }

        // E. Remove Plan
        // If we remove a plan, we might leave a question with fewer options.
        // Prompt says: "If the plan is part of a multi-option question, allow replacing or pruning the entire question branch"
        public bool RemovePlan(string planName)
        {
             TreeNode parent = null;
             TreeNode target = null;
             string targetKey = "";
             
             FindNodeParent(Root, planName, ref parent, ref target, ref targetKey);

             if (target != null && parent != null)
             {
                 parent.Children.Remove(targetKey);
                 Console.WriteLine($"Removed plan '{planName}'.");
                 
                 // Cleanup: If parent question has no children, maybe remove it too? 
                 // Or just leave it as a dead end (bad UX). 
                 // For this assignment, simple removal is usually acceptable unless specified otherwise.
                 if (parent.Children.Count == 0)
                 {
                     Console.WriteLine("Warning: The parent question now has no options.");
                 }
                 return true;
             }
             return false;
        }
    }
}
