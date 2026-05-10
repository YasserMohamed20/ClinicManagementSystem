using Clinic.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Specifications
{
    public class ScheduleCLinicDoctorWithSpecification :BaseSpecification<DoctorSchedule>
    {
        public ScheduleCLinicDoctorWithSpecification()
        {
            Includes.Add(p => p.Clinic);
            Includes.Add(p => p.Doctor);
        }
    }
}
