using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Clinic.Core.Services.Contract;
using Clinic.Repository;
using Clinic.Services;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;

namespace Clinic.Extensions
{
    public static class IdentityServicesExtension
    {
        public static IServiceCollection AddIdentitService(this IServiceCollection Services,IConfiguration configuration)
        {
            Services.AddIdentity<AppUser, IdentityRole>()
            .AddEntityFrameworkStores<ClinicDbContext>().AddDefaultTokenProviders();

            Services.AddScoped(typeof(IAuthService), typeof(AuthService));
            Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "Bearer";
                options.DefaultChallengeScheme = "Bearer";
            })
       .AddJwtBearer("Bearer", option =>
       {
      option.TokenValidationParameters = new TokenValidationParameters
      {
          ValidateIssuer = true,
          ValidIssuer = configuration["JWT:ValidIssuer"],

          ValidateAudience = true,
          ValidAudience = configuration["JWT:ValidAudience"],

          ValidateIssuerSigningKey = true,
          IssuerSigningKey = new SymmetricSecurityKey(
              Encoding.UTF8.GetBytes(configuration["JWT:Key"])
          ),

          ValidateLifetime = true,
          ClockSkew = TimeSpan.Zero,

          // 👇 دي تمام عندك
          RoleClaimType = ClaimTypes.Role
         };
  }      );


            Services.AddAuthorization(options =>
            {
                options.AddPolicy("Admin", policy => policy.RequireRole(UserRole.Admin.ToString()));
                options.AddPolicy("Doctor", policy => policy.RequireRole(UserRole.Doctor.ToString()));
                options.AddPolicy("Nurse", policy => policy.RequireRole(UserRole.Nurse.ToString()));
            });

            return Services;
        }
    }
}
