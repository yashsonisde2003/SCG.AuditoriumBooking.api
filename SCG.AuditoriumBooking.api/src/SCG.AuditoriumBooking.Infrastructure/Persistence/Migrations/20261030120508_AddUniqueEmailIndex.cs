
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SCG.AuditoriumBooking.Infrastructure.Persistence.Migrations
{
    public partial class AddUniqueEmailIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "dbo",
                table: "Users",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                schema: "dbo",
                table: "Users");
        }
    }
}
