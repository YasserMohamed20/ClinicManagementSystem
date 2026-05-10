using Clinic.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repository
{
    public class ClinicDbContext :IdentityDbContext<AppUser>
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options):base(options)
        {
            
        }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Clinics> clinics { get; set; }
        public DbSet<ClinicStaff> ClinicStaff { get; set; }
        public DbSet<InvoiceCounter> invoiceCounters { get; set; }
        public DbSet<Notification> notifications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }


    }
}
