using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StaffEdge.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddNewColumnToProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateEnd",
                table: "Holidays");

            migrationBuilder.RenameColumn(
                name: "DateStart",
                table: "Holidays",
                newName: "Date");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Holidays",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Holidays");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Holidays",
                newName: "DateStart");

            migrationBuilder.AddColumn<DateTime>(
                name: "DateEnd",
                table: "Holidays",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
