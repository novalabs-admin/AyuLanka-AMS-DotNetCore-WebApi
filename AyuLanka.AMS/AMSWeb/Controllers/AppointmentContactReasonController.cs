using AyuLanka.AMS.BusinessSevices.Contracts;
using AyuLanka.AMS.DataModels;
using Microsoft.AspNetCore.Mvc;

namespace AyuLanka.AMS.AMSWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentContactReasonController : ControllerBase
    {
        private readonly IAppointmentContactReasonService _appointmentContactReasonService;

        public AppointmentContactReasonController(IAppointmentContactReasonService appointmentContactReasonService)
        {
            _appointmentContactReasonService = appointmentContactReasonService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentContactReason>>> GetAllAsync()
        {
            return Ok(await _appointmentContactReasonService.GetAllActiveAsync());
        }
    }
}
