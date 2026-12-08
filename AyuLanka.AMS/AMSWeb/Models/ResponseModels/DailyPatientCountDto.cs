namespace AyuLanka.AMS.AMSWeb.Models.ResponseModels
{
    // Patients with an issued token on one date. A patient in both Prime Care and Elite Care on the same day is
    // counted in each of those, but only once in TotalPatients.
    public class DailyPatientCountDto
    {
        public DateTime Date { get; set; }
        public int TotalPatients { get; set; }
        public int PrimeCarePatients { get; set; }
        public int EliteCarePatients { get; set; }
    }
}
