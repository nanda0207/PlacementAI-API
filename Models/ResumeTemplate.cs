using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class ResumeTemplate
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Layout key: "center" | "left" | "sidebar" | "academic" | "minimal" | "data" | "product" | "google"
        public string HeaderLayout { get; set; } = "center";

        // Comma-separated ordered section list
        public string Sections { get; set; } = "summary,education,skills,experience,projects,certifications";

        // JSON: { "primaryColor": "#2563EB", "font": "Inter", "accentStyle": "underline" }
        public string ThemeJson { get; set; } = "{}";

        public bool IsATSFriendly { get; set; } = true;
        public bool HasSidebar { get; set; } = false;

        // Hex color for the template card preview
        public string PreviewColor { get; set; } = "#0F172A";

        // Tags shown on the card e.g. "ATS Friendly,Popular"
        public string Tags { get; set; } = string.Empty;

        public string HtmlLayout { get; set; } = string.Empty;
        public string CssLayout { get; set; } = string.Empty;
        public string JsonSchema { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
