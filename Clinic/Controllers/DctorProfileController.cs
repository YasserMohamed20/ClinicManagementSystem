using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using Clinic.DTO.DoctorProfile;
using Clinic.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Clinic.Controllers
{
    [Authorize(Roles ="Doctor")]
    public class DctorProfileController : ApiBaseController
    {
        private readonly IGenericRepository<ClinicStaff> _clinicStaffRepo;
        private readonly IGenericRepository<Appointment> _appointmentRepo;
        private readonly IGenericRepository<Invoice> _invoiceRepo;
        private readonly UserManager<AppUser> _userManager;

        public DctorProfileController(
            IGenericRepository<ClinicStaff> clinicStaffRepo,
            IGenericRepository<Appointment> appointmentRepo,
            IGenericRepository<Invoice> invoiceRepo,
            UserManager<AppUser> userManager)
        {
            _clinicStaffRepo = clinicStaffRepo;
            _appointmentRepo = appointmentRepo;
            _invoiceRepo = invoiceRepo;
            _userManager = userManager;
        }

        [HttpGet("profile")]
        public async Task<ActionResult> GetProfile()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _userManager.FindByIdAsync(userId);

            if (user is null)
                return NotFound(new ApiResponse(statuscode: StatusCodes.Status404NotFound));

            var result = new DoctorProfileDto
            {
                FullName = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ImageUrl = user.ImageUrl
            };

            return Ok(result);
        }
        [HttpPut("update-profile")]
        public async Task<ActionResult> UpdateProfile(UpdateDoctorProfileDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound(new ApiResponse(statuscode:StatusCodes.Status404NotFound));

            user.Name = dto.FullName;
            user.PhoneNumber = dto.PhoneNumber;

            await _userManager.UpdateAsync(user);

            return Ok(new ApiResponse(200,"Profile updated successfully" ));
        }

        [HttpPost("change-password")]
        public async Task<ActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound(new ApiResponse(statuscode:StatusCodes.Status404NotFound));

            var result = await _userManager.ChangePasswordAsync(
                user,
                dto.CurrentPassword,
                dto.NewPassword
            );

            if (!result.Succeeded)
                return BadRequest(new ApiResponse(statuscode:StatusCodes.Status400BadRequest));

            return Ok(new ApiResponse(200, "Password changed successfully"));
        }

        [HttpPost("upload-image")]
        public async Task<ActionResult> UploadImage(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest(new ApiResponse(statuscode:StatusCodes.Status400BadRequest, "Invalid image"));

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var fileName = Guid.NewGuid() + Path.GetExtension(image.FileName);

            var path = Path.Combine("wwwroot/images", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }

            var user = await _userManager.FindByIdAsync(userId);

            user.ImageUrl = $"/images/{fileName}";

            await _userManager.UpdateAsync(user);

            return Ok(new { imageUrl = user.ImageUrl });
        }
    }
}
