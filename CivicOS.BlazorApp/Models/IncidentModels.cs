namespace CivicOS.BlazorApp.Models
{
    public class IncidentModel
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

    public class CreateIncidentModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string LocationText { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }

    public class UpdateStatusModel
    {
        public string NewStatus { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public Guid? AssignedToId { get; set; }
    }

    public class AnalyticsSummary
    {
        public int TotalIncidents { get; set; }
        public int ActiveIncidents { get; set; }
        public int ResolvedToday { get; set; }
        public int CriticalIncidents { get; set; }
        public int EmergencyUrgency { get; set; }
        public double AverageResolutionHours { get; set; }
        public List<CategoryCount> ByCategory { get; set; } = new();
        public List<SeverityCount> BySeverity { get; set; } = new();
        public List<StatusCount> ByStatus { get; set; } = new();
    }

    public class CategoryCount
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class SeverityCount
    {
        public string Severity { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class StatusCount
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class AdminUser
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
    public class IncidentCommentModel
    {
        public Guid Id { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorRole { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}