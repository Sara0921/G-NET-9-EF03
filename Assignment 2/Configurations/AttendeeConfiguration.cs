using Assignment_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2.Configurations
{
    public class AttendeeConfiguration : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.ToTable("Attendees");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.FullName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(a => a.Email)
                   .IsRequired()
                   .HasMaxLength(320);

            builder.HasIndex(a => a.Email)
                   .IsUnique();

            builder.OwnsOne(a => a.HomeAddress, addr =>
            {
                addr.Property(x => x.Street)
                    .HasColumnName("Address_Street")
                    .IsRequired()
                    .HasMaxLength(250);

                addr.Property(x => x.City)
                    .HasColumnName("Address_City")
                    .IsRequired()
                    .HasMaxLength(100);

                addr.Property(x => x.Country)
                    .HasColumnName("Address_Country")
                    .IsRequired()
                    .HasMaxLength(100);

                addr.Property(x => x.PostalCode)
                    .HasColumnName("Address_PostalCode")
                    .IsRequired()
                    .HasMaxLength(20);
            });

            builder.HasOne(a => a.Badge)
                   .WithOne(b => b.Attendee)
                   .HasForeignKey<Badge>(b => b.AttendeeId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
