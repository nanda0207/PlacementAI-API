using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace PlacementAI.API.Models
{
    public class ResumeExtractedData
    {
        public string CandidateName { get; set; } = string.Empty;
        public List<string> Skills { get; set; } = new();
        public List<string> Frameworks { get; set; } = new();
        public List<string> CloudAndDevOps { get; set; } = new();
        public List<string> Certifications { get; set; } = new();
        public List<ProjectIntelligence> Projects { get; set; } = new();
        public int ProjectsCount => Projects.Count;
        public int ExperienceYears { get; set; }
        public List<string> Experience { get; set; } = new();
        public int ConfidenceScore { get; set; } = 100;
        
        public CandidateProfile Profile { get; set; } = new();
        public List<DetectedCareerPath> CareerPaths { get; set; } = new();
    }

    public class DetectedCareerPath
    {
        public string Role { get; set; } = string.Empty;
        public int MatchPercentage { get; set; }
    }

    public class InterviewQuestion
    {
        public string Question { get; set; } = string.Empty;
        public int Confidence { get; set; }
    }

    public class ProjectIntelligence
    {
        public string ProjectName { get; set; } = string.Empty;
        public string Complexity { get; set; } = "Basic";
        public string Domain { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public List<string> SkillsDerived { get; set; } = new();
        public string IndustryRelevance { get; set; } = "Medium";
    }

    public class CandidateProfile
    {
        public string CandidateType { get; set; } = "Software Engineer";
        public string ExperienceLevel { get; set; } = "Fresher";
        public List<string> StrengthAreas { get; set; } = new();
        public List<string> WeakAreas { get; set; } = new();
    }

    public class EvidenceStoreItem
    {
        public string Skill { get; set; } = string.Empty;
        public int Confidence { get; set; } = 0;
        public List<string> Evidence { get; set; } = new();
    }

    public class RoleRequirements
    {
        public string RoleName { get; set; } = string.Empty;
        public List<string> Programming { get; set; } = new();
        public List<string> Cloud { get; set; } = new();
        public List<string> DevOps { get; set; } = new();
        public List<string> Architecture { get; set; } = new();
        public List<string> CoreConcepts { get; set; } = new();
    }

    public class GapCategory
    {
        public string CategoryName { get; set; } = string.Empty;
        public List<string> MissingSkills { get; set; } = new();
        public List<string> ModerateSkills { get; set; } = new();
        public List<string> StrongSkills { get; set; } = new();
    }

    public class MatchingEngineResult
    {
        public int MatchScore { get; set; }
        public int AtsScore { get; set; }
        public List<string> SkillsFound { get; set; } = new();
        public List<string> SkillsMissing { get; set; } = new();
        public List<GapCategory> GapCategories { get; set; } = new();
        public List<string> RecommendedRoles { get; set; } = new();
        public List<string> RecommendedCompanies { get; set; } = new();
    }
}
