using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class editetfields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LastSeenAt",
                table: "FavoriteProducts",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "LastSeenAt",
                table: "ComparedProducts",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "LastSeenAt",
                table: "CartProducts",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "FavoriteProducts",
                newName: "LastSeenAt");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "ComparedProducts",
                newName: "LastSeenAt");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "CartProducts",
                newName: "LastSeenAt");
        }
    }
}
