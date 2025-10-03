using System.Collections.Generic;
using System.Reflection.Emit;
using DisasterRelief.Models;

namespace DisasterRelief.Data
{
    public class ApplicationDbContext
    {
    }
}
using Microsoft.EntityFrameworkCore;
using DisasterRelief.Models;

namespace DisasterRelief.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<IncidentReport> IncidentReports { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<VolunteerProfile> VolunteerProfiles { get; set; }
        public DbSet<VolunteerTask> VolunteerTasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // User-VolunteerProfile one-to-one
            modelBuilder.Entity<User>()
                .HasOne(u => u.VolunteerProfile)
                .WithOne(v => v.User)
                .HasForeignKey<VolunteerProfile>(v => v.UserId);

            // User-IncidentReports one-to-many
            modelBuilder.Entity<User>()
                .HasMany(u => u.IncidentReports)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.UserId);

            // User-Donations one-to-many
            modelBuilder.Entity<User>()
                .HasMany(u => u.Donations)
                .WithOne(d => d.User)
                .HasForeignKey(d => d.UserId);

            // VolunteerProfile-VolunteerTasks one-to-many
            modelBuilder.Entity<VolunteerProfile>()
                .HasMany(v => v.Tasks)
                .WithOne(t => t.Volunteer)
                .HasForeignKey(t => t.VolunteerId);
        }
    }
}