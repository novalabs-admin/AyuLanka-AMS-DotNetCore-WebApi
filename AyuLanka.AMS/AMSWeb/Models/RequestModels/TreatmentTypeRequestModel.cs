using System.ComponentModel.DataAnnotations;

namespace AyuLanka.AMS.AMSWeb.Models.RequestModels
{
    public class TreatmentTypeRequestModel
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        // Duration is optional; 0 hours and no minutes means "not set"
        [Range(0, 23)]
        public int DurationHours { get; set; }

        [Range(0, 59)]
        public int? DurationMinutes { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(50)]
        public string? TreatmentShortCode { get; set; }

        [Range(0, 9999999.99)]
        public decimal? UnitPrice { get; set; }
    }
}
