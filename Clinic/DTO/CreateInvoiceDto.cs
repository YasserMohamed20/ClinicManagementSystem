using Clinic.Core.Entities;

namespace Clinic.DTO
{
    public class CreateInvoiceDto
    {
      //  public string InvoiceNumber { get; set; }
        public decimal AmountOfPrice { get; set; }
        public int AppointmentId { get; set; }
      //  public DateTime CreatedAt { get; set; } = DateTime.Now;
      //  public string Appointment { get; set; }
    }
}
