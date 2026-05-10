using Clinic.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Specifications
{
    public class AppointmentAndPatientSpecification : BaseSpecification<Appointment>
    {
        public AppointmentAndPatientSpecification(int appointmentId, int clinicId):base(p=>p.Id==appointmentId&&p.ClinicId==clinicId)
        {
            Includes.Add(A => A.Patient);
          //  Includes.Add(B => B.Clinics);

        }
        //public AppointmentAndPatientSpecification(int ClinicId) : base(p => p.ClinicId == ClinicId)
        //{
        //    Includes.Add(A => A.Patient);
        //   // Includes.Add(A => A.Clinics);


        //}
    }
 }