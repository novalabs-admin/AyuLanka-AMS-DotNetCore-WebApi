using AyuLanka.AMS.AMSWeb.Models.RequestModels;
using AyuLanka.AMS.BusinessSevices.Contracts;
using AyuLanka.AMS.DataModels;
using Microsoft.AspNetCore.Mvc;

namespace AyuLanka.AMS.AMSWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TreatmentTypeController : ControllerBase
    {
        private readonly ITreatmentTypeService _treatmentTypeService;

        public TreatmentTypeController(ITreatmentTypeService treatmentTypeService)
        {
            _treatmentTypeService = treatmentTypeService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TreatmentType>>> GetAllTreatmentTypesAsync()
        {
            var treatmentTypes = await _treatmentTypeService.GetAllTreatmentTypesAsync();
            return Ok(treatmentTypes);
        }

        // Every treatment type including inactive ones (GET api/treatmenttype above lists active ones only)
        [HttpGet("all")]
        public async Task<ActionResult<IEnumerable<TreatmentType>>> GetAllIncludingInactiveAsync()
        {
            return Ok(await _treatmentTypeService.GetAllIncludingInactiveAsync());
        }

        [HttpPost]
        public async Task<ActionResult<TreatmentType>> CreateTreatmentTypeAsync(TreatmentTypeRequestModel request)
        {
            try
            {
                var created = await _treatmentTypeService.CreateTreatmentTypeAsync(request);
                return Created($"api/treatmenttype/{created.Id}", created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message, field = "treatmentShortCode" });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TreatmentType>> UpdateTreatmentTypeAsync(int id, TreatmentTypeRequestModel request)
        {
            try
            {
                var updated = await _treatmentTypeService.UpdateTreatmentTypeAsync(id, request);
                return updated == null ? NotFound() : Ok(updated);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message, field = "treatmentShortCode" });
            }
        }

        [HttpGet("location/{locationId}")]
        public async Task<ActionResult<IEnumerable<TreatmentType>>> GetAllTreatmentTypesByLocationAsync(int locationId)
        {
            var treatmentTypes = await _treatmentTypeService.GetAllTreatmentTypesByLocationAsync(locationId);
            return Ok(treatmentTypes);
        }
    }
}
