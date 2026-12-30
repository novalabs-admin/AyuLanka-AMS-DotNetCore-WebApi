namespace AyuLanka.AMS.AMSWeb.Models.RequestModels
{
    public class RescheduleAppointmentRequestModel
    {
        public DateTime ScheduleDate { get; set; }
        public TimeSpan FromTime { get; set; }
        public TimeSpan ToTime { get; set; }
        public int TokenNo { get; set; }
        public int ContactReasonId { get; set; }
        public string? Remark { get; set; }
        public int PerformedBy { get; set; }
    }
}
