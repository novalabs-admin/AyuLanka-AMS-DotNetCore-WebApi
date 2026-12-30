using AyuLanka.AMS.BusinessSevices.Contracts;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;

namespace AyuLanka.AMS.BusinessSevices
{
    public class AppointmentLogService : IAppointmentLogService
    {
        private readonly IAppointmentLogRepository _appointmentLogRepository;

        public AppointmentLogService(IAppointmentLogRepository appointmentLogRepository)
        {
            _appointmentLogRepository = appointmentLogRepository;
        }

        public async Task LogAsync(int appointmentScheduleId, string actionType, int performedBy, int? contactReasonId = null,
            string? remark = null, int? relatedAppointmentScheduleId = null, int? relatedTokenNo = null,
            DateTime? relatedScheduleDate = null)
        {
            await _appointmentLogRepository.AddAsync(new AppointmentLog
            {
                AppointmentScheduleId = appointmentScheduleId,
                ActionType = actionType,
                ContactReasonId = contactReasonId,
                Remark = remark,
                RelatedAppointmentScheduleId = relatedAppointmentScheduleId,
                RelatedTokenNo = relatedTokenNo,
                RelatedScheduleDate = relatedScheduleDate,
                PerformedBy = performedBy,
                PerformedDate = DateTime.Now,
            });
        }

        public async Task<IEnumerable<AppointmentLog>> GetForAppointmentAsync(int appointmentScheduleId)
        {
            return await _appointmentLogRepository.GetForAppointmentAsync(appointmentScheduleId);
        }

        public async Task<IEnumerable<AppointmentLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            return await _appointmentLogRepository.GetByDateRangeAsync(startDate, endDate, companyId);
        }
    }
}
