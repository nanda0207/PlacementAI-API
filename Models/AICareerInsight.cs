using System;
using System.ComponentModel.DataAnnotations;

namespace PlacementAI.API.Models
{
    public class AICareerInsight
    {
        [Key]
        public Guid StudentId { get; set; }
        public string CareerMatch { get; set; } = string.Empty;
        public string SalaryRange { get; set; } = string.Empty;
        public int PlacementReadiness { get; set; }
        public string MissingSkills { get; set; } = string.Empty; // JSON list of missing skills
        public string RecommendedPaths { get; set; } = string.Empty; // JSON list of path objects
        public string AIAdvice { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
