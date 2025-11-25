using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DictionaryWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class RestricDeletions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Definition_Language_LanguageId",
                table: "Definition");

            migrationBuilder.DropForeignKey(
                name: "FK_Definition_Word_WordId",
                table: "Definition");

            migrationBuilder.DropForeignKey(
                name: "FK_Translation_Language_LanguageId",
                table: "Translation");

            migrationBuilder.DropForeignKey(
                name: "FK_Translation_Word_WordId",
                table: "Translation");

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_Language_LanguageId",
                table: "Definition",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_Word_WordId",
                table: "Definition",
                column: "WordId",
                principalTable: "Word",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Translation_Language_LanguageId",
                table: "Translation",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Translation_Word_WordId",
                table: "Translation",
                column: "WordId",
                principalTable: "Word",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Definition_Language_LanguageId",
                table: "Definition");

            migrationBuilder.DropForeignKey(
                name: "FK_Definition_Word_WordId",
                table: "Definition");

            migrationBuilder.DropForeignKey(
                name: "FK_Translation_Language_LanguageId",
                table: "Translation");

            migrationBuilder.DropForeignKey(
                name: "FK_Translation_Word_WordId",
                table: "Translation");

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_Language_LanguageId",
                table: "Definition",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Definition_Word_WordId",
                table: "Definition",
                column: "WordId",
                principalTable: "Word",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Translation_Language_LanguageId",
                table: "Translation",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Translation_Word_WordId",
                table: "Translation",
                column: "WordId",
                principalTable: "Word",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
