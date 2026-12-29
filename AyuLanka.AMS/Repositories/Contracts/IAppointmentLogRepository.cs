using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.Repositories.Contracts
{
    public interface IAppointmentLogRepository
    {
        Task<AppointmentLog> AddAsync(AppointmentLog log);
        Task<IEnumerable<AppointmentLog>> GetForAppointmentAsync(int appointmentScheduleId);
    }
}
