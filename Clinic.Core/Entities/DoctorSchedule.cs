using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class DoctorSchedule :BaseEntity
    {

        public string DoctorId { get; set; }
        public AppUser Doctor { get; set; }   // Navigation

        public int ClinicId { get; set; }
        public Clinics Clinic { get; set; }   // Navigation

        public DayOfWeek DayOfWeek { get; set; }

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public int SlotDurationInMinutes { get; set; }

        public bool IsActive { get; set; } = true;

  
    }
}
