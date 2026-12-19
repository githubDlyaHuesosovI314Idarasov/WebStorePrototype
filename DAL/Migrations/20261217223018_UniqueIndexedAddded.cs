using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class UniqueIndexedAddded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Address_HouseNumber",
                table: "Locations",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<string>(
                name: "Address_City_PlaceId",
                table: "Locations",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Address_LocalityType",
                table: "Locations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "AnonymousId",
                table: "FavoriteProducts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAt",
                table: "FavoriteProducts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AnonymousId",
                table: "ComparedProducts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAt",
                table: "ComparedProducts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "AnonymousId",
                table: "CartProducts",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastSeenAt",
                table: "CartProducts",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "CartProducts",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteProducts_AnonymousId_ProductId",
                table: "FavoriteProducts",
                columns: new[] { "AnonymousId", "ProductId" },
                unique: true,
                filter: "\"AnonymousId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteProducts_UserId_ProductId",
                table: "FavoriteProducts",
                columns: new[] { "UserId", "ProductId" },
                unique: true,
                filter: "\"UserId\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_FavoriteProducts_Owner",
                table: "FavoriteProducts",
                sql: "(\"UserId\" IS NOT NULL) <> (\"AnonymousId\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_ComparedProducts_AnonymousId_ProductId",
                table: "ComparedProducts",
                columns: new[] { "AnonymousId", "ProductId" },
                unique: true,
                filter: "\"AnonymousId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ComparedProducts_UserId_ProductId",
                table: "ComparedProducts",
                columns: new[] { "UserId", "ProductId" },
                unique: true,
                filter: "\"UserId\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_ComparedProducts_Owner",
                table: "ComparedProducts",
                sql: "(\"UserId\" IS NOT NULL) <> (\"AnonymousId\" IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_CartProducts_AnonymousId_ProductId",
                table: "CartProducts",
                columns: new[] { "AnonymousId", "ProductId" },
                unique: true,
                filter: "\"AnonymousId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CartProducts_UserId_ProductId",
                table: "CartProducts",
                columns: new[] { "UserId", "ProductId" },
                unique: true,
                filter: "\"UserId\" IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CartProducts_Owner",
                table: "CartProducts",
                sql: "(\"UserId\" IS NOT NULL) <> (\"AnonymousId\" IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FavoriteProducts_AnonymousId_ProductId",
                table: "FavoriteProducts");

            migrationBuilder.DropIndex(
                name: "IX_FavoriteProducts_UserId_ProductId",
                table: "FavoriteProducts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_FavoriteProducts_Owner",
                table: "FavoriteProducts");

            migrationBuilder.DropIndex(
                name: "IX_ComparedProducts_AnonymousId_ProductId",
                table: "ComparedProducts");

            migrationBuilder.DropIndex(
                name: "IX_ComparedProducts_UserId_ProductId",
                table: "ComparedProducts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_ComparedProducts_Owner",
                table: "ComparedProducts");

            migrationBuilder.DropIndex(
                name: "IX_CartProducts_AnonymousId_ProductId",
                table: "CartProducts");

            migrationBuilder.DropIndex(
                name: "IX_CartProducts_UserId_ProductId",
                table: "CartProducts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CartProducts_Owner",
                table: "CartProducts");

            migrationBuilder.DropColumn(
                name: "Address_City_PlaceId",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_LocalityType",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "AnonymousId",
                table: "FavoriteProducts");

            migrationBuilder.DropColumn(
                name: "LastSeenAt",
                table: "FavoriteProducts");

            migrationBuilder.DropColumn(
                name: "AnonymousId",
                table: "ComparedProducts");

            migrationBuilder.DropColumn(
                name: "LastSeenAt",
                table: "ComparedProducts");

            migrationBuilder.DropColumn(
                name: "AnonymousId",
                table: "CartProducts");

            migrationBuilder.DropColumn(
                name: "LastSeenAt",
                table: "CartProducts");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "CartProducts");

            migrationBuilder.AlterColumn<int>(
                name: "Address_HouseNumber",
                table: "Locations",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
