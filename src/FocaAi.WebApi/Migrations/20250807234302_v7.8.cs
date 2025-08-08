using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FocaAi.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class v78 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AreaDoDireitoId",
                table: "TopicCluster",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AreaDoDireitoId",
                table: "TopicCluster");
        }
    }
}
