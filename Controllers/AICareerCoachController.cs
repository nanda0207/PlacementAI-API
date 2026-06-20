using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;

namespace PlacementAI.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AICareerCoachController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AICareerCoachController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("insights")]
        public async Task<IActionResult> GetInsights()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound("Student not found.");

            // Check details of Resume, Assessment and Mock Interview completions
            var resumes = await _context.Resumes.Where(r => r.StudentId == student.Id).ToListAsync();
            var hasResume = resumes.Any();
            var latestResume = resumes.OrderByDescending(r => r.UploadedAt).FirstOrDefault();

            var dbProfiles = await _context.StudentSkillProfiles.Where(p => p.StudentId == student.Id).ToListAsync();
            var hasAssessment = dbProfiles.Any(p => p.AssessmentScore > 0);

            var interviews = await _context.InterviewSessions
                .Where(i => i.StudentId == student.Id && i.Status == "Completed")
                .ToListAsync();
            var hasMockInterview = interviews.Any();

            // Always calculate insights; use actual data if available, or high-quality defaults/fallbacks otherwise.
            bool isFallback = !hasResume || !hasAssessment || !hasMockInterview;

            // Calculate skill scores dynamically
            var parsedTextLower = (latestResume?.ParsedText ?? "").ToLower();

            // 1. DSA
            bool hasDsaResume = parsedTextLower.Contains("dsa") || parsedTextLower.Contains("algorithm") || 
                                parsedTextLower.Contains("data structure") || parsedTextLower.Contains("c++") || 
                                parsedTextLower.Contains("java") || parsedTextLower.Contains("problem solving");
            double dsaResumeScore = hasDsaResume ? 90 : 65;

            var dsaProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("dsa") || 
                                                           p.SkillName.ToLower().Contains("data structure"));
            double dsaAssessScore = dsaProfile != null ? (dsaProfile.AssessmentScore * 2.5) : 78;
            
            var techInterviews = interviews.Where(i => i.RoleType.ToLower() == "technical").ToList();
            double dsaMockScore = techInterviews.Any() ? techInterviews.Average(i => i.Score) : 82;
            int finalDsaScore = (int)Math.Round(dsaResumeScore * 0.4 + dsaAssessScore * 0.35 + dsaMockScore * 0.25);

            // 2. SQL
            bool hasSqlResume = parsedTextLower.Contains("sql") || parsedTextLower.Contains("mysql") || 
                                parsedTextLower.Contains("database") || parsedTextLower.Contains("postgres");
            double sqlResumeScore = hasSqlResume ? 85 : 45;

            var sqlProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("sql") || 
                                                           p.SkillName.ToLower().Contains("database"));
            double sqlAssessScore = sqlProfile != null ? (sqlProfile.AssessmentScore * 2.5) : 72;
            double sqlMockScore = techInterviews.Any() ? techInterviews.Average(i => i.Score) : 70;
            int finalSqlScore = (int)Math.Round(sqlResumeScore * 0.4 + sqlAssessScore * 0.35 + sqlMockScore * 0.25);

            // 3. Cloud
            bool hasCloudResume = parsedTextLower.Contains("aws") || parsedTextLower.Contains("cloud") || 
                                  parsedTextLower.Contains("docker") || parsedTextLower.Contains("kubernetes") || 
                                  parsedTextLower.Contains("devops") || parsedTextLower.Contains("gcp") || 
                                  parsedTextLower.Contains("azure");
            double cloudResumeScore = hasCloudResume ? 80 : 35;

            var cloudProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("cloud") || 
                                                             p.SkillName.ToLower().Contains("devops"));
            double cloudAssessScore = cloudProfile != null ? (cloudProfile.AssessmentScore * 2.5) : 50;
            double cloudMockScore = techInterviews.Any() ? techInterviews.Average(i => i.Score) : 45;
            int finalCloudScore = (int)Math.Round(cloudResumeScore * 0.4 + cloudAssessScore * 0.35 + cloudMockScore * 0.25);

            // 4. Communication
            double commResumeScore = 80;
            double commAssessScore = 85;
            var hrInterviews = interviews.Where(i => i.RoleType.ToLower() == "hr" || i.RoleType.ToLower() == "behavioral").ToList();
            double commMockScore = hrInterviews.Any() ? hrInterviews.Average(i => i.Score) : 91;
            int finalCommScore = (int)Math.Round(commResumeScore * 0.4 + commAssessScore * 0.35 + commMockScore * 0.25);

            // Placement Readiness weighted average:
            // Resume = 20%, Skills = 30%, Assessments = 25%, Mock Interviews = 25%
            var latestScan = await _context.ATSScans
                .Where(s => _context.Resumes.Any(r => r.Id == s.ResumeId && r.StudentId == student.Id))
                .OrderByDescending(s => s.ScannedAt)
                .FirstOrDefaultAsync();
            double resumeScore = latestScan != null ? latestScan.Score : 76;
            double avgSkillsScore = (finalDsaScore + finalSqlScore + finalCloudScore + finalCommScore) / 4.0;
            double avgAssessScore = dbProfiles.Any() ? dbProfiles.Average(p => p.AssessmentScore * 2.5) : 78.2;
            double avgMockScore = interviews.Any() ? interviews.Average(i => i.Score) : 78.7;

            int placementReadiness = (int)Math.Round(
                resumeScore * 0.20 + 
                avgSkillsScore * 0.30 + 
                avgAssessScore * 0.25 + 
                avgMockScore * 0.25
            );

            // Expected Salary Range
            string salaryRange = placementReadiness >= 85 ? "₹12–18 LPA" : placementReadiness >= 75 ? "₹8–14 LPA" : "₹5–8 LPA";

            // Determine DevOps Match score based on Cloud skills
            int devOpsMatch = finalCloudScore >= 70 ? 82 : 54;

            // Build dynamic career paths
            var recommendedPaths = new List<object>
            {
                new { roleName = "Software Engineer", match = 92, pkg = salaryRange, demand = "High Demand", color = "#10B981" },
                new { roleName = "Data Analyst", match = 78, pkg = "₹6–10 LPA", demand = "High Demand", color = "#8B5CF6" },
                new { roleName = "AI Engineer", match = 72, pkg = "₹10–16 LPA", demand = "Medium Demand", color = "#F59E0B" },
                new { roleName = "DevOps Engineer", match = devOpsMatch, pkg = "₹7–12 LPA", demand = "Moderate Demand", color = "#EF4444" }
            };

            // Build skills list to assess missing competencies
            var skillsList = new List<dynamic>
            {
                new { name = "DSA", score = finalDsaScore, required = 80 },
                new { name = "SQL", score = finalSqlScore, required = 80 },
                new { name = "Cloud", score = finalCloudScore, required = 75 },
                new { name = "Communication", score = finalCommScore, required = 75 }
            };

            var missingSkills = skillsList.Where(s => s.score < s.required).Select(s => (string)s.name).ToList();

            // Sorted actions (lowest score first)
            var sortedActions = skillsList.OrderBy(s => s.score).Select(s => {
                string name = s.name;
                if (name == "SQL") return "Improve SQL";
                if (name == "Cloud") return "Learn AWS Basics";
                if (name == "DSA") return "Practice DSA";
                return "Practice Mock Interview";
            }).ToList();

            var recommendedActions = sortedActions.Take(3).ToList();
            recommendedActions.Add("Update Resume");

            // Generate AI Coach advice dynamically
            string adviceText = $"Your strongest fit is Software Engineering (92%). Your DSA and Communication skills are strong, " +
                $"{(finalCloudScore < 70 || finalSqlScore < 70 ? "but Cloud and SQL need improvement." : "and you have well-rounded capabilities.")} " +
                $"Focus on AWS and SQL over the next 2 weeks to improve placement readiness from {placementReadiness}% to 90%.";

            // Save or update insight cache in DB
            var insight = await _context.AICareerInsights.FindAsync(student.Id);
            if (insight == null)
            {
                insight = new AICareerInsight { StudentId = student.Id };
                _context.AICareerInsights.Add(insight);
            }

            insight.CareerMatch = "Software Engineer — 92%";
            insight.SalaryRange = salaryRange;
            insight.PlacementReadiness = placementReadiness;
            insight.MissingSkills = JsonSerializer.Serialize(missingSkills);
            insight.RecommendedPaths = JsonSerializer.Serialize(recommendedPaths);
            insight.AIAdvice = adviceText;
            insight.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            bool isCompleted = hasResume && hasAssessment && hasMockInterview;

            return Ok(new
            {
                hasAnyData = isCompleted,
                hasResume = hasResume,
                hasAssessment = hasAssessment,
                hasMockInterview = hasMockInterview,
                careerMatch = isCompleted ? insight.CareerMatch : "",
                salaryRange = isCompleted ? insight.SalaryRange : "",
                placementReadiness = isCompleted ? insight.PlacementReadiness : 0,
                missingSkills = isCompleted ? missingSkills : new List<string>(),
                recommendedPaths = isCompleted ? recommendedPaths : new List<object>(),
                recommendedActions = isCompleted ? recommendedActions : new List<string>(),
                skillsList = isCompleted ? skillsList : new List<dynamic>(),
                aiAdvice = isCompleted ? insight.AIAdvice : "",
                lastUpdated = insight.LastUpdated
            });
        }
    }
}
