using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocaAi.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class v71 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TopicClusterId",
                table: "Question",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TopicCluster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicCluster", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Question_TopicClusterId",
                table: "Question",
                column: "TopicClusterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Question_TopicCluster_TopicClusterId",
                table: "Question",
                column: "TopicClusterId",
                principalTable: "TopicCluster",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Question_TopicCluster_TopicClusterId",
                table: "Question");

            migrationBuilder.DropTable(
                name: "TopicCluster");

            migrationBuilder.DropIndex(
                name: "IX_Question_TopicClusterId",
                table: "Question");

            migrationBuilder.DropColumn(
                name: "TopicClusterId",
                table: "Question");
        }
    }
}
