using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlacementAI.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAICareerInsights : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AICareerInsights",
                columns: table => new
                {
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    CareerMatch = table.Column<string>(type: "text", nullable: false),
                    SalaryRange = table.Column<string>(type: "text", nullable: false),
                    PlacementReadiness = table.Column<int>(type: "integer", nullable: false),
                    MissingSkills = table.Column<string>(type: "text", nullable: false),
                    RecommendedPaths = table.Column<string>(type: "text", nullable: false),
                    AIAdvice = table.Column<string>(type: "text", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AICareerInsights", x => x.StudentId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AICareerInsights");
        }
    }
}
