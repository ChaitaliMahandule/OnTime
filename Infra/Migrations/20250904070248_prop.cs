using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class prop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "DoctorClinicSession",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "DoctorClinicSession",
                newName: "EndTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "DoctorClinicSession",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "DoctorClinicSession",
                newName: "EndDate");
        }
    }
}
