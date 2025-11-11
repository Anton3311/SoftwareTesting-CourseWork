using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DictionaryWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWordGender : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Word");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Gender",
                table: "Word",
                type: "INTEGER",
                nullable: true);
        }
    }
}
