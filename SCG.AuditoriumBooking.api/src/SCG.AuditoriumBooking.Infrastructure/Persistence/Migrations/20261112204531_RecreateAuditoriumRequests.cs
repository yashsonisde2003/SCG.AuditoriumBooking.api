
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCG.AuditoriumBooking.Infrastructure.Persistence.Migrations
{
    public partial class RecreateAuditoriumRequests : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditoriumRequests",
                schema: "dbo",
                columns: table => new
                {
                    RequestId = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    AdminName = table.Column<string>(
                        type: "nvarchar(150)",
                        maxLength: 150,
                        nullable: false),

                    Email = table.Column<string>(
                        type: "nvarchar(256)",
                        maxLength: 256,
                        nullable: false),

                    ContactNumber = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false),

                    PasswordHash = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false),

                    AuditoriumName = table.Column<string>(
                        type: "nvarchar(150)",
                        maxLength: 150,
                        nullable: false),

                    Location = table.Column<string>(
                        type: "nvarchar(250)",
                        maxLength: 250,
                        nullable: true),

                    Capacity = table.Column<int>(
                        type: "int",
                        nullable: true),

                    Description = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: true),

                    Status = table.Column<string>(
                        type: "nvarchar(30)",
                        maxLength: 30,
                        nullable: false),

                    RequestedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false),

                    ReviewedByUserId = table.Column<int>(
                        type: "int",
                        nullable: true),

                    ReviewedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true),

                    Remarks = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_AuditoriumRequests",
                        x => x.RequestId);

                    table.ForeignKey(
                        name: "FK_AuditoriumRequests_Users_ReviewedByUserId",
                        column: x => x.ReviewedByUserId,
                        principalSchema: "dbo",
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_Email",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriumRequests_RequestedAt",
                schema: "dbo",
                table: "AuditoriumRequests",
                column: "RequestedAt");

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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditoriumRequests",
                schema: "dbo");
        }
    }
}
