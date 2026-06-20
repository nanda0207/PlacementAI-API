using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class KeywordOccurrence
    {
        public string Keyword { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class MetricWithStatus
    {
        public int Value { get; set; }
        public string Status { get; set; } = string.Empty; // "On Track", "Could Improve", "Needs Work"
        public string TargetRange { get; set; } = string.Empty;
    }

    public class ProjectedImpactItem
    {
        public string Keyword { get; set; } = string.Empty;
        public int ScoreBoost { get; set; }
    }

    public class KeywordInjectionItem
    {
        public string Keyword { get; set; } = string.Empty;
        public string Context { get; set; } = string.Empty;
        public string Suggestion { get; set; } = string.Empty;
    }

    public class BulletRewriteItem
    {
        public string Before { get; set; } = string.Empty;
        public string After { get; set; } = string.Empty;
        public string AtsImpact { get; set; } = string.Empty;
    }

    public class RecommendedSectionItem
    {
        public string SectionName { get; set; } = string.Empty;
        public List<string> ContentBullets { get; set; } = new();
    }

    public class CompanySimResult
    {
        public string CompanyName { get; set; } = string.Empty;
        public int MatchPercentage { get; set; }
    }

    public class HeatmapItem
    {
        public string Keyword { get; set; } = string.Empty;
        public bool Found { get; set; }
    }

    public class ResumeScreenResult
    {
        public int CompletenessScore { get; set; }
        public bool HasContact { get; set; }
        public bool HasEducation { get; set; }
        public bool HasSkills { get; set; }
        public bool HasProjects { get; set; }
        public bool HasExperience { get; set; }
        public bool HasCertifications { get; set; }
        public bool HasAchievements { get; set; }
        public bool HasLinks { get; set; }
        public int ProjectQualityScore { get; set; }
        public string ProjectAnalysis { get; set; } = string.Empty;
        public string ExperienceAnalysis { get; set; } = string.Empty;
        public string CertificationAnalysis { get; set; } = string.Empty;
        public int ResumeQualityScore { get; set; }
        public List<string> ImprovementSuggestions { get; set; } = new();
        public string ResumeSummary { get; set; } = string.Empty;

        // Dynamic fields extracted from resume text
        public string CandidateName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string AcademicCGPA { get; set; } = string.Empty;
        public List<string> ParsedTechStack { get; set; } = new();
        public int CoreSectionsCount { get; set; }

        // ATS Specific fields
        public int ParsingScore { get; set; }
        public int KeywordScore { get; set; }
        public int FormatScore { get; set; }
        public int KeywordsFoundCount { get; set; }
        public int SkillsParsedCount { get; set; }
        public int ProjectsParsedCount { get; set; }
        public int EducationParsedCount { get; set; }
        public int RoleAtsScoreSe { get; set; }
        public int RoleAtsScoreBe { get; set; }
        public int RoleAtsScoreCe { get; set; }
        public List<string> MissingKeywords { get; set; } = new();
        public List<string> FoundKeywords { get; set; } = new();
        public List<string> AtsSuggestions { get; set; } = new();

        // New detailed audit fields
        public List<string> TopIssues { get; set; } = new();
        public List<string> QuickFixes { get; set; } = new();
        public List<string> MissingSections { get; set; } = new();
        public List<KeywordOccurrence> HardSkills { get; set; } = new();
        public List<KeywordOccurrence> SoftSkills { get; set; } = new();
        public List<KeywordOccurrence> ToolsPlatforms { get; set; } = new();
        public List<KeywordOccurrence> DomainTerms { get; set; } = new();
        public MetricWithStatus SentenceLength { get; set; } = new();
        public MetricWithStatus ReadingLevel { get; set; } = new();
        public MetricWithStatus SkillDensity { get; set; } = new();
        public MetricWithStatus Quantification { get; set; } = new();
        public List<string> OverusedBuzzwords { get; set; } = new();
        public List<string> WeakActionPhrases { get; set; } = new();
        public List<string> RedFlagsList { get; set; } = new();
        public List<KeywordInjectionItem> KeywordInjectionPlan { get; set; } = new();
        public List<BulletRewriteItem> BulletRewrites { get; set; } = new();
        public List<RecommendedSectionItem> RecommendedSections { get; set; } = new();
        public string ReviewMarkdown { get; set; } = string.Empty;

        // ATS 2.0 Simulation Fields
        public int AtsKeywordMatch { get; set; }
        public int AtsSemanticMatch { get; set; }
        public int AtsProjectRelevance { get; set; }
        public int AtsExperienceRelevance { get; set; }
        public int AtsSkillsCoverage { get; set; }
        public string RecruiterShortlistLikelihood { get; set; } = "Medium";
        public string RecruiterShortlistReason { get; set; } = string.Empty;
        public int SimGreenhouseCompatibility { get; set; }
        public int SimWorkdayCompatibility { get; set; }
        public int SimLeverCompatibility { get; set; }
        public string AtsReviewMarkdown { get; set; } = string.Empty;

        // 10-Layer Real ATS Architecture Specific Fields
        public int StructureScore { get; set; }
        public int KeywordMatchScore { get; set; }
        public int SkillMatchScore { get; set; }
        public int SemanticMatchScore { get; set; }
        public int ReadabilityScore { get; set; }
        public int ProjectsScore { get; set; }
        public int ExperienceScore { get; set; }
        public int CertificationsScore { get; set; }
        public List<string> RiskFactors { get; set; } = new();
        public string HiringRecommendation { get; set; } = string.Empty;
        public List<string> RolePredictions { get; set; } = new();
        public int JdMatchScore { get; set; }
        public int SkillAlignmentScore { get; set; }
        public int ExperienceAlignmentScore { get; set; }
        public int RecruiterShortlistProbability { get; set; }
        public int InterviewProbability { get; set; }
        public int PlacementReadinessScore { get; set; }
        public List<CompanySimResult> CompanySimulations { get; set; } = new();
        public List<HeatmapItem> Heatmap { get; set; } = new();
        public string RecruiterVerdict { get; set; } = string.Empty;
        public List<ProjectedImpactItem> ProjectedImpacts { get; set; } = new();

        // Enterprise Validation and Optimization Properties
        public int SkillsDetected { get; set; }
        public int ExperienceEntries { get; set; }
        public int EducationEntries { get; set; }
        public int ProjectsDetected { get; set; }
        public int CertificationsDetected { get; set; }
        public bool ParsingQualityLow { get; set; }
        public string OptimizedSummary { get; set; } = string.Empty;
        public string CurrentSummary { get; set; } = string.Empty;
    }
}
