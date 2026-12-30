using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.BusinessSevices.Contracts
{
    public interface IAppointmentLogService
    {
        Task LogAsync(int appointmentScheduleId, string actionType, int performedBy, int? contactReasonId = null,
            string? remark = null, int? relatedAppointmentScheduleId = null, int? relatedTokenNo = null,
            DateTime? relatedScheduleDate = null);

        Task<IEnumerable<AppointmentLog>> GetForAppointmentAsync(int appointmentScheduleId);
        Task<IEnumerable<AppointmentLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
    }
}
