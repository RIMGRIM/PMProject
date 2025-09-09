using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PMProject.Data.Migrations.FinishDB
{
    /// <inheritdoc />
    public partial class InitFinishDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "F20250815",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Account = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SpendDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_F20250815", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_F20250815_Account_SpendDate",
                table: "F20250815",
                columns: new[] { "Account", "SpendDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "F20250815");
        }
    }
}
