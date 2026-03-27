using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElevateWorkforcePortal.Migrations
{
    /// <inheritdoc />
    public partial class AddResumePathToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ApplicationStatusAudits",
                newName: "ApplicationStatusAuditId");

            migrationBuilder.AddColumn<string>(
                name: "ResumePath",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResumePath",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ApplicationStatusAuditId",
                table: "ApplicationStatusAudits",
                newName: "Id");
        }
    }
}
