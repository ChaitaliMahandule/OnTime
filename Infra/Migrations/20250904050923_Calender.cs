using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class Calender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DoctorCalenders",
                columns: table => new
                {
                    DoctorCalenderID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorClinicSessionID = table.Column<long>(type: "bigint", nullable: false),
                    Fromdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Todate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorCalenders", x => x.DoctorCalenderID);
                    table.ForeignKey(
                        name: "FK_DoctorCalenders_DoctorClinicSession_DoctorClinicSessionID",
                        column: x => x.DoctorClinicSessionID,
                        principalTable: "DoctorClinicSession",
                        principalColumn: "DoctorClinicSessionID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorCalenders_DoctorClinicSessionID",
                table: "DoctorCalenders",
                column: "DoctorClinicSessionID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DoctorCalenders");
        }
    }
}
