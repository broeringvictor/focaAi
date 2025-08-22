using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocaAi.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FlashCard_SubjectsId",
                table: "FlashCard");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "FlashCard",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FlashCard",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "FlashCard",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_FlashCard_SubjectsId_CreatedAt",
                table: "FlashCard",
                columns: new[] { "SubjectsId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_FlashCard_SubjectsId_Title",
                table: "FlashCard",
                columns: new[] { "SubjectsId", "Title" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FlashCard_SubjectsId_CreatedAt",
                table: "FlashCard");

            migrationBuilder.DropIndex(
                name: "IX_FlashCard_SubjectsId_Title",
                table: "FlashCard");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FlashCard");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "FlashCard");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "FlashCard",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlashCard_SubjectsId",
                table: "FlashCard",
                column: "SubjectsId");
        }
    }
}
