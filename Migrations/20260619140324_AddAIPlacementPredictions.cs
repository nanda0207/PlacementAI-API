using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlacementAI.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAIPlacementPredictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ai_placement_predictions",
                columns: table => new
                {
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlacementProbability = table.Column<int>(type: "integer", nullable: false),
                    EstimatedPackage = table.Column<string>(type: "text", nullable: false),
                    TopDomain = table.Column<string>(type: "text", nullable: false),
                    ProfileHealth = table.Column<string>(type: "text", nullable: false),
                    RiskFactorsJson = table.Column<string>(type: "text", nullable: false),
                    MarketDemandJson = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_placement_predictions", x => x.StudentId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ai_placement_predictions");
        }
    }
}
