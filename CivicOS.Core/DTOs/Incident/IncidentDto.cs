using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CivicOS.Core.DTOs.Incident
{
    public class IncidentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public DateTime ReportedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int EscalationScore { get; set; }
        public string UrgencyLevel { get; set; } = string.Empty;
        public int DuplicateCount { get; set; }
        public string ReportedBy { get; set; } = string.Empty;
        public Guid ReportedById { get; set; }
        public string? AssignedTo { get; set; }
        public Guid? AssignedToId { get; set; }
    }
}