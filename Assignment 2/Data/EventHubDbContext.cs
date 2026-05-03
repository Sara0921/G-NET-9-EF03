using Assignment_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2.Data
{
    public class EventHubDbContext : DbContext
    {
        public DbSet<Organizer> Organizers => Set<Organizer>();
        public DbSet<OrganizerProfile> OrganizerProfiles => Set<OrganizerProfile>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Attendee> Attendees => Set<Attendee>();
        public DbSet<Badge> Badges => Set<Badge>();
        public DbSet<Registration> Registrations => Set<Registration>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=EventHubDb0;Trusted_Connection =true;TrustServerCertificate =true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrganizerProfile>()
                        .HasOne(p => p.Organizer)
                        .WithOne(o => o.Profile)
                        .HasForeignKey<OrganizerProfile>(p => p.OrganizerId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(EventHubDbContext).Assembly
            );

            modelBuilder.Entity<Event>(entity =>
            {
                entity.ToTable("Events");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(300);

                entity.Property(e => e.Description)
                      .IsRequired()
                      .HasColumnType("TEXT");

                entity.Property(e => e.StartDate)
                      .IsRequired();

                entity.Property(e => e.EndDate);

                entity.Property(e => e.MaxAttendees)
                      .IsRequired();

                entity.Property<DateTime>("CreatedAt")
                      .IsRequired()
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property<DateTime>("UpdatedAt")
                      .IsRequired()
                      .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(e => e.ParentEvent)
                      .WithMany(e => e.Sessions)
                      .HasForeignKey(e => e.ParentEventId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Organizer)
                      .WithMany(o => o.Events)
                      .HasForeignKey(e => e.OrganizerId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }

        public override int SaveChanges()
        {
            StampTimestamps();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            StampTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void StampTimestamps()
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<Event>())
            {
                if (entry.State == EntityState.Added)
                    entry.Property("CreatedAt").CurrentValue = now;

                if (entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified)
                    entry.Property("UpdatedAt").CurrentValue = now;
            }
        }
    }
}
