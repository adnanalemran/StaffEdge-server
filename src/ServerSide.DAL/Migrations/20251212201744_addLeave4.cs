using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class addLeave4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Leaves_LeaveId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_LeaveId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LeaveId",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LeaveId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_LeaveId",
                table: "Users",
                column: "LeaveId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Leaves_LeaveId",
                table: "Users",
                column: "LeaveId",
                principalTable: "Leaves",
                principalColumn: "Id");
        }
    }
}
