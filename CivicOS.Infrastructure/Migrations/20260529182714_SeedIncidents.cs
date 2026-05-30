using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CivicOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedIncidents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Incidents",
                columns: new[] { "Id", "AssignedToId", "Category", "Description", "DuplicateCount", "EscalationScore", "ImageUrl", "Latitude", "LocationText", "Longitude", "ReportedAt", "ReportedById", "Severity", "Status", "Title", "UpdatedAt", "UrgencyLevel" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("22222222-2222-2222-2222-222222222222"), 1, "Massive fire reported at the industrial area near downtown. Multiple units responding.", 5, 200, null, null, "Industrial Zone, Block 5, Downtown", null, new DateTime(2026, 5, 29, 16, 27, 13, 3, DateTimeKind.Utc).AddTicks(3110), new Guid("11111111-1111-1111-1111-111111111111"), 4, 3, "Large Fire at Industrial Zone", new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3129), 4 },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), null, 2, "Heavy rainfall causing flooding in residential streets. Several homes affected.", 3, 152, null, null, "Green Valley Residential, Street 12", null, new DateTime(2026, 5, 29, 13, 27, 13, 3, DateTimeKind.Utc).AddTicks(3141), new Guid("11111111-1111-1111-1111-111111111111"), 3, 2, "Flooding in Residential Area", new DateTime(2026, 5, 29, 14, 27, 13, 3, DateTimeKind.Utc).AddTicks(3142), 4 },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), null, 5, "Complete power outage affecting over 200 homes in the north district.", 8, 88, null, null, "North District, Sectors 7-12", null, new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3148), new Guid("11111111-1111-1111-1111-111111111111"), 2, 1, "Power Outage in North District", new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3149), 2 },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), new Guid("22222222-2222-2222-2222-222222222222"), 6, "Large pothole collapse on the main highway causing traffic disruption.", 2, 70, null, null, "Main Highway, KM 15", null, new DateTime(2026, 5, 28, 18, 27, 13, 3, DateTimeKind.Utc).AddTicks(3155), new Guid("11111111-1111-1111-1111-111111111111"), 3, 4, "Road Collapse on Main Highway", new DateTime(2026, 5, 29, 15, 27, 13, 3, DateTimeKind.Utc).AddTicks(3157), 3 }
                });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 29, 18, 27, 12, 742, DateTimeKind.Utc).AddTicks(8305), "$2a$11$hy03ZribA/O5KpB6NYgC5Ok1JAShFXhGw25qivVqjF3UHMUQ1oF2q" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 29, 18, 27, 13, 3, DateTimeKind.Utc).AddTicks(1958), "$2a$11$an16ug83NH78vPS7lUxC6uz8Q7zm0j88m47DYBxUh0OA5VXGgqBSa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 29, 10, 57, 44, 530, DateTimeKind.Utc).AddTicks(9465), "$2a$11$sv9tU1KBE5.Esw6dhIleruwPXJxySY0a7IzXlhgUltF.3Y.ON2X6O" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 29, 10, 57, 44, 745, DateTimeKind.Utc).AddTicks(4102), "$2a$11$OT/GXl1CZu1l.PXmxmIouehyfIBRNIzYYyEZM2akghnLlTlz4pP/6" });
        }
    }
}
