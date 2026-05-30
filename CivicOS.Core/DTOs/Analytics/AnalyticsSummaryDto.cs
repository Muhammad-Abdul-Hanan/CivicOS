using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CivicOS.Core.DTOs.Analytics
{
    public class AnalyticsSummaryDto
    {
        public int TotalIncidents { get; set; }
        public int ActiveIncidents { get; set; }
        public int ResolvedToday { get; set; }
        public int CriticalIncidents { get; set; }
        public int EmergencyUrgency { get; set; }
        public double AverageResolutionHours { get; set; }
        public List<CategoryCountDto> ByCategory { get; set; } = new();
        public List<SeverityCountDto> BySeverity { get; set; } = new();
        public List<StatusCountDto> ByStatus { get; set; } = new();
    }

    public class CategoryCountDto
    {
        public string Category { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class SeverityCountDto
    {
        public string Severity { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class StatusCountDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}