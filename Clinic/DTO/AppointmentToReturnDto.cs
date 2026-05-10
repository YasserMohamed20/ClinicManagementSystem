
using Clinic.Core.Entities;
using Clinic.Core.Enums;

namespace Clinic.DTO
{
    public class AppointmentToReturnDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Active;
        public VisitType VisitType { get; set; }
        public Guid CreatedByUserId { get; set; }
        public string User { get; set; }
        public int PatientId { get; set; }
        public string Patient { get; set; }
        

    }
}
