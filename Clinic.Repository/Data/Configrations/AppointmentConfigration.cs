using Clinic.Core.Entities;
using Clinic.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository.Data.Configrations
{
    public class AppointmentConfigration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(a => a.CreateAt).IsRequired();
            builder.Property(o => o.Status)
              .HasConversion
              (
                OStatus => OStatus.ToString(),
                OStatus => (AppointmentStatus)Enum.Parse(typeof(AppointmentStatus), OStatus)
              );
           
            builder.Property(o => o.VisitType)
         .HasConversion
         (
           visitType => visitType.ToString(),
           visitType => (VisitType)Enum.Parse(typeof(VisitType), visitType)
         );


            builder.HasOne(a => a.Patient)
                   .WithMany()
                   .HasForeignKey(a => a.PatientId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Clinics).WithMany().HasForeignKey(a => a.ClinicId).OnDelete(DeleteBehavior.Restrict);
           


        }
    }
}
