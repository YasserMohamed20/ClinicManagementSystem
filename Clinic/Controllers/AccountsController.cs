using Azure.Core;
using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.Services.Contract;
using Clinic.DTO;
using Clinic.Errors;
using Clinic.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Clinic.Controllers
{
  
    public class AccountsController : ApiBaseController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IAuthService _authService;
        private readonly ClinicDbContext db;

        public AccountsController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager, IAuthService authService,ClinicDbContext db)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authService = authService;
            this.db = db;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
        {
            if (CheckEmailExists(dto.Email).Result.Value)
                return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest, "An Email Is In Use")); 
            var user = new AppUser 
            { 
                Email = dto.Email, 
                Name = dto.Name, 
                UserName = dto.Email.Split('@')[0],
                PhoneNumber = dto.PhoneNumber ,
                Role=dto.UserRole
            }; 
            var create = await _userManager.CreateAsync(user, dto.Password); 
            if (!create.Succeeded) return BadRequest(new ApiResponse(StatusCodes.Status400BadRequest)); 
              await _userManager.AddToRoleAsync(user, dto.UserRole.ToString());

            var returnedUser = new UserDto
             {
               Email = user.Email,
               Name = user.Name,
               Token = await _authService.CreateToken(user, _userManager)
             };
             return Ok(returnedUser);
        }


            [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if(user is null) return Unauthorized(new ApiResponse(statuscode:StatusCodes.Status401Unauthorized));
            var Result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if(!Result.Succeeded)
                if (user is null) return Unauthorized(new ApiResponse(statuscode: StatusCodes.Status401Unauthorized));
            return Ok(new UserDto
            {
                Email=user.Email,
                Name = user.Name,
                Token= await _authService.CreateToken(user,_userManager)
            });


        }
   
        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmailExists(string Email)
         => await _userManager.FindByEmailAsync(Email) is not null;
    }
}
