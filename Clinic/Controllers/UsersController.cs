using AutoMapper;
using Clinic.Core.Entities;
using Clinic.Core.RepositoriesContract;
using Clinic.DTO;
using Clinic.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Clinic.Controllers
{
 
    public class UsersController : ApiBaseController
    {
        private readonly IGenericRepository<AppUser> _userRepo;
        private readonly IMapper _mapper;

        public UsersController(IGenericRepository<AppUser> userRepo,IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }
        [Authorize(Roles ="Admin")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserToReturnDto>>> GerAllUsers()
        {
            var users = await _userRepo.GetAll();
            if(users is null)
                return NotFound(new ApiResponse(404));
            var userMapper = _mapper.Map<IEnumerable<AppUser>, IEnumerable<UserToReturnDto>>(users);
            return Ok(userMapper);

        }
    }
}
