using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaAppWinForms.Migrations
{
    /// <inheritdoc />
    public partial class FixArendaForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arenda_employees_employeesid",
                table: "Arenda");

            migrationBuilder.DropColumn(
                name: "employeeId",
                table: "Arenda");

            migrationBuilder.RenameColumn(
                name: "employeesid",
                table: "Arenda",
                newName: "employeesId");

            migrationBuilder.RenameIndex(
                name: "IX_Arenda_employeesid",
                table: "Arenda",
                newName: "IX_Arenda_employeesId");

            migrationBuilder.AddForeignKey(
                name: "FK_Arenda_employees_employeesId",
                table: "Arenda",
                column: "employeesId",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arenda_employees_employeesId",
                table: "Arenda");

            migrationBuilder.RenameColumn(
                name: "employeesId",
                table: "Arenda",
                newName: "employeesid");

            migrationBuilder.RenameIndex(
                name: "IX_Arenda_employeesId",
                table: "Arenda",
                newName: "IX_Arenda_employeesid");

            migrationBuilder.AddColumn<int>(
                name: "employeeId",
                table: "Arenda",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Arenda_employees_employeesid",
                table: "Arenda",
                column: "employeesid",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
