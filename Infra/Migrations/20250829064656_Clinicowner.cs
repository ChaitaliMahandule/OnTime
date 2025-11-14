using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class Clinicowner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ClinicOwner",
                columns: new[] { "ClinicOwnerID", "ClinicID", "EmailID", "FirstName", "Gender", "LastName", "MobileNo", "Password" },
                values: new object[] { 1L, 1L, "Chaitali@gmail.com", "Chaitali", "Female", "Mahandule", "9078563490", "abcd" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ClinicOwner",
                keyColumn: "ClinicOwnerID",
                keyValue: 1L);
        }
    }
}
