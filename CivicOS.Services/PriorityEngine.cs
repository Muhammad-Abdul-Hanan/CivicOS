using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;
using CivicOS.Core.Enums;

namespace CivicOS.Services
{
    public static class PriorityEngine
    {
        public static void Calculate(Incident incident)
        {
            int score = 0;

            // Step 1: Base score from severity
            score += incident.Severity switch
            {
                IncidentSeverity.Critical => 100,
                IncidentSeverity.High => 70,
                IncidentSeverity.Medium => 40,
                IncidentSeverity.Low => 10,
                _ => 10
            };

            // Step 2: Category multiplier
            double multiplier = incident.Category switch
            {
                IncidentCategory.Fire => 2.0,
                IncidentCategory.Medical => 1.8,
                IncidentCategory.Flood => 1.6,
                IncidentCategory.GasLeak => 1.6,
                IncidentCategory.Crime => 1.4,
                IncidentCategory.PowerOutage => 1.2,
                IncidentCategory.RoadDamage => 1.0,
                IncidentCategory.Other => 0.8,
                _ => 1.0
            };

            score = (int)(score * multiplier);

            // Step 3: Time escalation — older unresolved incidents score higher
            var hoursOpen = (DateTime.UtcNow - incident.ReportedAt).TotalHours;
            if (hoursOpen > 72) score += 60;
            else if (hoursOpen > 48) score += 40;
            else if (hoursOpen > 24) score += 20;

            // Step 4: Duplicate report boost — capped at 50
            int duplicateBonus = Math.Min(incident.DuplicateCount * 5, 50);
            score += duplicateBonus;

            // Step 5: Assign final score and urgency level
            incident.EscalationScore = score;
            incident.UrgencyLevel = score switch
            {
                >= 151 => UrgencyLevel.Emergency,
                >= 101 => UrgencyLevel.Urgent,
                >= 51 => UrgencyLevel.Elevated,
                _ => UrgencyLevel.Routine
            };
        }
    }
}