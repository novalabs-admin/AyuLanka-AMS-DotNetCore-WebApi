using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.Repositories.Contracts
{
    public interface IAppointmentContactReasonRepository
    {
        Task<IEnumerable<AppointmentContactReason>> GetAllActiveAsync();
    }
}
