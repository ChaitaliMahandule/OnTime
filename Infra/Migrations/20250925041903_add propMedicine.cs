using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class addpropMedicine : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MedicineID",
                table: "PrescriptionMedicine",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AlterColumn<int>(
                name: "PaymentMode",
                table: "BookedAppPayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionMedicine_MedicineID",
                table: "PrescriptionMedicine",
                column: "MedicineID");

            migrationBuilder.AddForeignKey(
                name: "FK_PrescriptionMedicine_Medicine_MedicineID",
                table: "PrescriptionMedicine",
                column: "MedicineID",
                principalTable: "Medicine",
                principalColumn: "MedicineID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrescriptionMedicine_Medicine_MedicineID",
                table: "PrescriptionMedicine");

            migrationBuilder.DropIndex(
                name: "IX_PrescriptionMedicine_MedicineID",
                table: "PrescriptionMedicine");

            migrationBuilder.DropColumn(
                name: "MedicineID",
                table: "PrescriptionMedicine");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentMode",
                table: "BookedAppPayment",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
