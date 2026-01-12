using System;
using System.Collections.Generic;

namespace PartB_Scenario01
{
    public enum NodeType
    {
        Question,
        Plan
    }

    public class TreeNode
    {
        public NodeType Type { get; set; }
        public string Text { get; set; } // The Question text or the Plan description
        
        // Children mapped by Option Choice (e.g., "1. Weight Loss" -> Node)
        // Key: The option string selected by user to get here.
        public Dictionary<string, TreeNode> Children { get; set; }

        public TreeNode(NodeType type, string text)
        {
            Type = type;
            Text = text;
            Children = new Dictionary<string, TreeNode>();
        }

        public void AddChild(string option, TreeNode child)
        {
            if (Children.ContainsKey(option))
            {
                Children[option] = child; // Overwrite if exists
            }
            else
            {
                Children.Add(option, child);
            }
        }
        
        public bool IsLeaf => Children.Count == 0;
    }
}
