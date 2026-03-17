namespace CQMMvc.Models
{
    public class DoctorQueueItem
    {
        public int id { get; set; }
        public int tokenNumber { get; set; }
        public string status { get; set; }
        public string patientName { get; set; }
        public int patientId { get; set; }
        public int appointmentId { get; set; }
    }
}
