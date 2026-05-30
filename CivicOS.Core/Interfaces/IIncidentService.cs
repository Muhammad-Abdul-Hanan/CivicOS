using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.DTOs.Analytics;
using CivicOS.Core.DTOs.Incident;

namespace CivicOS.Core.Interfaces
{
    public interface IIncidentService
    {
        Task<IEnumerable<IncidentDto>> GetAllIncidentsAsync();
        Task<IEnumerable<IncidentDto>> GetMyIncidentsAsync(Guid userId);
        Task<IncidentDto?> GetIncidentByIdAsync(Guid id);
        Task<IncidentDto> CreateIncidentAsync(CreateIncidentDto dto, Guid reportedById);
        Task<IncidentDto?> UpdateStatusAsync(Guid id, UpdateIncidentStatusDto dto, Guid updatedById);
        Task<AnalyticsSummaryDto> GetAnalyticsAsync();
        Task<IEnumerable<IncidentDto>> GetAssignedIncidentsAsync(Guid adminId);
        Task RecalculateAllScoresAsync();
        Task<IncidentDto?> ReportDuplicateAsync(Guid incidentId);
        Task<IEnumerable<IncidentCommentDto>> GetCommentsAsync(Guid incidentId);
        Task<IncidentCommentDto> AddCommentAsync(Guid incidentId, AddCommentDto dto, Guid authorId, string authorName, string authorRole);
    }
}