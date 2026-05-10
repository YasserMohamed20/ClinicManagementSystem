using Clinic.Core.Entities;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Clinic.DTO
{
    public class InvoiceToReturnDto
    {
       // public int id {  get; set; }
        public string InvoiceNumber { get; set; }
        public decimal AmountOfPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
      //  public int appointmentId { get; set; }
      //  public string Appointment { get; set; }
        public string PatientName { get; set; }
       public int PatientAge { get;set; }
        public string VisitType { get; set; }
    }
}
