using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Enums;

namespace CivicOS.Core.Entities
{
    public class IncidentUpdate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid IncidentId { get; set; }
        public Guid UpdatedById { get; set; }
        public IncidentStatus OldStatus { get; set; }
        public IncidentStatus NewStatus { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Incident? Incident { get; set; }
        public User? UpdatedBy { get; set; }
    }
}
