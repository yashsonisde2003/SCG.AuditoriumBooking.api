using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCG.AuditoriumBooking.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditoriumRequestWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoriums_Users_CreatedBy",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoriums_Users_ModifiedBy",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_CreatedAt",
                schema: "dbo",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserId",
                schema: "dbo",
                table: "AuditLogs");

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                schema: "dbo",
                table: "Auditoriums",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "ImagePath1",
                schema: "dbo",
                table: "Auditoriums",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath2",
                schema: "dbo",
                table: "Auditoriums",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                schema: "dbo",
                table: "AuditLogs",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.CreateTable(
                name: "AuditoriumRequests",
                schema: "dbo",
                columns: table => new
                {
                    RequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImagePath1 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ImagePath2 = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RequestedByUserId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditoriumRequests", x => x.RequestId);
                    table.ForeignKey(
                        name: "FK_AuditoriumRequests_Users_RequestedByUserId",
                        column: x => x.RequestedByUserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditoriumRequests_Users_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Auditoriums_AdminId",
                schema: "dbo",
                table: "Auditoriums",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_RequestedAt",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "RequestedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_RequestedByUserId",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "RequestedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_ReviewedByUserId",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "ReviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_Status",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoriums_Users_AdminId",
                schema: "dbo",
                table: "Auditoriums",
                column: "AdminId",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoriums_Users_CreatedBy",
                schema: "dbo",
                table: "Auditoriums",
                column: "CreatedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoriums_Users_ModifiedBy",
                schema: "dbo",
                table: "Auditoriums",
                column: "ModifiedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditoriums_Users_AdminId",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoriums_Users_CreatedBy",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropForeignKey(
                name: "FK_Auditoriums_Users_ModifiedBy",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropTable(
                name: "AuditoriumRequests",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Auditoriums_AdminId",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropColumn(
                name: "AdminId",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropColumn(
                name: "ImagePath1",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.DropColumn(
                name: "ImagePath2",
                schema: "dbo",
                table: "Auditoriums");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                schema: "dbo",
                table: "AuditLogs",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CreatedAt",
                schema: "dbo",
                table: "AuditLogs",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                schema: "dbo",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoriums_Users_CreatedBy",
                schema: "dbo",
                table: "Auditoriums",
                column: "CreatedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Auditoriums_Users_ModifiedBy",
                schema: "dbo",
                table: "Auditoriums",
                column: "ModifiedBy",
                principalSchema: "dbo",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
