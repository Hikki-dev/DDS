using System;
using System.Collections.Generic;
using System.Linq;

namespace PartA_Q1
{
    public class StartupManager
    {
        // Using LinkedList to strictly maintain insertion order (FIFO)
        private LinkedList<Startup> _startups;

        public StartupManager()
        {
            _startups = new LinkedList<Startup>();
        }

        public void RegisterStartup(string id, string name, string sector, string stage, int urgency)
        {
            // Simple validation to ensure unique ID could be added here
            var startup = new Startup(id, name, sector, stage, urgency);
            _startups.AddLast(startup); // FIFO
            Console.WriteLine($"Startup {name} registered successfully.");
        }

        public Startup MatchInvestor(string sector, string stage)
        {
            // 1. Sector & Stage match
            // 2. Status is Queued
            var candidates = _startups
                .Where(s => s.Sector.Equals(sector, StringComparison.OrdinalIgnoreCase) &&
                            s.Stage.Equals(stage, StringComparison.OrdinalIgnoreCase) &&
                            s.Status == StartupStatus.Queued)
                .ToList();

            if (!candidates.Any())
            {
                return null;
            }

            // 3. Lowest Urgency number (Highest priority)
            // 4. FIFO (Already preserved if we use stable sort or just pick first of best urgency)
            
            // Since candidates is a List derived from LinkedList (preserving order),
            // if we OrderBy Urgency, the stable sort (or if not stable, we use secondary key) ensures FIFO.
            // Linq OrderBy is stable.
            
            var bestMatch = candidates
                .OrderBy(s => s.Urgency)
                .ThenBy(s => s.RegistrationTimestamp) // Explicitly ensure FIFO by time if needed, though OrderBy is stable
                .First();

            bestMatch.Status = StartupStatus.Matched;
            return bestMatch;
        }

        public bool CompleteFunding(string startupId)
        {
            // Find startup
            var startup = _startups.FirstOrDefault(s => s.Id == startupId);
            if (startup != null && startup.Status == StartupStatus.Matched)
            {
                startup.Status = StartupStatus.Funded;
                // "Removed from active list": We can either remove it from the list entirely or just keep it as funded.
                // The prompt says "removed from active list", implying it shouldn't be matched again.
                // Our Match logic filters by "Queued", so "Funded" effectively removes it from active matching.
                // If we specifically need to DELETE it:
                // _startups.Remove(startup); 
                // However, for records, it's usually better to keep it with a status. 
                // Let's assume updating status is sufficient for "active list" logic.
                return true;
            }
            return false;
        }

        public IEnumerable<Startup> GetStartups()
        {
            return _startups;
        }
        
        // Helper to check if any startup is currently matched
        public bool AnyStartupMatched()
        {
            return _startups.Any(s => s.Status == StartupStatus.Matched);
        }
    }
}
