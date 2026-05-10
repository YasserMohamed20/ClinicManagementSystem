using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.RepositoriesContract;
using Clinic.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Clinic.Controllers
{
    [Authorize(Roles = "Doctor")]
    [ApiController]
    [Route("api/doctor")]
    public class DoctorController : ApiBaseController
    {
        private readonly IGenericRepository<ClinicStaff> _clinicStaffRepo;
        private readonly IGenericRepository<Appointment> _appointmentRepo;
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        private readonly IGenericRepository<Notification> _notRepo;

        public DoctorController(
            IGenericRepository<ClinicStaff> clinicStaffRepo,
            IGenericRepository<Appointment> appointmentRepo,
            IGenericRepository<Invoice> invoiceRepo, IGenericRepository<Notification> notRepo)
        {
            _clinicStaffRepo = clinicStaffRepo;
            _appointmentRepo = appointmentRepo;
            _invoiceRepo = invoiceRepo;
            _notRepo = notRepo;
        }

        // 🔁 Switch Clinic
        [HttpPost("switch-clinic")]
        public async Task<ActionResult> SwitchClinic(int clinicId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var staff = await _clinicStaffRepo.GetAll();

            var exists = staff.Any(x =>
                x.UserId == userId &&
                x.ClinicId == clinicId &&
                x.Role == UserRole.Doctor);

            if (!exists)
                return BadRequest(new ApiResponse(statuscode:StatusCodes.Status400BadRequest, "Not assigned to this clinic"));

            return Ok(new
            {
                message = "Switched successfully",
                clinicId
            });
        }

        // 📊 Dashboard
        [HttpGet("dashboard/{clinicId}")]
        public async Task<ActionResult> GetDashboard(int clinicId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var staff = await _clinicStaffRepo.GetAll();

            var isDoctor = staff.Any(x =>
                x.UserId == userId &&
                x.ClinicId == clinicId &&
                x.Role == UserRole.Doctor);

            if (!isDoctor)
                return Unauthorized(new ApiResponse(statuscode:StatusCodes.Status401Unauthorized));

            var appointments = await _appointmentRepo.GetAll();
            var invoices = await _invoiceRepo.GetAll();

            var clinicAppointments = appointments
                .Where(x => x.ClinicId == clinicId)
                .ToList();

            var clinicInvoices = invoices
                .Where(x => clinicAppointments.Select(a => a.Id).Contains(x.appointmentId))
                .ToList();

            var total = clinicAppointments.Count;

            var cancelled = clinicAppointments
                .Count(x => x.Status == AppointmentStatus.Canceled);

            var today = DateTime.UtcNow.Date;
            var startOfWeek = DateTime.UtcNow.AddDays(-7);
            var startOfMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);

            var dailyRevenue = clinicInvoices
                .Where(x => x.CreatedAt.Date == today)
                .Sum(x => x.AmountOfPrice);

            var weeklyRevenue = clinicInvoices
                .Where(x => x.CreatedAt >= startOfWeek)
                .Sum(x => x.AmountOfPrice);

            var monthlyRevenue = clinicInvoices
                .Where(x => x.CreatedAt >= startOfMonth)
                .Sum(x => x.AmountOfPrice);

            return Ok(new
            {
                totalAppointments = total,
                cancelledAppointments = cancelled,
                dailyRevenue,
                weeklyRevenue,
                monthlyRevenue
            });
        }
        [HttpPut("mark-as-read/{id}")]
        public async Task<ActionResult> MarkAsRead(int id)
        {
            var notification = await _notRepo.GetById(id);

            if (notification is null)
                return NotFound(new ApiResponse(statuscode:StatusCodes.Status404NotFound));

            notification.IsRead = true;
            notification.CreatedAt = DateTime.UtcNow;

            _notRepo.Update(notification);

            return Ok(new {message= "Notification marked as read" });
        }
    }
}
