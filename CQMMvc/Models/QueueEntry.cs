namespace CQMMvc.Models
{
    public class QueueEntry
    {
        public int Id { get; set; }
        public int TokenNumber { get; set; }

        public string Status { get; set; }

        public int AppointmentId { get; set; }

    }
}
