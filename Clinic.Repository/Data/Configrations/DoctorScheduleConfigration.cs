using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Clinic.Core.Entities;

namespace Clinic.Repository.Data.Configrations
{
    public class DoctorScheduleConfigration : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
            builder.HasOne(s => s.Clinic).WithMany().HasForeignKey(s => s.ClinicId);
            builder.HasOne(s => s.Doctor).WithMany().HasForeignKey(s => s.DoctorId);
            builder.Property(s=>s.StartTime).IsRequired();
            builder.Property(s => s.EndTime).IsRequired();
            builder.Property(s => s.DayOfWeek).IsRequired();
            builder.Property(s => s.SlotDurationInMinutes).IsRequired();
            builder.Property(s => s.IsActive).HasDefaultValue(true);
            //تمنع duplicate schedule: Unique
            builder.HasIndex(x => new { x.DoctorId, x.ClinicId, x.DayOfWeek });


        }
    }
}
