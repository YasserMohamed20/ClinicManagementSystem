namespace Clinic.DTO
{
    public class CreateScheduleDto
    {
        public int ClinicId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int SlotDurationInMinutes { get; set; }
        public bool IsActive { get; set; }= true;
    }
}
