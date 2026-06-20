using System;

namespace PlacementAI.API.Models
{
    public class StudyMaterial
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty; // "Aptitude" | "Coding" | "Technical"
        public string Category { get; set; } = string.Empty; // "Previous Papers" | "Formula Sheets" | "Company Prep"
        public string FilePath { get; set; } = string.Empty; // URL to download the file
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
