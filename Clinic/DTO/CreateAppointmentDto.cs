using Clinic.Core.Entities;
using Clinic.Core.Enums;

namespace Clinic.DTO
{
    public class CreateAppointmentDto
    {
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Active;
        public VisitType VisitType { get; set; }
        public int patientId
        {
            get; set;


        }
    }
}
