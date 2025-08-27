using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocaAi.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class v12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AlternativeD",
                table: "Question",
                type: "NVARCHAR(2500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(1000)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeC",
                table: "Question",
                type: "NVARCHAR(2500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(1000)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeB",
                table: "Question",
                type: "NVARCHAR(2500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(1000)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeA",
                table: "Question",
                type: "NVARCHAR(2500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(1000)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "AlternativeD",
                table: "Question",
                type: "NVARCHAR(1000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2500)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeC",
                table: "Question",
                type: "NVARCHAR(1000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2500)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeB",
                table: "Question",
                type: "NVARCHAR(1000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2500)");

            migrationBuilder.AlterColumn<string>(
                name: "AlternativeA",
                table: "Question",
                type: "NVARCHAR(1000)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "NVARCHAR(2500)");
        }
    }
}
