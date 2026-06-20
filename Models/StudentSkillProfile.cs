using System;

namespace PlacementAI.API.Models
{
    public class StudentSkillProfile
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public int ResumeScore { get; set; }
        public int AssessmentScore { get; set; }
        public int InterviewScore { get; set; }
        public int CertificationScore { get; set; }
        public int FinalSkillScore { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
