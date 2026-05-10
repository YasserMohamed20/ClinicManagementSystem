using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class Invoice: BaseEntity
    {
       
        public string InvoiceNumber { get; set; }
        public decimal AmountOfPrice { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int appointmentId { get; set; }
        public Appointment Appointment { get; set; }
     
        
    }
}
