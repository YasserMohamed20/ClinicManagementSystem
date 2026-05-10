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
    internal class NotificationConfigration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.HasOne(n=>n.AppUser).WithMany().HasForeignKey(n=>n.UserId).OnDelete(DeleteBehavior.Cascade);
            builder.Property(n => n.Title).IsRequired();
            builder.Property(n => n.Message).IsRequired();

        }
    }
}
