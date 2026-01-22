using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveTypes");

            migrationBuilder.RenameColumn(
                name: "LeaveTypeId",
                table: "UserLeaveBalances",
                newName: "LeaveBalanceId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLeaveBalances_UserId_LeaveTypeId",
                table: "UserLeaveBalances",
                newName: "IX_UserLeaveBalances_UserId_LeaveBalanceId");

            migrationBuilder.RenameColumn(
                name: "LeaveTypeId",
                table: "Leaves",
                newName: "LeaveBalanceId");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_LeaveTypeId",
                table: "Leaves",
                newName: "IX_Leaves_LeaveBalanceId");

            migrationBuilder.CreateTable(
                name: "LeaveBalances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Days = table.Column<int>(type: "int", nullable: false),
                    MaxDays = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveBalances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveBalances_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveBalances_Name",
                table: "LeaveBalances",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveBalances_UserId",
                table: "LeaveBalances",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeaveBalances");

            migrationBuilder.RenameColumn(
                name: "LeaveBalanceId",
                table: "UserLeaveBalances",
                newName: "LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_UserLeaveBalances_UserId_LeaveBalanceId",
                table: "UserLeaveBalances",
                newName: "IX_UserLeaveBalances_UserId_LeaveTypeId");

            migrationBuilder.RenameColumn(
                name: "LeaveBalanceId",
                table: "Leaves",
                newName: "LeaveTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Leaves_LeaveBalanceId",
                table: "Leaves",
                newName: "IX_Leaves_LeaveTypeId");

            migrationBuilder.CreateTable(
                name: "LeaveTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Days = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MaxDays = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveTypes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypes_Name",
                table: "LeaveTypes",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTypes_UserId",
                table: "LeaveTypes",
                column: "UserId");
        }
    }
}
