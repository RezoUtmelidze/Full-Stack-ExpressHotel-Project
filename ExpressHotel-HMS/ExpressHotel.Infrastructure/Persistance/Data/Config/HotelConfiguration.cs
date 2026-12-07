using ExpressHotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Data.Config
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.ToTable("Hotels");
            builder.HasKey(h => h.Id);

            builder.Property(h => h.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.Property(h => h.Name).IsRequired().HasMaxLength(50)
                .HasColumnType("varchar(50)");

            builder.Property(h => h.Rating).IsRequired().HasColumnType("tinyint");

            builder.Property(h => h.Country).IsRequired().HasMaxLength(256)
                .HasColumnType("varchar(256)");

            builder.Property(h => h.City).IsRequired().HasMaxLength(256)
                .HasColumnType("varchar(256)");

            builder.Property(h => h.Address).IsRequired().HasMaxLength(100)
                .HasColumnType("varchar(100)");

            builder.HasIndex(h => new { h.Country, h.City });

            builder.HasMany(h => h.Rooms)
                .WithOne(r => r.Hotel).HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(h => h.Managers)
                .WithOne(m => m.Hotel)
                .HasForeignKey(m => m.HotelId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
