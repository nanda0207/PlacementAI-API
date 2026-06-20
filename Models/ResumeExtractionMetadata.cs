using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class ResumeExtractionMetadata
    {
        public List<string> SkillsFound { get; set; } = new();
        public List<string> MissingSkills { get; set; } = new();
        public List<ExperienceBlock> Experiences { get; set; } = new();
        public int QuantifiedImpactCount { get; set; }
        public bool HasContactInfo { get; set; }
        public bool HasProfessionalEmail { get; set; }
    }

    public class ExperienceBlock
    {
        public string RawText { get; set; } = string.Empty;
        public string DateRangeString { get; set; } = string.Empty;
    }
}
