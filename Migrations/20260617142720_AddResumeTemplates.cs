using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlacementAI.API.Migrations
{
    /// <inheritdoc />
    public partial class AddResumeTemplates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ResumeTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Category = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    HeaderLayout = table.Column<string>(type: "text", nullable: false),
                    Sections = table.Column<string>(type: "text", nullable: false),
                    ThemeJson = table.Column<string>(type: "text", nullable: false),
                    IsATSFriendly = table.Column<bool>(type: "boolean", nullable: false),
                    HasSidebar = table.Column<bool>(type: "boolean", nullable: false),
                    PreviewColor = table.Column<string>(type: "text", nullable: false),
                    Tags = table.Column<string>(type: "text", nullable: false),
                    HtmlLayout = table.Column<string>(type: "text", nullable: false),
                    CssLayout = table.Column<string>(type: "text", nullable: false),
                    JsonSchema = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResumeTemplates", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResumeTemplates");
        }
    }
}
