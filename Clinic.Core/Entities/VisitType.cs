using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public enum VisitType
    {
        [EnumMember(Value = "NewVisit")]
         NewVisit, // كشف جديد
        [EnumMember(Value = "Consultation")]
        Consultation // استشاره

    }
}
