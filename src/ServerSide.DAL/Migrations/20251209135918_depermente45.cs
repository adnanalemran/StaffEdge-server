using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixDepartmentColumnNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "managerId",
                table: "Department",
                newName: "ManagerId");

            migrationBuilder.RenameColumn(
                name: "isActive",
                table: "Department",
                newName: "IsActive");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ManagerId",
                table: "Department",
                newName: "managerId");

            migrationBuilder.RenameColumn(
                name: "IsActive",
                table: "Department",
                newName: "isActive");
        }
    }
}

