using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class ClinicDoctor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "ClinicID",
                table: "doctors",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_doctors_ClinicID",
                table: "doctors",
                column: "ClinicID");

            migrationBuilder.AddForeignKey(
                name: "FK_doctors_Clinics_ClinicID",
                table: "doctors",
                column: "ClinicID",
                principalTable: "Clinics",
                principalColumn: "ClinicID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_doctors_Clinics_ClinicID",
                table: "doctors");

            migrationBuilder.DropIndex(
                name: "IX_doctors_ClinicID",
                table: "doctors");

            migrationBuilder.DropColumn(
                name: "ClinicID",
                table: "doctors");
        }
    }
}
