using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace szallasfoglalo.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDatabaseModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Email", "Name", "Phone", "RegisteredAt" },
                values: new object[,]
                {
                    { 1, "anna.kovacs@example.com", "Kovács Anna", "+36301234567", new DateTime(2026, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "peter.nagy@example.com", "Nagy Péter", "+36209876543", new DateTime(2026, 2, 3, 14, 30, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "eszter.szabo@example.com", "Szabó Eszter", null, new DateTime(2026, 3, 20, 9, 15, 0, 0, DateTimeKind.Unspecified) },
                    { 4, "gabor.toth@example.com", "Tóth Gábor", "+36701112233", new DateTime(2026, 5, 11, 16, 45, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "lilla.horvath@example.com", "Horváth Lilla", null, new DateTime(2026, 9, 2, 11, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Capacity", "Description", "Name", "PricePerNight" },
                values: new object[,]
                {
                    { 1, 1, "Kisebb szoba egy főre.", "Egyágyas", 12000 },
                    { 2, 2, "Kényelmes szoba két főre.", "Kétágyas", 18000 },
                    { 3, 4, "Nagyobb szoba családoknak.", "Családi", 28000 },
                    { 4, 6, "Különálló hálóval és nappalival.", "Apartman", 40000 }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "IsActive", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, "101", 1 },
                    { 2, 1, true, "102", 1 },
                    { 3, 1, true, "103", 2 },
                    { 4, 2, true, "201", 2 },
                    { 5, 2, true, "202", 2 },
                    { 6, 2, true, "203", 3 },
                    { 7, 3, false, "301", 3 },
                    { 8, 3, true, "302", 4 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckIn", "CheckOut", "CreatedAt", "GuestId", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 13), new DateTime(2026, 5, 20, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 1, "CheckedOut", 36000 },
                    { 2, new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 5), new DateTime(2026, 6, 10, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 3, "CheckedOut", 72000 },
                    { 3, new DateOnly(2026, 7, 15), new DateOnly(2026, 7, 20), new DateTime(2026, 6, 25, 18, 20, 0, 0, DateTimeKind.Unspecified), 3, 4, 6, "CheckedOut", 140000 },
                    { 4, new DateOnly(2026, 8, 5), new DateOnly(2026, 8, 8), new DateTime(2026, 7, 10, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 2, 4, "CheckedOut", 54000 },
                    { 5, new DateOnly(2026, 9, 10), new DateOnly(2026, 9, 14), new DateTime(2026, 8, 15, 13, 10, 0, 0, DateTimeKind.Unspecified), 4, 5, 8, "CheckedOut", 160000 },
                    { 6, new DateOnly(2026, 10, 2), new DateOnly(2026, 10, 4), new DateTime(2026, 9, 20, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 2, "Cancelled", 24000 },
                    { 7, new DateOnly(2026, 12, 12), new DateOnly(2026, 12, 16), new DateTime(2026, 11, 30, 15, 0, 0, 0, DateTimeKind.Unspecified), 5, 2, 5, "CheckedIn", 72000 },
                    { 8, new DateOnly(2026, 12, 28), new DateOnly(2027, 1, 2), new DateTime(2026, 12, 1, 9, 45, 0, 0, DateTimeKind.Unspecified), 3, 2, 3, "Confirmed", 90000 },
                    { 9, new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 13), new DateTime(2026, 12, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), 4, 3, 6, "Pending", 84000 },
                    { 10, new DateOnly(2027, 2, 5), new DateOnly(2027, 2, 7), new DateTime(2026, 12, 5, 11, 30, 0, 0, DateTimeKind.Unspecified), 5, 1, 1, "Confirmed", 24000 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "BookingId", "Comment", "CreatedAt", "Rating" },
                values: new object[,]
                {
                    { 1, 1, "Nagyon tiszta szoba, kedves személyzet.", new DateTime(2026, 6, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 2, 2, "Kényelmes ágy, csendes környék.", new DateTime(2026, 7, 6, 9, 30, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 3, 3, "Tökéletes családi nyaraláshoz.", new DateTime(2026, 7, 21, 20, 0, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 4, 5, "Szép apartman, de a wifi lassú volt.", new DateTime(2026, 9, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
