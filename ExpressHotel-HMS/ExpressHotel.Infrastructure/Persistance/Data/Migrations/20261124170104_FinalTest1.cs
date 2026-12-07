using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpressHotel.Infrastructure.Persistance.Data.Migrations
{
    /// <inheritdoc />
    public partial class FinalTest1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5637e8f9-4051-4243-4ef0-9011223344ee",
                columns: new[] { "FirstName", "LastName" },
                values: new object[] { "John", "Doe" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6748f901-5162-4354-5f01-1122334455ff",
                columns: new[] { "FirstName", "LastName" },
                values: new object[] { "Johnny", "Donny" });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("a1f2d3c4-5b6e-4789-9abc-0d1e2f3a4b55"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2030, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2030, 1, 12, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: new Guid("c2b3a4d5-6e7f-4890-abcd-1e2f3a4b5c66"),
                columns: new[] { "CheckInDate", "CheckOutDate" },
                values: new object[] { new DateTime(2030, 1, 4, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2030, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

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
    }
}
