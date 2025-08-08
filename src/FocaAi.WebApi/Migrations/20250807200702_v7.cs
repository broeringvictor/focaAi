using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocaAi.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class v7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Question_FlashCard_FlashCardId",
                table: "Question");

            migrationBuilder.DropIndex(
                name: "IX_Question_FlashCardId",
                table: "Question");

            migrationBuilder.DropColumn(
                name: "FlashCardId",
                table: "Question");

            migrationBuilder.AlterColumn<Guid>(
                name: "ExamId",
                table: "Question",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "QuestionId",
                table: "FlashCard",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FlashCardQuestion",
                columns: table => new
                {
                    FlashCardsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlashCardQuestion", x => new { x.FlashCardsId, x.QuestionsId });
                    table.ForeignKey(
                        name: "FK_FlashCardQuestion_FlashCard_FlashCardsId",
                        column: x => x.FlashCardsId,
                        principalTable: "FlashCard",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FlashCardQuestion_Question_QuestionsId",
                        column: x => x.QuestionsId,
                        principalTable: "Question",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FlashCard_QuestionId",
                table: "FlashCard",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_FlashCardQuestion_QuestionsId",
                table: "FlashCardQuestion",
                column: "QuestionsId");

            migrationBuilder.AddForeignKey(
                name: "FK_FlashCard_Question_QuestionId",
                table: "FlashCard",
                column: "QuestionId",
                principalTable: "Question",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FlashCard_Question_QuestionId",
                table: "FlashCard");

            migrationBuilder.DropTable(
                name: "FlashCardQuestion");

            migrationBuilder.DropIndex(
                name: "IX_FlashCard_QuestionId",
                table: "FlashCard");

            migrationBuilder.DropColumn(
                name: "QuestionId",
                table: "FlashCard");

            migrationBuilder.AlterColumn<Guid>(
                name: "ExamId",
                table: "Question",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "FlashCardId",
                table: "Question",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Question_FlashCardId",
                table: "Question",
                column: "FlashCardId");

            migrationBuilder.AddForeignKey(
                name: "FK_Question_FlashCard_FlashCardId",
                table: "Question",
                column: "FlashCardId",
                principalTable: "FlashCard",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
