using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.DTOs.Analytics;
using CivicOS.Core.DTOs.Incident;
using CivicOS.Core.Entities;
using CivicOS.Core.Enums;
using CivicOS.Core.Interfaces;

namespace CivicOS.Services
{
    public class IncidentService : IIncidentService
    {
        private readonly IIncidentRepository _incidentRepository;
        private readonly IUserRepository _userRepository;

        public IncidentService(IIncidentRepository incidentRepository, IUserRepository userRepository)
        {
            _incidentRepository = incidentRepository;
            _userRepository = userRepository;
        }
        public async Task<IncidentDto?> ReportDuplicateAsync(Guid incidentId)
        {
            var incident = await _incidentRepository.GetByIdAsync(incidentId);
            if (incident == null) return null;

            incident.DuplicateCount += 1;
            PriorityEngine.Calculate(incident);
            await _incidentRepository.UpdateAsync(incident);
            return MapToDto(incident);
        }

        public async Task<IEnumerable<IncidentDto>> GetAllIncidentsAsync()
        {
            var incidents = await _incidentRepository.GetAllAsync();
            return incidents.Select(MapToDto);
        }

        public async Task<IEnumerable<IncidentDto>> GetMyIncidentsAsync(Guid userId)
        {
            var incidents = await _incidentRepository.GetByUserIdAsync(userId);
            return incidents.Select(MapToDto);
        }

        public async Task<IncidentDto?> GetIncidentByIdAsync(Guid id)
        {
            var incident = await _incidentRepository.GetByIdAsync(id);
            return incident == null ? null : MapToDto(incident);
        }

        public async Task<IncidentDto> CreateIncidentAsync(CreateIncidentDto dto, Guid reportedById)
        {
            var incident = new Incident
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = Enum.Parse<IncidentCategory>(dto.Category),
                Severity = Enum.Parse<IncidentSeverity>(dto.Severity),
                LocationText = dto.LocationText,
                ImageUrl = dto.ImageUrl,
                ReportedById = reportedById
            };

            PriorityEngine.Calculate(incident);
            await _incidentRepository.CreateAsync(incident);
            return MapToDto(incident);
        }
        public async Task<IEnumerable<IncidentDto>> GetAssignedIncidentsAsync(Guid adminId)
        {
            var all = await _incidentRepository.GetAllAsync();
            return all.Where(i => i.AssignedToId == adminId).Select(MapToDto);
        }

        public async Task<IEnumerable<IncidentCommentDto>> GetCommentsAsync(Guid incidentId)
        {
            var comments = await _incidentRepository.GetCommentsAsync(incidentId);
            return comments.Select(c => new IncidentCommentDto
            {
                Id = c.Id,
                AuthorName = c.AuthorName,
                AuthorRole = c.AuthorRole,
                Message = c.Message,
                CreatedAt = c.CreatedAt
            });
        }

        public async Task<IncidentCommentDto> AddCommentAsync(Guid incidentId, AddCommentDto dto, Guid authorId, string authorName, string authorRole)
        {
            var comment = new IncidentComment
            {
                IncidentId = incidentId,
                AuthorId = authorId,
                AuthorName = authorName,
                AuthorRole = authorRole,
                Message = dto.Message
            };

            await _incidentRepository.AddCommentAsync(comment);

            return new IncidentCommentDto
            {
                Id = comment.Id,
                AuthorName = comment.AuthorName,
                AuthorRole = comment.AuthorRole,
                Message = comment.Message,
                CreatedAt = comment.CreatedAt
            };
        }

        public async Task<IncidentDto?> UpdateStatusAsync(Guid id, UpdateIncidentStatusDto dto, Guid updatedById)
        {
            var incident = await _incidentRepository.GetByIdAsync(id);
            if (incident == null) return null;

            if (!Enum.TryParse<IncidentStatus>(dto.NewStatus, out var newStatus))
                return null;

            var update = new IncidentUpdate
            {
                IncidentId = incident.Id,
                UpdatedById = updatedById,
                OldStatus = incident.Status,
                NewStatus = newStatus,
                Note = dto.Note
            };

            incident.Status = newStatus;

            if (dto.AssignedToId.HasValue)
                incident.AssignedToId = dto.AssignedToId;

            PriorityEngine.Calculate(incident);

            await _incidentRepository.UpdateAsync(incident);
            await _incidentRepository.AddUpdateAsync(update);

            return MapToDto(incident);
        }

        public async Task RecalculateAllScoresAsync()
        {
            var unresolved = await _incidentRepository.GetUnresolvedAsync();
            foreach (var incident in unresolved)
            {
                PriorityEngine.Calculate(incident);
                await _incidentRepository.UpdateAsync(incident);
            }
        }

        public async Task<AnalyticsSummaryDto> GetAnalyticsAsync()
        {
            var all = (await _incidentRepository.GetAllAsync()).ToList();

            var resolved = all.Where(i =>
                i.Status == IncidentStatus.Resolved ||
                i.Status == IncidentStatus.Closed).ToList();

            double avgResolution = 0;
            if (resolved.Any())
            {
                avgResolution = resolved
                    .Average(i => (i.UpdatedAt - i.ReportedAt).TotalHours);
            }

            return new AnalyticsSummaryDto
            {
                TotalIncidents = all.Count,
                ActiveIncidents = all.Count(i =>
                    i.Status != IncidentStatus.Resolved &&
                    i.Status != IncidentStatus.Closed),
                ResolvedToday = all.Count(i =>
                    i.UpdatedAt.Date == DateTime.UtcNow.Date &&
                    (i.Status == IncidentStatus.Resolved || i.Status == IncidentStatus.Closed)),
                CriticalIncidents = all.Count(i => i.Severity == IncidentSeverity.Critical),
                EmergencyUrgency = all.Count(i => i.UrgencyLevel == UrgencyLevel.Emergency),
                AverageResolutionHours = Math.Round(avgResolution, 1),
                ByCategory = all
                    .GroupBy(i => i.Category.ToString())
                    .Select(g => new CategoryCountDto { Category = g.Key, Count = g.Count() })
                    .ToList(),
                BySeverity = all
                    .GroupBy(i => i.Severity.ToString())
                    .Select(g => new SeverityCountDto { Severity = g.Key, Count = g.Count() })
                    .ToList(),
                ByStatus = all
                    .GroupBy(i => i.Status.ToString())
                    .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
                    .ToList()
            };
        }

        private static IncidentDto MapToDto(Incident incident)
        {
            return new IncidentDto
            {
                Id = incident.Id,
                Title = incident.Title,
                Description = incident.Description,
                Category = incident.Category.ToString(),
                Severity = incident.Severity.ToString(),
                Status = incident.Status.ToString(),
                LocationText = incident.LocationText,
                ImageUrl = incident.ImageUrl,
                ReportedAt = incident.ReportedAt,
                UpdatedAt = incident.UpdatedAt,
                EscalationScore = incident.EscalationScore,
                UrgencyLevel = incident.UrgencyLevel.ToString(),
                DuplicateCount = incident.DuplicateCount,
                ReportedBy = incident.ReportedBy?.FullName ?? string.Empty,
                ReportedById = incident.ReportedById,
                AssignedTo = incident.AssignedTo?.FullName,
                AssignedToId = incident.AssignedToId
            };
        }
    }
}