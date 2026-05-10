using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.RepositoriesContract;
using Clinic.DTO;
using Clinic.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : ApiBaseController
    {
        private readonly IGenericRepository<Clinics> _clinicRepo;
        private readonly IGenericRepository<ClinicStaff> _clinicStaffRepo;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(IGenericRepository<Clinics> ClinicRepo, IGenericRepository<ClinicStaff> ClinicStaffRepo, UserManager<AppUser> userManager)
        {
            _clinicRepo = ClinicRepo;
            _clinicStaffRepo = ClinicStaffRepo;
            _userManager = userManager;
        }
        [HttpPost("Create-Clinic")]
        public async Task<ActionResult> CreateClinic(CreateClinicDto dto)
        {
            var clinic = new Clinics
            {
                Name = dto.Name,
                Address = dto.Address,
                Phone = dto.Phone
            };
            if(!clinic.Name.Any())
            await _clinicRepo.AddAsync(clinic);
            else
                return BadRequest(new ApiResponse(400,"Clinic Name already is Exsist"));
            return Ok(clinic.Id);
        }




        [HttpGet("GetClinic")]
        public async Task<ActionResult<IReadOnlyList<Clinics>>> Get()
        {
            var Clinic = await _clinicRepo.GetAll();
            if (Clinic is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));
            return Ok(Clinic);
        }

        [HttpPost("AssignDoctorToClinic")]
        public async Task<ActionResult> AssignDoctor(int clinicId, string doctorId)
        {
            var doctor = await _userManager.FindByIdAsync(doctorId);
            if (doctor is null)
                return BadRequest("Doctor not found");
            var clinic = await _clinicRepo.GetById(clinicId);

            if (clinic is null)
                return BadRequest("Clinic not found");

            var staff = new ClinicStaff
            {
                ClinicId = clinicId,
                UserId = doctorId,
                Role = UserRole.Doctor,
            };

            await _clinicStaffRepo.AddAsync(staff);

            return Ok(new ApiResponse(200, "Doctor assigned successfully"));
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("AssignNurseToClinic")]
        public async Task<ActionResult> AssignNurse(int clinicId, string NurseId)
        {
            var allStaff = await _clinicStaffRepo.GetAll();

            if (allStaff.Any(x => x.ClinicId == clinicId && x.Role == UserRole.Nurse))
                return Ok(new ApiResponse(200, "This clinic already has a nurse"));
            var staff = new ClinicStaff
            {
                ClinicId = clinicId,
                UserId = NurseId,
                Role = UserRole.Nurse,
            };

            await _clinicStaffRepo.AddAsync(staff);

            return Ok(new ApiResponse(200, "Nurse assigned successfully"));
        }


    }


    
}
