using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;
using CivicOS.Core.Enums;

namespace CivicOS.Core.Interfaces
{
    public interface IIncidentRepository
    {
        Task<IEnumerable<Incident>> GetAllAsync();
        Task<IEnumerable<Incident>> GetByUserIdAsync(Guid userId);
        Task<Incident?> GetByIdAsync(Guid id);
        Task<Incident> CreateAsync(Incident incident);
        Task<Incident> UpdateAsync(Incident incident);
        Task<IEnumerable<Incident>> GetByCategoryAsync(IncidentCategory category);
        Task<IEnumerable<Incident>> GetByStatusAsync(IncidentStatus status);
        Task<int> GetActiveCountAsync();
        Task<IEnumerable<Incident>> GetUnresolvedAsync();
        Task AddUpdateAsync(IncidentUpdate update);
        Task AddCommentAsync(IncidentComment comment);
        Task<IEnumerable<IncidentComment>> GetCommentsAsync(Guid incidentId);
    }
}
