using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ElevateWorkforcePortal.Migrations
{
    /// <inheritdoc />
    public partial class MakeCompanyNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_AspNetUsers_CompanyId",
                table: "Jobs");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyId",
                table: "Jobs",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_AspNetUsers_CompanyId",
                table: "Jobs",
                column: "CompanyId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Jobs_AspNetUsers_CompanyId",
                table: "Jobs");

            migrationBuilder.AlterColumn<string>(
                name: "CompanyId",
                table: "Jobs",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Jobs_AspNetUsers_CompanyId",
                table: "Jobs",
                column: "CompanyId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
