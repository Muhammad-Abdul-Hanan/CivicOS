using CivicOS.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CivicOS.Core.Entities
{
    public class Incident
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IncidentCategory Category { get; set; }
        public IncidentSeverity Severity { get; set; }
        public IncidentStatus Status { get; set; } = IncidentStatus.Reported;
        public string LocationText { get; set; } = string.Empty;
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime ReportedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public int EscalationScore { get; set; } = 0;
        public UrgencyLevel UrgencyLevel { get; set; } = UrgencyLevel.Routine;
        public int DuplicateCount { get; set; } = 0;

        public Guid ReportedById { get; set; }
        public Guid? AssignedToId { get; set; }

        public User? ReportedBy { get; set; }
        public User? AssignedTo { get; set; }
        public ICollection<IncidentUpdate> Updates { get; set; } = new List<IncidentUpdate>();
        public ICollection<IncidentComment> Comments { get; set; } = new List<IncidentComment>();
    }
}
