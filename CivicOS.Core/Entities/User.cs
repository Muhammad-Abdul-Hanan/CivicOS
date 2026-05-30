using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Enums;

namespace CivicOS.Core.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Citizen;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public ICollection<Incident> ReportedIncidents { get; set; } = new List<Incident>();
        public ICollection<Incident> AssignedIncidents { get; set; } = new List<Incident>();
        public ICollection<IncidentUpdate> Updates { get; set; } = new List<IncidentUpdate>();
    }
}