using AyuLanka.AMS.AMSWeb.Models.RequestModels;
using AyuLanka.AMS.AMSWeb.Models.ResponseModels;
using AyuLanka.AMS.DataModels;

namespace AyuLanka.AMS.BusinessSevices.Contracts
{
    public interface IAppointmentScheduleService
    {
        Task<IEnumerable<AppointmentSchedule>> GetAllAppointmentSchedulesAsync(int? companyId = null);
        Task<AppointmentSchedule> GetAppointmentScheduleByIdAsync(int id);
        Task<IEnumerable<AppointmentSchedule>> GetAppointmentScheduleByDateAsync(DateTime date, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetPrimeCareAppointmentScheduleByDateAsync(DateTime date, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetTokensByDateAsync(DateTime date, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetTokensByDateAndCompanyCodeAsync(DateTime date, string? companyCode = null);
        Task<IEnumerable<AppointmentSchedule?>> GetIssuedTokensByDateAsync(int? companyId = null);
        Task<IEnumerable<AppointmentSchedule>> GetDeletedAppoitmentByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule>> GetAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetAllAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<DashboardDateChartDto?>> GetAllDashboardChartsDatabyDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<DashboardSummaryDto>> GetDashboardSummaryByDateRangeAsync(DateTime startDate, DateTime endDate, string category);
        Task<IEnumerable<DashboardDetailsDto>> GetDashboardDetailsByDateAsync(DateTime date, string category, string type);
        Task<IEnumerable<AppointmentSchedule?>> GetPrimeCareAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetCompletedPreScheduledAppointmentAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule?>> GetAllPreScheduledAppointmentAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<AppointmentSchedule> AddAppointmentScheduleAsync(AppointmentScheduleRequestModel appointmentScheduleRequestModel);
        Task<AppointmentSchedule> UpdateAppointmentScheduleAsync(AppointmentSchedule appointmentScheduleRequestModel);
        Task DeleteAppointmentScheduleAsync(int id, int deletedByUserId, string remark, int contactReasonId);
        Task<IEnumerable<object>> SearchPatientsAsync(string keyword, string? companyCode = null);
        Task<IEnumerable<AppointmentSchedule?>> GetCustomerDetailsByIdAsync(int customerId);
        Task<object> CreateCustomerAsync(CreateCustomerRequest request);
        Task<List<EmployeeForAppointmentDto>> GetEmployeesByAppointmentIdsAsync(List<int> appointmentIds);
        Task<IEnumerable<AppointmentSchedule>> GetByDoctorSessionIdAsync(int sessionId, int? companyId = null);
        Task<IEnumerable<AppointmentSchedule>> GetDoctorChannelingAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<DailyPatientCountDto>> GetDailyPatientCountsAsync(DateTime startDate, DateTime endDate, string companyCode);
        Task<IEnumerable<AppointmentReportDto>> GetAppointmentReportAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<IEnumerable<AppointmentReportDto>> GetUnlinkedAppointmentsAsync(DateTime startDate, DateTime endDate, int? companyId = null);
        Task<AppointmentSchedule> RescheduleAppointmentAsync(int id, RescheduleAppointmentRequestModel request);
        Task<IEnumerable<AppointmentLog>> GetAppointmentLogsAsync(int id);
        Task<IEnumerable<AppointmentLog>> GetAppointmentLogsByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null);
    }
}