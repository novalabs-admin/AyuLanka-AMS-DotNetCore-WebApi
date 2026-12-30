using AyuLanka.AMS.Data;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AyuLanka.AMS.Repositories
{
    public class AppointmentContactReasonRepository : IAppointmentContactReasonRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentContactReasonRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AppointmentContactReason>> GetAllActiveAsync()
        {
            return await _context.AppointmentContactReasons
                .Where(r => r.IsActive)
                .OrderBy(r => r.Id)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
