using ExpressHotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Data.Config
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Id)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("NEWSEQUENTIALID()");

            builder.Property(r => r.Name).IsRequired()
                .HasMaxLength(100).HasColumnType("varchar(100)");

            builder.Property(r => r.Price).IsRequired()
                .HasColumnType("money");

            builder.Property(r => r.HotelId).IsRequired();

            builder.HasIndex(r => r.HotelId);

            builder.HasOne(r => r.Hotel)
                .WithMany(h => h.Rooms)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(r => r.ReservationRooms)
                .WithOne(rm => rm.Room)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
