using Clinic.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class Appointment : BaseEntity
    {
        public DateTime CreateAt { get; set; } = DateTime.Now;
        public TimeSpan Time { get; set; } = DateTime.UtcNow.TimeOfDay;

        public AppointmentStatus Status { get; set; }
        public VisitType VisitType { get; set; }
        public int PatientId { get; set; }
        public Patient Patient { get; set; }
        public int ClinicId { get; set; }
        public Clinics Clinics {  get; set; }
    }
}
