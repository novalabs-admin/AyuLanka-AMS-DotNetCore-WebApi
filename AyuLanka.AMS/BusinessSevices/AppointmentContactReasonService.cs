using AyuLanka.AMS.BusinessSevices.Contracts;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;

namespace AyuLanka.AMS.BusinessSevices
{
    public class AppointmentContactReasonService : IAppointmentContactReasonService
    {
        private readonly IAppointmentContactReasonRepository _appointmentContactReasonRepository;

        public AppointmentContactReasonService(IAppointmentContactReasonRepository appointmentContactReasonRepository)
        {
            _appointmentContactReasonRepository = appointmentContactReasonRepository;
        }

        public async Task<IEnumerable<AppointmentContactReason>> GetAllActiveAsync()
        {
            return await _appointmentContactReasonRepository.GetAllActiveAsync();
        }
    }
}
