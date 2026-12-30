using AyuLanka.AMS.Data;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AyuLanka.AMS.Repositories
{
    public class AppointmentLogRepository : IAppointmentLogRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AppointmentLog> AddAsync(AppointmentLog log)
        {
            _context.AppointmentLogs.Add(log);
            await _context.SaveChangesAsync();
            return log;
        }

        // Entries recorded against every appointment in this one's reschedule lineage (predecessors and
        // successors, however many reschedules deep), so the timeline reads as one connected trail no
        // matter which appointment in the chain is being viewed.
        public async Task<IEnumerable<AppointmentLog>> GetForAppointmentAsync(int appointmentScheduleId)
        {
            var chainIds = await GetRescheduleChainIdsAsync(appointmentScheduleId);

            return await _context.AppointmentLogs
                .Where(l => chainIds.Contains(l.AppointmentScheduleId))
                .Include(l => l.PerformedByEmployee)
                .Include(l => l.ContactReason)
                .Include(l => l.AppointmentSchedule) // for FromTokenNo/FromScheduleDate on "Rescheduled" entries
                .OrderBy(l => l.PerformedDate)
                .AsNoTracking()
                .ToListAsync();
        }

        // For the date-range log report: every log entry in range, optionally scoped to a company via
        // its appointment (AppointmentLog itself carries no CompanyId).
        public async Task<IEnumerable<AppointmentLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentLogs
                        .Include(l => l.PerformedByEmployee)
                        .Include(l => l.ContactReason)
                        .Include(l => l.AppointmentSchedule)
                        .Where(l => l.PerformedDate >= startDate.Date && l.PerformedDate < endDate.Date.AddDays(1))
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(l => l.AppointmentSchedule != null && l.AppointmentSchedule.CompanyId == companyId.Value);
            return await query
                        .OrderBy(l => l.PerformedDate)
                        .AsNoTracking()
                        .ToListAsync();
        }

        // Walks RescheduledFromAppointmentScheduleId both backward (this appointment's own predecessors)
        // and forward (any appointment naming one of these as its predecessor), breadth-first, until no
        // further links turn up. Includes soft-deleted rows, since a rescheduled-away appointment is one.
        private async Task<HashSet<int>> GetRescheduleChainIdsAsync(int appointmentScheduleId)
        {
            var ids = new HashSet<int> { appointmentScheduleId };
            var frontier = new List<int> { appointmentScheduleId };

            while (frontier.Count > 0)
            {
                var links = await _context.AppointmentSchedules
                    .Where(a => frontier.Contains(a.Id) ||
                        (a.RescheduledFromAppointmentScheduleId != null && frontier.Contains(a.RescheduledFromAppointmentScheduleId.Value)))
                    .Select(a => new { a.Id, a.RescheduledFromAppointmentScheduleId })
                    .AsNoTracking()
                    .ToListAsync();

                var discovered = new List<int>();
                foreach (var link in links)
                {
                    if (ids.Add(link.Id)) discovered.Add(link.Id);
                    if (link.RescheduledFromAppointmentScheduleId.HasValue && ids.Add(link.RescheduledFromAppointmentScheduleId.Value))
                        discovered.Add(link.RescheduledFromAppointmentScheduleId.Value);
                }
                frontier = discovered;
            }

            return ids;
        }
    }
}
