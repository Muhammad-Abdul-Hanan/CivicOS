using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CivicOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentsAndDuplicates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IncidentComments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncidentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AuthorRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncidentComments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncidentComments_Incidents_IncidentId",
                        column: x => x.IncidentId,
                        principalTable: "Incidents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IncidentComments_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 30, 7, 3, 17, 238, DateTimeKind.Utc).AddTicks(1477), new DateTime(2026, 5, 30, 8, 3, 17, 238, DateTimeKind.Utc).AddTicks(1500) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 30, 4, 3, 17, 238, DateTimeKind.Utc).AddTicks(1510), new DateTime(2026, 5, 30, 5, 3, 17, 238, DateTimeKind.Utc).AddTicks(1510) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 30, 8, 3, 17, 238, DateTimeKind.Utc).AddTicks(1555), new DateTime(2026, 5, 30, 8, 3, 17, 238, DateTimeKind.Utc).AddTicks(1555) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 29, 9, 3, 17, 238, DateTimeKind.Utc).AddTicks(1560), new DateTime(2026, 5, 30, 6, 3, 17, 238, DateTimeKind.Utc).AddTicks(1562) });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 30, 9, 3, 17, 37, DateTimeKind.Utc).AddTicks(3532), "$2a$11$M.iujLbaM1VTtCXEEq5GIOGQPaEbCWJLWvkYl.ffEmhOl5KYE6X8y" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 30, 9, 3, 17, 238, DateTimeKind.Utc).AddTicks(212), "$2a$11$xN1T0rvdMoUgypF9s4T5VOb96rms28NALXKW.kfDLLqxM9ltSPFtG" });

            migrationBuilder.CreateIndex(
                name: "IX_IncidentComments_AuthorId",
                table: "IncidentComments",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_IncidentComments_IncidentId",
                table: "IncidentComments",
                column: "IncidentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IncidentComments");

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 29, 16, 27, 13, 3, DateTimeKind.Utc).AddTicks(3110), new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3129) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 29, 13, 27, 13, 3, DateTimeKind.Utc).AddTicks(3141), new DateTime(2026, 5, 29, 14, 27, 13, 3, DateTimeKind.Utc).AddTicks(3142) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3148), new DateTime(2026, 5, 29, 17, 27, 13, 3, DateTimeKind.Utc).AddTicks(3149) });

            migrationBuilder.UpdateData(
                table: "Incidents",
                keyColumn: "Id",
                keyValue: new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                columns: new[] { "ReportedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 5, 28, 18, 27, 13, 3, DateTimeKind.Utc).AddTicks(3155), new DateTime(2026, 5, 29, 15, 27, 13, 3, DateTimeKind.Utc).AddTicks(3157) });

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
    }
}
