using AyuLanka.AMS.AMSWeb.Models.RequestModels;
using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.BusinessSevices.Contracts
{
    public interface ITreatmentTypeService
    {
        Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesAsync();
        Task<IEnumerable<TreatmentType>> GetAllTreatmentTypesByLocationAsync(int locationId);
        Task<IEnumerable<TreatmentType>> GetAllIncludingInactiveAsync();
        Task<TreatmentType> CreateTreatmentTypeAsync(TreatmentTypeRequestModel request);
        Task<TreatmentType?> UpdateTreatmentTypeAsync(int id, TreatmentTypeRequestModel request);
    }
}
