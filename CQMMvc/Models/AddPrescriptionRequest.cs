namespace CQMMvc.Models
{
    public class AddPrescriptionRequest
    {
        public List<PrescriptionMedicine> Medicines { get; set; }

        public string Notes { get; set; }   
    }
}
