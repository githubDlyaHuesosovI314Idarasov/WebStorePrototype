using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddedAddressInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address_PostalCode",
                table: "Locations",
                newName: "Address_Street_PostalCode");

            migrationBuilder.RenameColumn(
                name: "Address_City",
                table: "Locations",
                newName: "Address_Street_City");

            migrationBuilder.RenameColumn(
                name: "Address_Street",
                table: "Locations",
                newName: "Address_Street_Suburb");

            migrationBuilder.AlterColumn<string>(
                name: "Address_Street_PostalCode",
                table: "Locations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Address_Street_City",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "Address_City_Country",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_City_District",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_City_Name",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_City_PostalCode",
                table: "Locations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_City_State",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_Street_Name",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address_Street_State",
                table: "Locations",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address_City_Country",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_City_District",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_City_Name",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_City_PostalCode",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_City_State",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_Street_Name",
                table: "Locations");

            migrationBuilder.DropColumn(
                name: "Address_Street_State",
                table: "Locations");

            migrationBuilder.RenameColumn(
                name: "Address_Street_PostalCode",
                table: "Locations",
                newName: "Address_PostalCode");

            migrationBuilder.RenameColumn(
                name: "Address_Street_City",
                table: "Locations",
                newName: "Address_City");

            migrationBuilder.RenameColumn(
                name: "Address_Street_Suburb",
                table: "Locations",
                newName: "Address_Street");

            migrationBuilder.AlterColumn<string>(
                name: "Address_PostalCode",
                table: "Locations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Address_City",
                table: "Locations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);
        }
    }
}
