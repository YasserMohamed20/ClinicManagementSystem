using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Enums
{
    public enum UserRole
    {
        [EnumMember(Value = "Admin")]
        Admin,
        [EnumMember(Value = "Doctor")]
        Doctor,
        [EnumMember(Value = "Nurse")] 
        Nurse
    }
}
