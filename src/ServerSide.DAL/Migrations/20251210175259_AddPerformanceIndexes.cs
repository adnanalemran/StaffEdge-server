using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPerformanceIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WorkDays_IsActive",
                table: "WorkDays",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_WorkDays_Name",
                table: "WorkDays",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedAt",
                table: "Users",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Users_DepartmentId_IsActive",
                table: "Users",
                columns: new[] { "DepartmentId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsActive",
                table: "Users",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserRole",
                table: "Users",
                column: "UserRole");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserRole_IsActive",
                table: "Users",
                columns: new[] { "UserRole", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_CreatedAt",
                table: "Holidays",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_Date",
                table: "Holidays",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_Date_IsActive",
                table: "Holidays",
                columns: new[] { "Date", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_IsActive",
                table: "Holidays",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Genders_IsActive",
                table: "Genders",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_IsActive",
                table: "Departments",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_IsActive_Name",
                table: "Departments",
                columns: new[] { "IsActive", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Departments_Name",
                table: "Departments",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkDays_IsActive",
                table: "WorkDays");

            migrationBuilder.DropIndex(
                name: "IX_WorkDays_Name",
                table: "WorkDays");

            migrationBuilder.DropIndex(
                name: "IX_Users_CreatedAt",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_DepartmentId_IsActive",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_IsActive",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserRole",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_UserRole_IsActive",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Holidays_CreatedAt",
                table: "Holidays");

            migrationBuilder.DropIndex(
                name: "IX_Holidays_Date",
                table: "Holidays");

            migrationBuilder.DropIndex(
                name: "IX_Holidays_Date_IsActive",
                table: "Holidays");

            migrationBuilder.DropIndex(
                name: "IX_Holidays_IsActive",
                table: "Holidays");

            migrationBuilder.DropIndex(
                name: "IX_Genders_IsActive",
                table: "Genders");

            migrationBuilder.DropIndex(
                name: "IX_Departments_IsActive",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Departments_IsActive_Name",
                table: "Departments");

            migrationBuilder.DropIndex(
                name: "IX_Departments_Name",
                table: "Departments");
        }
    }
}

