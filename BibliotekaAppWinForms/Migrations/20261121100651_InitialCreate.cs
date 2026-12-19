using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotekaAppWinForms.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arenda_books_booksId",
                table: "Arenda");

            migrationBuilder.DropIndex(
                name: "IX_Arenda_booksId",
                table: "Arenda");

            migrationBuilder.DropColumn(
                name: "booksId",
                table: "Arenda");

            migrationBuilder.CreateIndex(
                name: "IX_Arenda_BookId",
                table: "Arenda",
                column: "BookId");

            migrationBuilder.AddForeignKey(
                name: "FK_Arenda_books_BookId",
                table: "Arenda",
                column: "BookId",
                principalTable: "books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Arenda_books_BookId",
                table: "Arenda");

            migrationBuilder.DropIndex(
                name: "IX_Arenda_BookId",
                table: "Arenda");

            migrationBuilder.AddColumn<int>(
                name: "booksId",
                table: "Arenda",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Arenda_booksId",
                table: "Arenda",
                column: "booksId");

            migrationBuilder.AddForeignKey(
                name: "FK_Arenda_books_booksId",
                table: "Arenda",
                column: "booksId",
                principalTable: "books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
