using AyuLanka.AMS.AMSWeb.Models.ResponseModels;
using AyuLanka.AMS.Data;
using AyuLanka.AMS.DataModels;
using AyuLanka.AMS.Repositories.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AyuLanka.AMS.Repositories
{
    public class AppointmentScheduleRepository : IAppointmentScheduleRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentScheduleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // One flat mapping for the slim report rows, shared by the Appointment Report and the Missing Next Visit report.
        // Treatment names are attached afterwards by AttachTreatmentTypesAsync (see there for why).
        private static readonly Expression<Func<AppointmentSchedule, AppointmentReportDto>> ReportProjection = a => new AppointmentReportDto
        {
            Id = a.Id,
            TokenNo = a.TokenNo,
            ChitNo = a.ChitNo,
            CustomerId = a.CustomerId,
            CustomerName = a.CustomerName,
            ContactNo = a.ContactNo,
            EmployeeName = a.Employee != null ? a.Employee.CallingName : null,
            SecondaryEmployeeName = a.SecondaryEmployee != null ? a.SecondaryEmployee.CallingName : null,
            LocationName = a.Location != null ? a.Location.Name : null,
            ScheduleDate = a.ScheduleDate,
            FromTime = a.FromTime,
            ToTime = a.ToTime,
            ActualFromTime = a.ActualFromTime,
            ActualToTime = a.ActualToTime,
            Remarks = a.Remarks,
            TokenIssueTime = a.TokenIssueTime,
            EnteredByName = a.EnteredByEmployee != null ? a.EnteredByEmployee.CallingName : null,
            EnteredDate = a.EnteredDate
        };

        public async Task<IEnumerable<AppointmentSchedule>> GetAllAppointmentSchedulesAsync(int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.Employee.EmployeeNumber).ToListAsync();
        }

        public async Task<AppointmentSchedule?> GetAppointmentScheduleByIdAsync(int id)
        {
            return await _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.AppointmentTreatments) // Include related AppointmentTreatments
                            .ThenInclude(at => at.TreatmentType) // Include TreatmentLocation within AppointmentTreatments
                        .Include(a => a.Employee) // Include Employee
                        .OrderBy(a => a.Employee.EmployeeNumber)
                        .Where(a => a.Id == id)
                        .Where(a => a.IsDeleted != true)
                        .FirstOrDefaultAsync();
        }
        
        public async Task<IEnumerable<AppointmentSchedule?>> GetAppointmentScheduleByDateAsync(DateTime date, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= date.Date && a.ScheduleDate < date.Date.AddDays(1))
                        .Where(a => a.IsDeleted != true)
                        .Where(a => a.Location != null && a.Location.LocationTypeId == 2)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetPrimeCareAppointmentScheduleByDateAsync(DateTime date, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= date.Date && a.ScheduleDate < date.Date.AddDays(1))
                        .Where(a => a.IsDeleted != true)
                        .Where(a => a.Location != null && a.Location.LocationTypeId == 1)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetTokensByDateAsync(DateTime date, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Include(a => a.ChildAppointments.Where(c => c.IsDeleted != true))
                        .Where(a => a.ScheduleDate >= date.Date && a.ScheduleDate < date.Date.AddDays(1))
                        .Where(a => a.TokenNo != null)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetTokensByDateAndCompanyCodeAsync(DateTime date, string? companyCode = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Include(a => a.ChildAppointments.Where(c => c.IsDeleted != true))
                        .Include(a => a.Company)
                        .Where(a => a.ScheduleDate >= date.Date && a.ScheduleDate < date.Date.AddDays(1))
                        .Where(a => a.TokenNo != null)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (!string.IsNullOrWhiteSpace(companyCode))
                query = query.Where(a => a.Company != null && a.Company.CompanyCode == companyCode);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetIssuedTokensByDateAsync(int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= DateTime.Now.Date && a.ScheduleDate < DateTime.Now.Date.AddDays(1))
                        .Where(a => a.TokenNo != null)
                        .Where(a => a.ChitNo != null)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetDeletedAppoitmentByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.DeletedByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.IsDeleted == true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.IsDeleted != true)
                        .Where(a => a.Location != null && a.Location.LocationTypeId == 2)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetAllAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.ChildAppointments.Where(c => c.IsDeleted != true))
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Include(a => a.SecondaryEmployee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.IsDeleted != true)
                        .Where(a => a.Location != null)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<DashboardDateChartDto>>GetAllDashboardChartsDatabyDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var appointments = await _context.AppointmentSchedules
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Where(a =>
                    a.ScheduleDate.Date >= startDate &&
                    a.ScheduleDate.Date <= endDate &&
                    a.CustomerId != null 
                    //&& a.ChitNo != null
                    //&& a.IsDeleted != true
                    )
                .ToListAsync();

            // First visit per customer
            var firstVisit = appointments
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            // First OPD date per customer
            var firstOpd = appointments
                .Where(a => a.AppointmentTreatments.All(t =>
                    t.TreatmentType.TreatmentShortCode.StartsWith("P")))
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            // First Wellness date per customer
            var firstWellness = appointments
                .Where(a => a.AppointmentTreatments.Any(t =>
                    t.TreatmentType.TreatmentShortCode.StartsWith("E")))
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            var result = appointments
                .GroupBy(a => a.ScheduleDate.Date)
                .Select(g =>
                {
                    var opd = g.Where(a =>
                        a.AppointmentTreatments.All(t => t.TreatmentType.TreatmentShortCode.StartsWith("P")));

                    var wellness = g.Where(a =>
                        a.AppointmentTreatments.All(t => t.TreatmentType.TreatmentShortCode.StartsWith("E")));

                    var opdWellness = g.Where(a =>
                        a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("P")) &&
                        a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("E")));


                    // OPD → Wellness conversions on THIS DATE
                    var convertedCount = firstWellness
                        .Where(x =>
                            x.Value == g.Key &&              // conversion date
                            firstOpd.ContainsKey(x.Key) &&
                            firstOpd[x.Key] < x.Value)       // OPD before wellness
                        .Select(x => x.Key)
                        .Distinct()
                        .Count();

                    return new DashboardDateChartDto
                    {
                        Date = g.Key,
                        OpdNew = opd.Count(a => firstVisit[a.CustomerId] == g.Key),
                        OpdRepeat = opd.Count(a => firstVisit[a.CustomerId] < g.Key),

                        WellnessNew = wellness.Count(a => firstVisit[a.CustomerId] == g.Key),
                        WellnessRepeat = wellness.Count(a => firstVisit[a.CustomerId] < g.Key),

                        OpdWellnessNew = opdWellness.Count(a => firstVisit[a.CustomerId] == g.Key),
                        OpdWellnessRepeat = opdWellness.Count(a => firstVisit[a.CustomerId] < g.Key),

                        OpdToWellnessConverted = convertedCount
                    };

                })
                .OrderBy(x => x.Date)
                .ToList();

            return result;
        }

        public async Task<IEnumerable<DashboardSummaryDto>> GetDashboardSummaryByDateRangeAsync(DateTime startDate, DateTime endDate, string category)
        {
            var appointments = await _context.AppointmentSchedules
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Where(a => a.ScheduleDate.Date >= startDate &&
                            a.ScheduleDate.Date <= endDate &&
                            a.CustomerId != null
                            //&& a.ChitNo != null
                            //&& a.IsDeleted != true
                            )
                .ToListAsync();

            var firstVisit = appointments
                .GroupBy(a => a.CustomerId)
                .ToDictionary(g => g.Key, g => g.Min(x => x.ScheduleDate.Date));

            var summary = appointments
                .GroupBy(a => a.ScheduleDate.Date)
                .Select(g =>
                {
                    IEnumerable<AppointmentSchedule> filtered = g;

                    if (category == "OPD")
                    {
                        filtered = g.Where(a => a.AppointmentTreatments.All(
                            t => t.TreatmentType.TreatmentShortCode.StartsWith("P")));
                    }
                    else if (category == "Wellness")
                    {
                        filtered = g.Where(a => a.AppointmentTreatments.All(
                            t => t.TreatmentType.TreatmentShortCode.StartsWith("E")));
                    }
                    else if (category == "OPD + Wellness")
                    {
                        filtered = g.Where(a =>
                            a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("P")) &&
                            a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("E")));
                    }
                    else if (category == "OPD → Wellness")
                    {
                        var firstOpd = appointments
                            .Where(a => a.AppointmentTreatments.All(t =>
                                t.TreatmentType.TreatmentShortCode.StartsWith("P")))
                            .GroupBy(a => a.CustomerId)
                            .ToDictionary(g => g.Key, g => g.Min(x => x.ScheduleDate.Date));

                        var firstWellness = appointments
                            .Where(a => a.AppointmentTreatments.Any(t =>
                                t.TreatmentType.TreatmentShortCode.StartsWith("E")))
                            .GroupBy(a => a.CustomerId)
                            .ToDictionary(g => g.Key, g => g.Min(x => x.ScheduleDate.Date));

                        var convertedCount = firstWellness
                            .Where(x => firstOpd.ContainsKey(x.Key) &&
                                        firstOpd[x.Key] < x.Value &&
                                        x.Value == g.Key)
                            .Count();

                        return new List<DashboardSummaryDto>
                        {
                            new() { Date = g.Key, Type = "Converted", Count = convertedCount }
                        };
                    }

                    return new List<DashboardSummaryDto>
                    {
                        new() { Date = g.Key, Type = "New", Count = filtered.Count(a => firstVisit[a.CustomerId] == g.Key) },
                        new() { Date = g.Key, Type = "Repeat", Count = filtered.Count(a => firstVisit[a.CustomerId] < g.Key) }
                    };
                })
                .SelectMany(x => x)
                .OrderBy(x => x.Date)
                .ToList();

            return summary;
        }


        public async Task<IEnumerable<DashboardDetailsDto>> GetDashboardDetailsByDateAsync(DateTime date, string category, string type)
        {
            var appointments = await _context.AppointmentSchedules
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Include(a => a.Employee)
                .Where(a => a.ScheduleDate.Date == date.Date && a.CustomerId != null
                //&& a.ChitNo != null
                //&& a.IsDeleted != true
                )
                .ToListAsync();

            // First visit per customer
            var firstVisit = appointments
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            // First OPD date per customer
            var firstOpd = appointments
                .Where(a => a.AppointmentTreatments.All(t =>
                    t.TreatmentType.TreatmentShortCode.StartsWith("P")))
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            // First Wellness date per customer
            var firstWellness = appointments
                .Where(a => a.AppointmentTreatments.Any(t =>
                    t.TreatmentType.TreatmentShortCode.StartsWith("E")))
                .GroupBy(a => a.CustomerId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(x => x.ScheduleDate.Date)
                );

            var filtered = appointments.Where(a =>
            {
                switch (category.ToUpper())
                {
                    case "OPD":
                        if (!a.AppointmentTreatments.All(t => t.TreatmentType.TreatmentShortCode.StartsWith("P"))) return false;
                        break;
                    case "WELLNESS":
                        if (!a.AppointmentTreatments.All(t => t.TreatmentType.TreatmentShortCode.StartsWith("E"))) return false;
                        break;
                    case "COMBINED":
                        if (!(a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("P")) &&
                              a.AppointmentTreatments.Any(t => t.TreatmentType.TreatmentShortCode.StartsWith("E"))))
                            return false;
                        break;
                    case "CONVERSION":
                        return firstOpd.ContainsKey(a.CustomerId) &&
                               firstWellness.ContainsKey(a.CustomerId) &&
                               firstWellness[a.CustomerId] == date &&
                               firstOpd[a.CustomerId] < firstWellness[a.CustomerId];
                    default:
                        return false;
                }

                // Filter by type
                if (type == "New")
                    return firstVisit[a.CustomerId] == date;
                if (type == "Repeat")
                    return firstVisit[a.CustomerId] < date;
                if (type == "Converted")
                    return category.ToUpper() == "CONVERSION"; // already filtered above

                return false;
            });

            return filtered.Select(a => new DashboardDetailsDto
            {
                CustomerName = a.CustomerName,
                ContactNo = a.ContactNo,
                Treatments = a.AppointmentTreatments.Select(t => t.TreatmentType.Name).ToList(),
                EmployeeName = a.Employee != null ? a.Employee.Username : "",
            }).ToList();
        }


        public async Task<IEnumerable<AppointmentSchedule>> GetCustomerDetailsByIdAsync(int customerId)
        {
            var results = await _context.AppointmentSchedules
                .Include(a => a.Location)
                .Include(a => a.EnteredByEmployee)
                .Include(a => a.ChildAppointments.Where(c => c.IsDeleted != true))
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Include(a => a.Employee)
                .OrderBy(a => a.ScheduleDate)
                .Where(a => a.IsDeleted != true)
                .Where(p => p.CustomerId == customerId)
                .ToListAsync();

            return results;
        }


        public async Task<IEnumerable<AppointmentSchedule?>> GetPrimeCareAppointmentScheduleByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.ChitNo != null)
                        .Where(a => a.IsDeleted != true)
                        .Where(a => a.Location != null && a.Location.LocationTypeId == 1)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetCompletedPreScheduledAppointmentAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.ActualFromTime != null && a.ActualToTime != null)
                        .Where(a => a.EnteredDate < a.ScheduleDate)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule?>> GetAllPreScheduledAppointmentAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                        .Include(a => a.Location)
                        .Include(a => a.EnteredByEmployee)
                        .Include(a => a.AppointmentTreatments)
                            .ThenInclude(at => at.TreatmentType)
                        .Include(a => a.Employee)
                        .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                        .Where(a => a.EnteredDate < a.ScheduleDate)
                        .Where(a => a.IsDeleted != true)
                        .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<AppointmentSchedule> AddAppointmentScheduleAsync(AppointmentSchedule appointmentSchedule)
        {
            _context.AppointmentSchedules.Add(appointmentSchedule);
            await _context.SaveChangesAsync();
            return appointmentSchedule;
        }

        public async Task<AppointmentSchedule> UpdateAppointmentScheduleAsync(AppointmentSchedule appointmentSchedule)
        {
            _context.Entry(appointmentSchedule).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return appointmentSchedule;
        }

        public async Task DeleteAppointmentScheduleAsync(int id, int deletedByUserId, string remark)
        {
            var appointmentSchedule = await _context.AppointmentSchedules.FindAsync(id);
            if (appointmentSchedule != null)
            {
                appointmentSchedule.Remarks = remark;
                appointmentSchedule.IsDeleted = true;
                appointmentSchedule.DeletedBy = deletedByUserId;
                appointmentSchedule.DeletedDate = DateTime.Now;

                _context.Entry(appointmentSchedule).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetMaxChitNoAsync(DateTime scheduleDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                .Where(a => a.ScheduleDate.Date == scheduleDate.Date);
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.MaxAsync(a => (int?)a.ChitNo) ?? 0;
        }

        public async Task<bool> IsTokenExistsAsync(int tokenNo, DateTime scheduleDate, int companyId, int? doctorSessionId, int? excludeAppointmentId = null)
        {
            var dayStart = scheduleDate.Date;
            var dayEnd = dayStart.AddDays(1);

            return await _context.AppointmentSchedules.AnyAsync(a =>
                a.TokenNo == tokenNo &&
                a.CompanyId == companyId &&
                a.DoctorSessionId == doctorSessionId &&   // normal appointments are null; channeling tokens are per session
                a.IsDeleted != true &&
                a.ScheduleDate >= dayStart && a.ScheduleDate < dayEnd &&
                (excludeAppointmentId == null || a.Id != excludeAppointmentId));
        }

        // The first booking that already has this employee (primary or secondary) during the slot, in any
        // location or company. Compares each side's actual time when set (falling back to the nominal slot),
        // so a clash is caught even when the nominal slots themselves don't overlap.
        public async Task<AppointmentSchedule?> GetEmployeeClashAsync(int employeeId, DateTime scheduleDate, TimeSpan fromTime, TimeSpan toTime, TimeSpan? actualFromTime, TimeSpan? actualToTime, int? excludeId = null)
        {
            var dayStart = scheduleDate.Date;
            var dayEnd = dayStart.AddDays(1);

            var candidates = await _context.AppointmentSchedules
                .Where(a => a.ScheduleDate >= dayStart && a.ScheduleDate < dayEnd && a.IsDeleted != true)
                .Where(a => a.EmployeeId == employeeId || a.SecondaryEmployeeId == employeeId)
                .Where(a => excludeId == null || a.Id != excludeId)
                .Include(a => a.Employee)
                .Include(a => a.SecondaryEmployee)
                .AsNoTracking()
                .ToListAsync();

            var newFrom = actualFromTime ?? fromTime;
            var newTo = actualToTime ?? toTime;
            if (newTo <= newFrom) newTo = newFrom.Add(TimeSpan.FromMinutes(1));

            foreach (var a in candidates)
            {
                var isPrimary = a.EmployeeId == employeeId;
                var existingFrom = (isPrimary ? a.ActualFromTime : a.ActualFromTimeSecond) ?? a.FromTime;
                var existingTo = (isPrimary ? a.ActualToTime : a.ActualToTimeSecond) ?? a.ToTime;
                if (existingTo <= existingFrom) existingTo = existingFrom.Add(TimeSpan.FromMinutes(1));

                if (existingFrom <= newTo && existingTo >= newFrom)
                    return a;
            }

            return null;
        }

        public async Task<AppointmentSchedule?> GetLocationClashAsync(int locationId, DateTime scheduleDate, TimeSpan fromTime, TimeSpan toTime)
        {
            return await BookingsOverlapping(scheduleDate, fromTime, toTime)
                .Include(a => a.Location)
                .Where(a => a.LocationId == locationId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<StaffRoster>> GetApprovedRosterForDayAsync(int employeeId, DateTime date)
        {
            return await _context.StaffRosters
                .Include(r => r.ShiftMaster)
                .Where(r => r.EmployeeId == employeeId && r.DayOffDate.Date == date.Date
                            && r.StaffRosterMaster.IsApproved == true)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<bool> HasLeaveOnDayAsync(int employeeId, DateTime date)
        {
            // leave approval is not used (every row is unapproved), so any leave record counts
            return await _context.StaffLeaves
                .AnyAsync(l => l.EmployeeId == employeeId && l.FromDate.Date <= date.Date && l.ToDate.Date >= date.Date);
        }

        // Live bookings on that day whose booked time overlaps the slot. A booking that only touches it
        // (ends exactly when the slot starts, or starts exactly when it ends) counts as a clash too.
        private IQueryable<AppointmentSchedule> BookingsOverlapping(DateTime scheduleDate, TimeSpan fromTime, TimeSpan toTime)
        {
            var dayStart = scheduleDate.Date;
            var dayEnd = dayStart.AddDays(1);
            // a zero-length booking still needs the employee at its start
            var slotEnd = toTime > fromTime ? toTime : fromTime.Add(TimeSpan.FromMinutes(1));

            return _context.AppointmentSchedules
                .Where(a => a.ScheduleDate >= dayStart && a.ScheduleDate < dayEnd && a.IsDeleted != true)
                .Where(a => a.FromTime <= slotEnd && a.ToTime >= fromTime)
                .OrderBy(a => a.FromTime)
                .AsNoTracking();
        }

        public async Task<List<EmployeeForAppointmentDto>> GetEmployeesByAppointmentIdsAsync(List<int> appointmentIds)
        {
            return await _context.AppointmentSchedules
                .Where(a => appointmentIds.Contains(a.Id))
                .Select(a => new EmployeeForAppointmentDto
                {
                    AppointmentId = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeFullName = a.Employee != null ? a.Employee.FullName : null,
                    EmployeeCallingName = a.Employee != null ? a.Employee.CallingName : null,
                    EmployeeNumber = a.Employee != null ? a.Employee.EmployeeNumber : null,
                })
                .ToListAsync();
        }
                
        public async Task<IEnumerable<AppointmentSchedule>> GetByDoctorSessionIdAsync(int sessionId, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Include(a => a.Employee)
                .Include(a => a.ChildAppointments.Where(c => c.IsDeleted != true))
                .Where(a => a.DoctorSessionId == sessionId)
                .Where(a => a.IsDeleted != true)
                .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        public async Task<IEnumerable<AppointmentSchedule>> GetDoctorChannelingAppointmentsByDateRangeAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var query = _context.AppointmentSchedules
                .Include(a => a.Location)
                .Include(a => a.Employee)
                .Include(a => a.AppointmentTreatments)
                    .ThenInclude(at => at.TreatmentType)
                .Where(a => a.DoctorSessionId != null)
                .Where(a => a.IsDeleted != true)
                .Where(a => a.ScheduleDate >= startDate.Date && a.ScheduleDate < endDate.Date.AddDays(1))
                .AsQueryable();
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);
            return await query.OrderBy(a => a.TokenNo).ToListAsync();
        }

        // Second, flat query for the treatment names of the rows we are returning. Projecting them as a collection
        // makes EF join treatments and ORDER BY every key of every joined table, which is very slow on a large range.
        private async Task AttachTreatmentTypesAsync(List<AppointmentReportDto> rows)
        {
            if (rows.Count == 0) return;

            var ids = rows.Select(r => r.Id).ToList();
            var treatments = await _context.AppoinmentTreatments.AsNoTracking()
                .Where(t => ids.Contains(t.AppoinmentId))
                .Select(t => new { t.AppoinmentId, t.TreatmentType.Name, t.TreatmentType.TreatmentShortCode })
                .ToListAsync();

            var byAppointment = treatments.ToLookup(t => t.AppoinmentId);
            foreach (var row in rows)
            {
                var own = byAppointment[row.Id].ToList();
                row.TreatmentTypes = own.Select(t => t.Name).ToList();
                row.TreatmentShortCodes = own
                    .Select(t => t.TreatmentShortCode?.Trim())
                    .Where(code => !string.IsNullOrEmpty(code))
                    .Select(code => code!)
                    .Distinct()
                    .ToList();
            }
        }

        public async Task<IEnumerable<AppointmentReportDto>> GetAppointmentReportAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var start = startDate.Date;
            var end = endDate.Date.AddDays(1);

            var query = _context.AppointmentSchedules.AsNoTracking()
                .Where(a => a.ScheduleDate >= start && a.ScheduleDate < end)
                .Where(a => a.IsDeleted != true)
                .Where(a => a.Location != null);
            if (companyId.HasValue)
                query = query.Where(a => a.CompanyId == companyId.Value);

            var rows = await query.Select(ReportProjection).ToListAsync();
            await AttachTreatmentTypesAsync(rows);

            // Sorted here, not in SQL: a sort over the joined rows is what made large ranges time out
            return rows
                .OrderBy(r => r.ScheduleDate)
                .ThenBy(r => r.TokenNo == null)   // appointments without a token last
                .ThenBy(r => r.TokenNo)
                .ToList();
        }

        public async Task<IEnumerable<DailyPatientCountDto>> GetDailyPatientCountsAsync(DateTime startDate, DateTime endDate, string companyCode)
        {
            const int primeCare = 1, eliteCare = 2; // Location.LocationTypeId, as the two schedulers use it

            var start = startDate.Date;
            var end = endDate.Date.AddDays(1);

            var issuedVisits = await _context.AppointmentSchedules.AsNoTracking()
                .Where(a => a.ScheduleDate >= start && a.ScheduleDate < end)
                .Where(a => a.IsDeleted != true && a.ChitNo != null)
                .Where(a => a.Company != null && a.Company.CompanyCode == companyCode)
                .Select(a => new
                {
                    a.ScheduleDate,
                    a.CustomerId,
                    a.ContactNo,
                    LocationTypeId = a.Location != null ? a.Location.LocationTypeId : null
                })
                .ToListAsync();

            // Distinct patients per day (CustomerId, or ContactNo for old rows without one), counted in memory
            return issuedVisits
                .GroupBy(v => v.ScheduleDate.Date)
                .OrderBy(day => day.Key)
                .Select(day =>
                {
                    int Patients(int? locationTypeId = null) => day
                        .Where(v => locationTypeId == null || v.LocationTypeId == locationTypeId)
                        .Select(v => v.CustomerId != null ? $"c{v.CustomerId}" : $"p{v.ContactNo}")
                        .Distinct()
                        .Count();

                    return new DailyPatientCountDto
                    {
                        Date = day.Key,
                        TotalPatients = Patients(),
                        PrimeCarePatients = Patients(primeCare),
                        EliteCarePatients = Patients(eliteCare)
                    };
                })
                .ToList();
        }

        public async Task<IEnumerable<AppointmentReportDto>> GetUnlinkedAppointmentsAsync(DateTime startDate, DateTime endDate, int? companyId = null)
        {
            var start = startDate.Date;
            var end = endDate.Date.AddDays(1);

            var issued = _context.AppointmentSchedules.AsNoTracking()
                .Where(a => a.IsDeleted != true && a.ChitNo != null);
            if (companyId.HasValue)
                issued = issued.Where(a => a.CompanyId == companyId.Value);

            // 1) Issued visits in the range with no live linked next appointment
            var candidates = await issued
                .Where(a => a.ScheduleDate >= start && a.ScheduleDate < end &&
                    //!_context.AppointmentSchedules.Any(c => c.ParentAppointmentScheduleId == a.Id && c.IsDeleted != true))
                    !_context.AppointmentSchedules.Any(c => c.ParentAppointmentScheduleId == a.Id))
                .Select(ReportProjection)
                .ToListAsync();

            if (candidates.Count == 0) return candidates;

            // 2) Issued visits from the range start onwards (nothing earlier can be later than a candidate); a candidate
            // is kept only if it is its patient's latest. One flat query with no IN list: passing every candidate's
            // customer id as a list made this step take over a minute on a wide range.
            var visits = await issued
                .Where(b => b.ScheduleDate >= start)
                .Select(b => new { b.Id, b.CustomerId, b.ContactNo, b.ScheduleDate })
                .ToListAsync();

            static string PatientKey(int? customerId, string contactNo) =>
                customerId != null ? $"c{customerId}" : $"p{contactNo}";

            var latestVisitId = visits
                .GroupBy(v => PatientKey(v.CustomerId, v.ContactNo))
                .ToDictionary(g => g.Key, g => g.OrderByDescending(v => v.ScheduleDate).ThenByDescending(v => v.Id).First().Id);

            var result = candidates
                .Where(c => latestVisitId.TryGetValue(PatientKey(c.CustomerId, c.ContactNo), out var id) && id == c.Id)
                .OrderBy(c => c.ScheduleDate).ThenBy(c => c.TokenNo)
                .ToList();

            await AttachTreatmentTypesAsync(result);
            return result;
        }
    }
}
