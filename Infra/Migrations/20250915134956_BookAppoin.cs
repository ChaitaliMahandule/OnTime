using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class BookAppoin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartDate",
                table: "BookedAppointments",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "EndDate",
                table: "BookedAppointments",
                newName: "EndTime");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "BookedAppointments",
                newName: "StartDate");

            migrationBuilder.RenameColumn(
                name: "EndTime",
                table: "BookedAppointments",
                newName: "EndDate");
        }
    }
}
