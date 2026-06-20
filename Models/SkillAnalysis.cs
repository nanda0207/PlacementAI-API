using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class SkillAnalysis
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public List<string> IdentifiedGaps { get; set; } = new();
        public List<string> RecommendedCourses { get; set; } = new();
        public double GapPercentage { get; set; }
        public string CareerRoadmap { get; set; } = string.Empty; // Markdown or JSON representation
        public DateTime LastAnalyzed { get; set; } = DateTime.UtcNow;
    }
}
