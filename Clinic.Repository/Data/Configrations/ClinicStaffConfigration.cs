using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository.Data.Configrations
{
    internal class ClinicStaffConfigration : IEntityTypeConfiguration<ClinicStaff>
    {
        public void Configure(EntityTypeBuilder<ClinicStaff> builder)
        {
            builder.HasOne(p => p.Clinic).WithMany().HasForeignKey(s=>s.ClinicId);
            builder.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId);
            builder.Property(o => o.Role)
                .HasConversion
                (
                  role => role.ToString(),
                  role => (UserRole)Enum.Parse(typeof(UserRole), role)
                );
        }
    }
}
