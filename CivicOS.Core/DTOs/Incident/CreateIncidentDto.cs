using System.ComponentModel.DataAnnotations;

namespace CivicOS.Core.DTOs.Incident
{
    public class CreateIncidentDto
    {
        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string Severity { get; set; } = string.Empty;

        [Required]
        public string LocationText { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }
    }
}