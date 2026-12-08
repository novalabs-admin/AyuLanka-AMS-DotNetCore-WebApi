using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.Repositories.Contracts
{
    public interface ITreatmentTypeRepository
    {
        Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesAsync();
        Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesByLocationAsync(int locationId);
        Task<IEnumerable<TreatmentType>> GetAllIncludingInactiveAsync();
        Task<TreatmentType?> GetTreatmentTypeByIdAsync(int id);
        Task<TreatmentType> AddTreatmentTypeAsync(TreatmentType treatmentType);
        Task<TreatmentType> UpdateTreatmentTypeAsync(TreatmentType treatmentType);
        Task<bool> ShortCodeExistsAsync(string shortCode, int? excludeId = null);
    }
}
