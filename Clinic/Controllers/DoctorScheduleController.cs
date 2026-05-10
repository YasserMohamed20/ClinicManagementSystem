using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.RepositoriesContract;
using Clinic.Core.Specifications;
using Clinic.DTO;
using Clinic.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Security.Claims;

namespace Clinic.Controllers
{
    [Authorize(Roles ="Doctor")]
    public class DoctorScheduleController : ApiBaseController
    {
        private readonly IGenericRepository<ClinicStaff> clinicStaffRepo;
        private readonly IGenericRepository<DoctorSchedule> doctorScheduleRepo;
        private readonly IGenericRepository<Appointment> appointmentRepo;

        public DoctorScheduleController
            (
            IGenericRepository<ClinicStaff> ClinicStaffRepo,
            IGenericRepository<DoctorSchedule> DoctorScheduleRepo,
            IGenericRepository<Appointment> AppointmentRepo
            )
        {
            clinicStaffRepo = ClinicStaffRepo;
            doctorScheduleRepo = DoctorScheduleRepo;
            appointmentRepo = AppointmentRepo;
        }
        // Create Function Get DoctorId
        private string GetDoctorId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        [HttpPost("set-schedule")]
        public async Task<ActionResult> SetSchedule(CreateScheduleDto dto)
        {
            var DectorId = GetDoctorId();
            var staff = await clinicStaffRepo.GetAll();
            var IsAssigned = staff.Any(x => x.UserId == DectorId &&x.ClinicId==dto.ClinicId
            && x.Role ==UserRole.Doctor);
            if(!IsAssigned)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Doctor not assigned to this clinic"));
            //Check overlap
            var Spec = new ScheduleCLinicDoctorWithSpecification();
            var Schedule = await doctorScheduleRepo.GetAllAsync(Spec);
            var cl = clinicStaffRepo.GetAll();

            var overlap = Schedule.Any(
                
                x => x.DoctorId == DectorId && x.ClinicId == dto.ClinicId
                && x.DayOfWeek == dto.DayOfWeek
                && (dto.StartTime<x.EndTime &&dto.EndTime>x.StartTime)
                );
            if(overlap)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Schedule overlaps with existing one"));
            var schedule = new DoctorSchedule
            {
                DoctorId = DectorId,
                ClinicId = dto.ClinicId,
                DayOfWeek = dto.DayOfWeek,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                SlotDurationInMinutes = dto.SlotDurationInMinutes,
           //     IsActive=dto.IsActive

            };
            await doctorScheduleRepo.AddAsync(schedule);
            return Ok(new ApiResponse(200, "Schedule added successfully"));
        }

        [HttpGet("available-slots")]
        public async Task<ActionResult> GetAvailableSlots(int clinicId, DateTime date)
        {
            var doctorId = GetDoctorId();

            var day = date.DayOfWeek;
            var Spec = new ScheduleCLinicDoctorWithSpecification();
            var schedules = await doctorScheduleRepo.GetAllAsync(Spec);
            var schedule = schedules.FirstOrDefault(x =>
                x.DoctorId == doctorId &&
                x.ClinicId == clinicId &&
                x.DayOfWeek == day &&
                x.IsActive
            );

            if (schedule is null)
                return BadRequest(new ApiResponse(statuscode:StatusCodes.Status400BadRequest, "Doctor not available this day"));


            var slots = GenerateSlots(
                schedule.StartTime,
                schedule.EndTime,
                schedule.SlotDurationInMinutes
            );
            var appointments = await appointmentRepo.GetAll();

            var bookedSlots = appointments
                .Where(x =>
                    x.ClinicId == clinicId &&
                    x.CreateAt.Date == date.Date &&
                    x.Status != AppointmentStatus.Canceled)
                .Select(x => x.Time)
                .ToList();

            var available = slots
                .Where(s => !bookedSlots.Contains(s.Start))
                .Select(s => new
                {
                    start = s.Start,
                    end = s.End
                });

            return Ok(available);
        }

        // Generate Slots
        private List<(TimeSpan Start, TimeSpan End)> GenerateSlots(
            TimeSpan start,
            TimeSpan end,
            int duration)
        {
            var slots = new List<(TimeSpan, TimeSpan)>();

            var current = start;

            while (current.Add(TimeSpan.FromMinutes(duration)) <= end)
            {
                var slotEnd = current.Add(TimeSpan.FromMinutes(duration));

                slots.Add((current, slotEnd));

                current = slotEnd;
            }

            return slots;
        }

    }
}
