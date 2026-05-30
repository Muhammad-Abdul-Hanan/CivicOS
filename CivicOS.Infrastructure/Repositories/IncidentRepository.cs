using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CivicOS.Core.Entities;
using CivicOS.Core.Enums;
using CivicOS.Core.Interfaces;
using CivicOS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CivicOS.Infrastructure.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly AppDbContext _context;

        public IncidentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Incident>> GetAllAsync()
        {
            return await _context.Incidents
                .Include(i => i.ReportedBy)
                .Include(i => i.AssignedTo)
                .OrderByDescending(i => i.EscalationScore)
                .ToListAsync();
        }

        public async Task<IEnumerable<Incident>> GetByUserIdAsync(Guid userId)
        {
            return await _context.Incidents
                .Include(i => i.ReportedBy)
                .Include(i => i.AssignedTo)
                .Where(i => i.ReportedById == userId)
                .OrderByDescending(i => i.ReportedAt)
                .ToListAsync();
        }

        public async Task<Incident?> GetByIdAsync(Guid id)
        {
            return await _context.Incidents
                .Include(i => i.ReportedBy)
                .Include(i => i.AssignedTo)
                .Include(i => i.Updates)
                    .ThenInclude(u => u.UpdatedBy)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Incident> CreateAsync(Incident incident)
        {
            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();
            return incident;
        }

        public async Task<Incident> UpdateAsync(Incident incident)
        {
            incident.UpdatedAt = DateTime.UtcNow;
            _context.Incidents.Update(incident);
            await _context.SaveChangesAsync();
            return incident;
        }

        public async Task<IEnumerable<Incident>> GetByCategoryAsync(IncidentCategory category)
        {
            return await _context.Incidents
                .Include(i => i.ReportedBy)
                .Where(i => i.Category == category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Incident>> GetByStatusAsync(IncidentStatus status)
        {
            return await _context.Incidents
                .Include(i => i.ReportedBy)
                .Where(i => i.Status == status)
                .ToListAsync();
        }

        public async Task<int> GetActiveCountAsync()
        {
            return await _context.Incidents
                .CountAsync(i => i.Status != IncidentStatus.Resolved
                              && i.Status != IncidentStatus.Closed);
        }

        public async Task<IEnumerable<Incident>> GetUnresolvedAsync()
        {
            return await _context.Incidents
                .Where(i => i.Status != IncidentStatus.Resolved
                         && i.Status != IncidentStatus.Closed)
                .ToListAsync();
        }

        public async Task AddUpdateAsync(IncidentUpdate update)
        {
            _context.IncidentUpdates.Add(update);
            await _context.SaveChangesAsync();
        }
        public async Task AddCommentAsync(IncidentComment comment)
{
    _context.IncidentComments.Add(comment);
    await _context.SaveChangesAsync();
}

public async Task<IEnumerable<IncidentComment>> GetCommentsAsync(Guid incidentId)
{
    return await _context.IncidentComments
        .Where(c => c.IncidentId == incidentId)
        .OrderBy(c => c.CreatedAt)
        .ToListAsync();
}
    }
}