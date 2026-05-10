using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository.Data.Identity
{
    public static class IdentityDbContextSeed
    {
        public async static Task IdentitySeed(UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any())
            {
                var user = new AppUser
                {
                    Name = "Yasser Al_Ghazali",
                    Email = "yassermohamed@gmail.com",
                    UserName = "yassermohamed",
                    PhoneNumber = "01202370643"
                };

                await userManager.CreateAsync(user, "Pa$$w0rd");

                // 👇 أهم سطر
                await userManager.AddToRoleAsync(user, "Admin");
            }
        }
    }
}
