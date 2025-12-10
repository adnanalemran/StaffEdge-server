using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration is redundant - all operations were already applied in migration 20251029092822_AddGenderAndUserRelation
            // Making it a no-op migration using conditional SQL
            migrationBuilder.Sql(@"
                -- This migration is intentionally empty as all operations were already applied
                -- in the previous migration 20251029092822_AddGenderAndUserRelation
                SELECT 1;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Genders_GenderId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "Genders");

            migrationBuilder.DropIndex(
                name: "IX_Users_GenderId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "GenderId",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}

