using System.ComponentModel.DataAnnotations;

namespace CivicOS.Core.DTOs.Incident
{
    public class UpdateIncidentStatusDto
    {
        [Required]
        public string NewStatus { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public Guid? AssignedToId { get; set; }
    }
}