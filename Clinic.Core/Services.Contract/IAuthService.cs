using Clinic.Core.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Services.Contract
{
    public interface IAuthService
    {
        Task<string> CreateToken(AppUser appUser, UserManager<AppUser> userManager);
    }
      
}
