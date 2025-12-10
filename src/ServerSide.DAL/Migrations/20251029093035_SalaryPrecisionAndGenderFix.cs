using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerSide.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SalaryPrecisionAndGenderFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Fix Salary precision - redundant Gender operations were already applied in previous migrations
            // Using conditional SQL to make it idempotent
            migrationBuilder.Sql(@"
                -- Update Salary column precision if it doesn't already have it
                IF EXISTS (SELECT 1 FROM sys.columns 
                           WHERE object_id = OBJECT_ID(N'[Users]') 
                           AND name = 'Salary'
                           AND TYPE_NAME(system_type_id) = 'decimal')
                BEGIN
                    DECLARE @currentPrecision INT, @currentScale INT;
                    SELECT @currentPrecision = precision, @currentScale = scale
                    FROM sys.columns 
                    WHERE object_id = OBJECT_ID(N'[Users]') AND name = 'Salary';
                    
                    IF @currentPrecision != 18 OR @currentScale != 2
                    BEGIN
                        ALTER TABLE [Users] ALTER COLUMN [Salary] decimal(18,2) NULL;
                    END
                END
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

