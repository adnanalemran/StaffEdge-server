using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLeaveBalanceStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Add new columns first
            migrationBuilder.AddColumn<int>(
                name: "TotalDays",
                table: "LeaveBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UsedDays",
                table: "LeaveBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AvailableDay",
                table: "LeaveBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Copy existing Days value to TotalDays
            migrationBuilder.Sql("UPDATE LeaveBalances SET TotalDays = Days, AvailableDay = Days");

            // Drop the old Days column
            migrationBuilder.DropColumn(
                name: "Days",
                table: "LeaveBalances");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Add back Days column
            migrationBuilder.AddColumn<int>(
                name: "Days",
                table: "LeaveBalances",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // Copy TotalDays back to Days
            migrationBuilder.Sql("UPDATE LeaveBalances SET Days = TotalDays");

            // Drop new columns
            migrationBuilder.DropColumn(
                name: "AvailableDay",
                table: "LeaveBalances");

            migrationBuilder.DropColumn(
                name: "UsedDays",
                table: "LeaveBalances");

            migrationBuilder.DropColumn(
                name: "TotalDays",
                table: "LeaveBalances");
        }
    }
}
