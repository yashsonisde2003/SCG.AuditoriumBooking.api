using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCG.AuditoriumBooking.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditoriumAvailabilityAndBookingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Auditoriums_AuditoriumId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ApprovedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_CreatedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ModifiedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_UserId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_AuditoriumId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_UserId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.CreateTable(
                name: "AuditoriumAvailabilities",
                schema: "dbo",
                columns: table => new
                {
                    AvailabilityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuditoriumId = table.Column<int>(type: "int", nullable: false),
                    AvailabilityDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ModifiedAt = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditoriumAvailabilities", x => x.AvailabilityId);
                    table.ForeignKey(
                        name: "FK_AuditoriumAvailabilities_Auditoriums_AuditoriumId",
                        column: x => x.AuditoriumId,
                        principalSchema: "dbo",
                        principalTable: "Auditoriums",
                        principalColumn: "AuditoriumId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditoriumAvailabilities_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Auditorium_Date_Status",
                schema: "dbo",
                table: "Bookings",
                columns: new[] { "AuditoriumId", "BookingDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_User_CreatedAt",
                schema: "dbo",
                table: "Bookings",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "UX_Bookings_Auditorium_BookingDate_Approved",
                schema: "dbo",
                table: "Bookings",
                columns: new[] { "AuditoriumId", "BookingDate" },
                unique: true,
                filter: "[Status] = N'Approved'");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumAvailabilities_ModifiedBy",
                schema: "dbo",
                table: "AuditoriumAvailabilities",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "UX_AuditoriumAvailabilities_Auditorium_Date",
                schema: "dbo",
                table: "AuditoriumAvailabilities",
                columns: new[] { "AuditoriumId", "AvailabilityDate" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Auditoriums_AuditoriumId",
                schema: "dbo",
                table: "Bookings",
                column: "AuditoriumId",
                principalSchema: "dbo",
                principalTable: "Auditoriums",
                principalColumn: "AuditoriumId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ApprovedBy",
                schema: "dbo",
                table: "Bookings",
                column: "ApprovedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_CreatedBy",
                schema: "dbo",
                table: "Bookings",
                column: "CreatedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ModifiedBy",
                schema: "dbo",
                table: "Bookings",
                column: "ModifiedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_UserId",
                schema: "dbo",
                table: "Bookings",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Auditoriums_AuditoriumId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ApprovedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_CreatedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_ModifiedBy",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Users_UserId",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropTable(
                name: "AuditoriumAvailabilities",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_Auditorium_Date_Status",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_User_CreatedAt",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "UX_Bookings_Auditorium_BookingDate_Approved",
                schema: "dbo",
                table: "Bookings");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_AuditoriumId",
                schema: "dbo",
                table: "Bookings",
                column: "AuditoriumId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                schema: "dbo",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Auditoriums_AuditoriumId",
                schema: "dbo",
                table: "Bookings",
                column: "AuditoriumId",
                principalSchema: "dbo",
                principalTable: "Auditoriums",
                principalColumn: "AuditoriumId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ApprovedBy",
                schema: "dbo",
                table: "Bookings",
                column: "ApprovedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_CreatedBy",
                schema: "dbo",
                table: "Bookings",
                column: "CreatedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_ModifiedBy",
                schema: "dbo",
                table: "Bookings",
                column: "ModifiedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Users_UserId",
                schema: "dbo",
                table: "Bookings",
                column: "UserId",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
