using CivicOS.WinForms.LocalData;
using CivicOS.WinForms.Models;
using Microsoft.EntityFrameworkCore;

namespace CivicOS.WinForms.Services
{
    public class SyncService
    {
        private readonly ApiService _apiService;

        public SyncService(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task SaveIncidentsLocallyAsync(List<IncidentResponse> incidents)
        {
            using var db = new LocalDbContext();
            await db.Database.EnsureCreatedAsync();

            foreach (var incident in incidents)
            {
                var existing = await db.Incidents
                    .FirstOrDefaultAsync(i => i.RemoteId == incident.Id.ToString());

                if (existing == null)
                {
                    db.Incidents.Add(new LocalIncident
                    {
                        RemoteId = incident.Id.ToString(),
                        Title = incident.Title,
                        Description = incident.Description,
                        Category = incident.Category,
                        Severity = incident.Severity,
                        Status = incident.Status,
                        LocationText = incident.LocationText,
                        UrgencyLevel = incident.UrgencyLevel,
                        EscalationScore = incident.EscalationScore,
                        ReportedBy = incident.ReportedBy,
                        AssignedTo = incident.AssignedTo ?? string.Empty,
                        ReportedAt = incident.ReportedAt,
                        UpdatedAt = incident.UpdatedAt
                    });
                }
                else if (!existing.HasPendingSync)
                {
                    existing.Status = incident.Status;
                    existing.UrgencyLevel = incident.UrgencyLevel;
                    existing.EscalationScore = incident.EscalationScore;
                    existing.AssignedTo = incident.AssignedTo ?? string.Empty;
                    existing.UpdatedAt = incident.UpdatedAt;
                }
            }

            await db.SaveChangesAsync();
        }

        public async Task<List<LocalIncident>> GetLocalIncidentsAsync()
        {
            using var db = new LocalDbContext();
            await db.Database.EnsureCreatedAsync();
            return await db.Incidents.ToListAsync();
        }

        public async Task QueueOfflineUpdateAsync(int localId, string newStatus, string note)
        {
            using var db = new LocalDbContext();
            var incident = await db.Incidents.FindAsync(localId);
            if (incident == null) return;

            incident.HasPendingSync = true;
            incident.PendingStatus = newStatus;
            incident.PendingNote = note;
            incident.Status = newStatus;
            await db.SaveChangesAsync();
        }

        public async Task<SyncResult> SyncPendingChangesAsync()
        {
            var result = new SyncResult();
            using var db = new LocalDbContext();
            await db.Database.EnsureCreatedAsync();

            var pending = await db.Incidents
                .Where(i => i.HasPendingSync)
                .ToListAsync();

            foreach (var incident in pending)
            {
                var success = await _apiService.UpdateStatusAsync(
                    incident.RemoteId,
                    incident.PendingStatus,
                    incident.PendingNote);

                if (success)
                {
                    incident.HasPendingSync = false;
                    incident.PendingStatus = string.Empty;
                    incident.PendingNote = string.Empty;
                    result.Synced++;
                }
                else
                {
                    result.Failed++;
                }
            }

            await db.SaveChangesAsync();
            return result;
        }
    }

    public class SyncResult
    {
        public int Synced { get; set; }
        public int Failed { get; set; }
    }
}