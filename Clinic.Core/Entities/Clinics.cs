using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class Clinics:BaseEntity
    {
        public string Name {  get; set; }
        public string Address {  get; set; }
        public string Phone { get; set; }
    
        

    }
}
