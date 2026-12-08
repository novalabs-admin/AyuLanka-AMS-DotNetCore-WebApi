using AyuLanka.AMS.AMSWeb.Models.RequestModels;
using AyuLanka.AMS.BusinessSevices.Contracts;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;

namespace AyuLanka.AMS.BusinessSevices
{
    public class TreatmentTypeService : ITreatmentTypeService
    {
        private readonly ITreatmentTypeRepository _treatmentTypeRepository;

        public TreatmentTypeService(ITreatmentTypeRepository treatmentTypeRepository)
        {
            _treatmentTypeRepository = treatmentTypeRepository;
        }

        public async Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesAsync()
        {
            return await _treatmentTypeRepository.GetAllTreatmentTypesAsync();
        }

        public async Task<IEnumerable<TreatmentType>> GetAllIncludingInactiveAsync()
        {
            return await _treatmentTypeRepository.GetAllIncludingInactiveAsync();
        }

        public async Task<TreatmentType> CreateTreatmentTypeAsync(TreatmentTypeRequestModel request)
        {
            var shortCode = NormalizeShortCode(request.TreatmentShortCode);
            await EnsureShortCodeIsFreeAsync(shortCode, null);

            var treatmentType = new TreatmentType();
            Apply(treatmentType, request, shortCode);
            return await _treatmentTypeRepository.AddTreatmentTypeAsync(treatmentType);
        }

        public async Task<TreatmentType?> UpdateTreatmentTypeAsync(int id, TreatmentTypeRequestModel request)
        {
            var treatmentType = await _treatmentTypeRepository.GetTreatmentTypeByIdAsync(id);
            if (treatmentType == null) return null;

            // Only a changed code is checked, so an old row that already shares a code can still be edited
            var shortCode = NormalizeShortCode(request.TreatmentShortCode);
            if (!string.Equals(shortCode, treatmentType.TreatmentShortCode, StringComparison.OrdinalIgnoreCase))
                await EnsureShortCodeIsFreeAsync(shortCode, id);

            Apply(treatmentType, request, shortCode);
            return await _treatmentTypeRepository.UpdateTreatmentTypeAsync(treatmentType);
        }

        private static string? NormalizeShortCode(string? shortCode) =>
            string.IsNullOrWhiteSpace(shortCode) ? null : shortCode.Trim();

        private async Task EnsureShortCodeIsFreeAsync(string? shortCode, int? excludeId)
        {
            if (shortCode != null && await _treatmentTypeRepository.ShortCodeExistsAsync(shortCode, excludeId))
                throw new InvalidOperationException($"Treatment short code '{shortCode}' is already used by another treatment type.");
        }

        private static void Apply(TreatmentType treatmentType, TreatmentTypeRequestModel request, string? shortCode)
        {
            treatmentType.Name = request.Name.Trim();
            treatmentType.DurationHours = request.DurationHours;
            treatmentType.DurationMinutes = request.DurationMinutes;
            treatmentType.IsActive = request.IsActive;
            treatmentType.TreatmentShortCode = shortCode;
            treatmentType.UnitPrice = request.UnitPrice;
        }

        public async Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesByLocationAsync(int locationId)
        {
            return await _treatmentTypeRepository.GetAllTreatmentTypesByLocationAsync(locationId);
        }
    }
}
