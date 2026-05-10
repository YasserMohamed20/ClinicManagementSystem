using AutoMapper;
using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.RepositoriesContract;
using Clinic.Core.Services.Contract;
using Clinic.Core.Specifications;
using Clinic.DTO;
using Clinic.Errors;
using Clinic.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Security.Claims;

namespace Clinic.Controllers
{

    [Authorize(Roles = "Nurse")]
    [ApiController]
    [Route("api/nurse")]
    public class NurseController : ApiBaseController
    {
        private readonly IGenericRepository<Patient> _patientRepo;
        private readonly IGenericRepository<Appointment> _appointmentRepo;
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        private readonly IGenericRepository<ClinicStaff> _clinicStaffRepo;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly IInvoicePdfService _invoicePdfService;
        private readonly IGenericRepository<InvoiceCounter> _invoiceCount;

        public NurseController
            (
            IGenericRepository<Patient> patientRepo,
            IGenericRepository<Appointment> appointmentRepo,
            IGenericRepository<Invoice> invoiceRepo,
            IGenericRepository<ClinicStaff> clinicStaffRepo,
            IMapper mapper,
            INotificationService notificationService,
            IInvoicePdfService invoicePdfService,
            IGenericRepository<InvoiceCounter> InvoiceCount
            )
        {
            _patientRepo = patientRepo;
            _appointmentRepo = appointmentRepo;
            _invoiceRepo = invoiceRepo;
            _clinicStaffRepo = clinicStaffRepo;
            _mapper = mapper;
            _notificationService = notificationService;
            _invoicePdfService = invoicePdfService;
            _invoiceCount = InvoiceCount;
        }
        [HttpGet("GetAllPatient")]
        public async Task<ActionResult<IReadOnlyList<PatientToReturnDto>>> GetAll()
        {
            var patient = await _patientRepo.GetAll();
            if (patient is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            var PatientMap = _mapper.Map<IReadOnlyList<Patient>, IReadOnlyList<PatientToReturnDto>>(patient);
            return Ok(PatientMap);
        }

        [HttpGet("GetPatient/{id}")]
        public async Task<ActionResult<Patient>> Get(int id)
        {
            var patient = await _patientRepo.GetById(id);
            if (patient is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            var PatientMap = _mapper.Map<Patient, PatientToReturnDto>(patient);
            return Ok(PatientMap);
        }
        // Get ClinicId
        private async Task<int> GetClinicId(string userId)
        {
            var staff = await _clinicStaffRepo.GetAll();

            var nurse = staff.FirstOrDefault(x =>
                x.UserId == userId && x.Role ==UserRole.Nurse);

            if (nurse is null)
                Console.WriteLine("No clinic assigned");

            return nurse.ClinicId;
        }

        // Create Patient
        [HttpPost("create-patient")]
        public async Task<ActionResult> CreatePatient(PatientToReturnDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var clinicId = await GetClinicId(userId);

            var patient = new Patient
            {
                Name = dto.Name,
                PhoneNumber = dto.PhoneNumber,
                Age = dto.Age,
                Address = dto.Address,
                NoteOnPatient = dto.NoteOnPatient,
                ClinicId = clinicId
            };

            await _patientRepo.AddAsync(patient);

            // 🔔 هنا الإشعار
            var notification = await  _notificationService
         .SendPatientAddedNotification(
             userId,
             patient.Name);

            return Ok(new
            {
                message = "Add Patient Successfully",
                patient.Id,
                notification=notification.Id


            });
        }

        // Create Appointment
        [HttpPost("create-appointment")]
        public async Task<ActionResult> CreateAppointment(CreateAppointmentDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var clinicId = await GetClinicId(userId);

            var appointment = new Appointment
            {
                PatientId = dto.patientId,
                ClinicId = clinicId,
                VisitType = dto.VisitType,
                Status = dto.Status,
                CreateAt = DateTime.UtcNow,
                Time = DateTime.UtcNow.TimeOfDay

            };

            await _appointmentRepo.AddAsync(appointment);

            return Ok(new {message="Add Appointment Successfully", appointment.Id });
        }

        // 🧾 Create Invoice
        [HttpPost("create-invoice")]
        public async Task<ActionResult<InvoiceToReturnDto>> CreateInvoice(CreateInvoiceDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var clinicId = await GetClinicId(userId);

            // 🔥 استخدام الـ Specification الصح
            var spec = new AppointmentAndPatientSpecification(dto.AppointmentId, clinicId);

            var appointment = await _appointmentRepo.GetEntityWithSpecAsync(spec);

            if (appointment == null)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "Invalid appointment"));
            var counter = await _invoiceCount.GetCount();
            if (counter == null)
            {
                counter = new InvoiceCounter { Counter = 1 };
                await _invoiceCount.AddAsync(counter);
            }
            else
            {
                counter.Counter++;
               _invoiceCount.Update(counter);
            }


            // ✅ إنشاء الفاتورة
            var invoice = new Invoice
            {
                appointmentId = dto.AppointmentId,
                AmountOfPrice = dto.AmountOfPrice,
                InvoiceNumber = $"#{counter.Counter}",
                CreatedAt = DateTime.UtcNow
            };

            await _invoiceRepo.AddAsync(invoice);


            var pdfBytes = _invoicePdfService.GenerateInvoicePdf(invoice, appointment);

            // رجوع الملف
            return File(pdfBytes, "application/pdf",
                $"Invoice-{invoice.InvoiceNumber}.pdf");
        }



        [HttpPut("CancelAppointment/{id}")]
        public async Task<ActionResult> CancelAppointment(int id)
        {
            var appointment = await _appointmentRepo.GetById(id);
            if (appointment is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            appointment.Status = AppointmentStatus.Canceled;
            _appointmentRepo.Update(appointment);
    
            return Ok(new {message= "Cancel Appointment Successfully" });
        }

        [HttpGet("GetAllAppointment")]
        public async Task<ActionResult<IReadOnlyList<AppointmentToReturnDto>>> GetAllAppointment()
        {
            //var Spec = new AppointmentAndPatientSpecification();
            var appointment = await _appointmentRepo.GetAll();
            if (appointment is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            return Ok(_mapper.Map<IReadOnlyList<Appointment>, IReadOnlyList<AppointmentToReturnDto>>(appointment));

        }
        [HttpGet("GetAppointment/{id}")]
        public async Task<ActionResult<AppointmentToReturnDto>> GetAppointment(int id)
        {
            // var Spec = new AppointmentAndPatientSpecification(id);
            var Appointment = await _appointmentRepo.GetById(id);
            if (Appointment is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            return Ok(_mapper.Map<Appointment, AppointmentToReturnDto>(Appointment));
        }
    }
}
