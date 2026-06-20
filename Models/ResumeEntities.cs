using System;
using System.ComponentModel.DataAnnotations;

namespace PlacementAI.API.Models
{
    public class ResumeProfile
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string LinkedIn { get; set; } = string.Empty;
        public string GitHub { get; set; } = string.Empty;
        public string Education { get; set; } = string.Empty;
        public string Achievements { get; set; } = string.Empty;
        public string Publications { get; set; } = string.Empty;
    }

    public class ResumeSkill
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class ResumeProject
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string Complexity { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class ResumeExperience
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int Years { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class ResumeCertification
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public string CertificationName { get; set; } = string.Empty;
    }
}
