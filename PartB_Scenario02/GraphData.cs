using System;

namespace PartB_Scenario02
{
    public class Station
    {
        public string Name { get; set; }

        public Station(string name)
        {
            Name = name;
        }

        public override int GetHashCode()
        {
            return Name.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if (obj is Station other)
                return Name == other.Name;
            return false;
        }
    }

    public class Edge
    {
        public string TargetStation { get; set; }
        public int Distance { get; set; }

        public Edge(string target, int distance)
        {
            TargetStation = target;
            Distance = distance;
        }
    }
}
