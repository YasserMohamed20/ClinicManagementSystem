using Clinic.Core.Enums;

namespace Clinic.DTO
{
    public class ClinicStaffDto
    {
       public int ClinicId {  get; set; }
       public  string  UserId { get; set; }
       public   UserRole Role { get; set; }
    }
}
