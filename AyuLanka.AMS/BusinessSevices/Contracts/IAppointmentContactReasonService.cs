using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.BusinessSevices.Contracts
{
    public interface IAppointmentContactReasonService
    {
        Task<IEnumerable<AppointmentContactReason>> GetAllActiveAsync();
    }
}
