namespace CivicOS.WinForms.Models
{
    public class LocalIncident
    {
        public int LocalId { get; set; }
        public string RemoteId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public string UrgencyLevel { get; set; } = string.Empty;
        public int EscalationScore { get; set; }
        public string ReportedBy { get; set; } = string.Empty;
        public string AssignedTo { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool HasPendingSync { get; set; } = false;
        public string PendingStatus { get; set; } = string.Empty;
        public string PendingNote { get; set; } = string.Empty;
    }
}