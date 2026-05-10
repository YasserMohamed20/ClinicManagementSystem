using Clinic.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository.Data.Configrations
{
    public class InvoiceConfigration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.Property(i => i.InvoiceNumber).IsRequired();
            builder.Property(i => i.AmountOfPrice) 
                   .HasColumnType("decimal(18,2)").IsRequired();
            builder.HasOne(a => a.Appointment)
                  .WithOne()
                  .HasForeignKey<Invoice>(a => a.appointmentId);
       

        }
    }
}
