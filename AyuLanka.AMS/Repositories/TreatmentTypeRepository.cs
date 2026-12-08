using AyuLanka.AMS.Data;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace AyuLanka.AMS.Repositories
{
    public class TreatmentTypeRepository : ITreatmentTypeRepository
    {
        private readonly ApplicationDbContext _context;

        public TreatmentTypeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesAsync()
        {
            return await _context.TreatmentTypes.Where(a => a.IsActive).ToListAsync();
        }

        // Unlike GetAllTreatmentTypesAsync (active only, used by the schedulers) this includes inactive ones, for the admin screen
        public async Task<IEnumerable<TreatmentType>> GetAllIncludingInactiveAsync()
        {
            return await _context.TreatmentTypes.AsNoTracking().OrderBy(t => t.Name).ToListAsync();
        }

        public async Task<TreatmentType?> GetTreatmentTypeByIdAsync(int id)
        {
            return await _context.TreatmentTypes.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<TreatmentType> AddTreatmentTypeAsync(TreatmentType treatmentType)
        {
            _context.TreatmentTypes.Add(treatmentType);
            await _context.SaveChangesAsync();
            return treatmentType;
        }

        public async Task<TreatmentType> UpdateTreatmentTypeAsync(TreatmentType treatmentType)
        {
            await _context.SaveChangesAsync(); // the entity came from GetTreatmentTypeByIdAsync, so it is tracked
            return treatmentType;
        }

        public async Task<bool> ShortCodeExistsAsync(string shortCode, int? excludeId = null)
        {
            var code = shortCode.ToLower();
            return await _context.TreatmentTypes.AnyAsync(t =>
                t.TreatmentShortCode != null &&
                t.TreatmentShortCode.ToLower() == code &&
                (excludeId == null || t.Id != excludeId));
        }

        public async Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesByLocationAsync(int locationId)
        {
            // Query the join table and then select only the TreatmentTypes
            var treatmentTypes = await _context.TreatmentLocations
                .Where(tl => tl.LocationId == locationId && tl.TreatmentType.IsActive)  // Filter by LocationId
                .Select(tl => tl.TreatmentType)            // Project only the TreatmentType
                .Distinct()                                // Ensure there are no duplicates
                .ToListAsync();

            return treatmentTypes;
        }
    }
}
