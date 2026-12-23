using KiberStrazh.Infrastructure.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KiberStrazh.Infrastructure.Data
{
    public class KiberStrazhDbContext : IdentityDbContext<ApplicationUser>
    {
        public KiberStrazhDbContext(DbContextOptions<KiberStrazhDbContext> options)
           : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<School>().HasIndex(s => s.MonCode).IsUnique();
            builder.Entity<Room>().HasIndex(r => new { r.FloorId, r.Name }).IsUnique();

            base.OnModelCreating(builder);
        }

        public DbSet<School> Schools { get; set; }

        public DbSet<Building> Buildings { get; set; }

        public DbSet<Floor> Floors { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<DeviceType> DeviceTypes { get; set; }

        public DbSet<Device> Devices { get; set; }

        public DbSet<PairingRequest> PairingRequests { get; set; }

        public DbSet<DeviceAgent> DeviceAgents { get; set; }

        public DbSet<TelemetryRecord> TelemetryRecords { get; set; }

        public DbSet<Application> Applications { get; set; }

        public DbSet<ProcessRecord> ProcessRecords { get; set; }

        public DbSet<Incident> Incidents { get; set; }

        public DbSet<Alert> Alerts { get; set; }

        public DbSet<ProcessSnapshot> ProcessSnapshots { get; set; }

        public DbSet<NetworkTelemetryRecord> NetworkTelemetryRecords { get; set; }
    }
}
