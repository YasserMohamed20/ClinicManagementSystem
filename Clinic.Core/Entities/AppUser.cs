using Clinic.Core.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Core.Entities
{
    public class AppUser: IdentityUser
    {
        public string Name { get; set; }
        public UserRole Role { get; set; }
        public string? ImageUrl {  get; set; }

    }
}
