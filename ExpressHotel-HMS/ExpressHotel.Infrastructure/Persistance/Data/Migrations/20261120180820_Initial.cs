using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpressHotel.Infrastructure.Persistance.Data.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("a1f2d3c4-5b6e-4789-9abc-0d1e2f3a4b55"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2026, 11, 22, 18, 8, 19, 384, DateTimeKind.Utc).AddTicks(5477), new DateTime(2026, 12, 1, 18, 8, 19, 385, DateTimeKind.Utc).AddTicks(9747) });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("c2b3a4d5-6e7f-4890-abcd-1e2f3a4b5c66"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2026, 11, 23, 18, 8, 19, 386, DateTimeKind.Utc).AddTicks(1414), new DateTime(2026, 12, 5, 18, 8, 19, 386, DateTimeKind.Utc).AddTicks(1430) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("a1f2d3c4-5b6e-4789-9abc-0d1e2f3a4b55"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2026, 10, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("c2b3a4d5-6e7f-4890-abcd-1e2f3a4b5c66"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2026, 10, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }
    }
}
