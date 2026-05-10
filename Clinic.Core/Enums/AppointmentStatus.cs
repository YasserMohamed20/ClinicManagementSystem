using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Enums
{
    public enum AppointmentStatus
    {
        [EnumMember(Value = "Active")]
        Active,
        [EnumMember(Value = "Canceled")]
        Canceled,
    }
}
