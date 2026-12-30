using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace AyuLanka.AMS.DataModels
{
    public class AppointmentLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AppointmentScheduleId { get; set; }

        // Only populated when the repository Includes it (for "Rescheduled" entries, to read the
        // original token/date back even after that row is soft-deleted); hidden from the API
        // response itself in favor of the two slim fields below.
        [ForeignKey(nameof(AppointmentScheduleId))]
        [JsonIgnore]
        public AppointmentSchedule AppointmentSchedule { get; set; }

        [NotMapped]
        public int? FromTokenNo => AppointmentSchedule?.TokenNo;

        [NotMapped]
        public DateTime? FromScheduleDate => AppointmentSchedule?.ScheduleDate;

        // For the cross-appointment date-range log report, where the appointment isn't otherwise in context.
        [NotMapped]
        public string? FromCustomerName => AppointmentSchedule?.CustomerName;

        // "Created" | "Updated" | "ContactAttempt" | "TokenIssued" | "Rescheduled" | "Deleted" | "EmployeeAssigned" | "EmployeeDetached"
        // | "SecondaryEmployeeAssigned" | "ActualTimeRecorded" | "SecondaryActualTimeRecorded" | "RoomChanged"
        [Required]
        [MaxLength(30)]
        public string ActionType { get; set; }

        public int? ContactReasonId { get; set; }

        [ForeignKey(nameof(ContactReasonId))]
        public AppointmentContactReason? ContactReason { get; set; }

        public string? Remark { get; set; }

        // Only set for ActionType == "Rescheduled": the new appointment this one became, snapshotted so the
        // timeline still reads correctly even if that row (or this one) is later soft-deleted.
        public int? RelatedAppointmentScheduleId { get; set; }
        public int? RelatedTokenNo { get; set; }
        public DateTime? RelatedScheduleDate { get; set; }

        [Required]
        public int PerformedBy { get; set; }

        [ForeignKey(nameof(PerformedBy))]
        public Employee PerformedByEmployee { get; set; }

        [Required]
        public DateTime PerformedDate { get; set; }
    }
}
