using System;

namespace PartA_Q1
{
    public enum StartupStatus
    {
        Queued,
        Matched,
        Funded
    }

    public class Startup
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Sector { get; set; }
        public string Stage { get; set; }
        public int Urgency { get; set; } // Lower number = Higher priority
        public StartupStatus Status { get; set; }
        public DateTime RegistrationTimestamp { get; private set; }

        public Startup(string id, string name, string sector, string stage, int urgency)
        {
            Id = id;
            Name = name;
            Sector = sector;
            Stage = stage;
            Urgency = urgency;
            Status = StartupStatus.Queued;
            RegistrationTimestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return $"ID: {Id} | Name: {Name} | Sector: {Sector} | Stage: {Stage} | Urgency: {Urgency} | Status: {Status}";
        }
    }
}
