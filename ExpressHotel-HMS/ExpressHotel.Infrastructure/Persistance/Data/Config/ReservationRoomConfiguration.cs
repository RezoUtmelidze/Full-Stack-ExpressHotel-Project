using ExpressHotel.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ExpressHotel.Infrastructure.Persistance.Data.Config
{
    internal class ReservationRoomConfiguration : IEntityTypeConfiguration<ReservationRoom>
    {
        public void Configure(EntityTypeBuilder<ReservationRoom> builder)
        {
            builder.ToTable("ReservationRooms");
            builder.HasKey(rm => new { rm.ReservationId, rm.RoomId });

            builder.Property(rm => rm.ReservationId).IsRequired();
            builder.Property(rm => rm.RoomId).IsRequired();

            builder.HasOne(rm => rm.Reservation)
                .WithMany(r => r.ReservationRooms)
                .HasForeignKey(rm => rm.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(rm => rm.Room)
                .WithMany(r => r.ReservationRooms)
                .HasForeignKey(rm => rm.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
