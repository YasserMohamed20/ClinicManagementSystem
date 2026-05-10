using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class Patient: BaseEntity
    {
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public int Age {  get; set; }
        public string Address {  get; set; }
        public string NoteOnPatient {  get; set; }
        public int ClinicId {  get; set; }
        public Clinics Clinic { get; set; }

    }
}
