using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public interface IAIPlacementPredictionService
    {
        Task<AIPlacementPrediction?> GetOrCreatePredictionAsync(Guid studentId);
        Task<AIPlacementPrediction> RecalculatePredictionAsync(Guid studentId);
    }

    public class AIPlacementPredictionService : IAIPlacementPredictionService
    {
        private readonly AppDbContext _context;

        public AIPlacementPredictionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<AIPlacementPrediction?> GetOrCreatePredictionAsync(Guid studentId)
        {
            var prediction = await _context.AIPlacementPredictions.FindAsync(studentId);
            if (prediction == null)
            {
                return await RecalculatePredictionAsync(studentId);
            }
            return prediction;
        }

        public async Task<AIPlacementPrediction> RecalculatePredictionAsync(Guid studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student == null) throw new ArgumentException("Student not found.");

            // 1. Fetch data from DB
            var resumes = await _context.Resumes.Where(r => r.StudentId == studentId).ToListAsync();
            var latestResume = resumes.OrderByDescending(r => r.UploadedAt).FirstOrDefault();
            var hasResume = resumes.Any();

            var dbProfiles = await _context.StudentSkillProfiles.Where(p => p.StudentId == studentId).ToListAsync();
            var hasAssessment = dbProfiles.Any(p => p.AssessmentScore > 0);

            var interviews = await _context.InterviewSessions
                .Where(i => i.StudentId == studentId && i.Status == "Completed")
                .ToListAsync();
            var hasMockInterview = interviews.Any();

            // Check if there is enough data
            if (!hasResume || !hasAssessment || !hasMockInterview)
            {
                // Returns an empty/incomplete state placeholder prediction
                var emptyPrediction = await _context.AIPlacementPredictions.FindAsync(studentId);
                if (emptyPrediction == null)
                {
                    emptyPrediction = new AIPlacementPrediction { StudentId = studentId };
                    _context.AIPlacementPredictions.Add(emptyPrediction);
                }

                emptyPrediction.PlacementProbability = 0;
                emptyPrediction.EstimatedPackage = "Not Available";
                emptyPrediction.TopDomain = "Unknown";
                emptyPrediction.ProfileHealth = "Incomplete";
                emptyPrediction.RiskFactorsJson = JsonSerializer.Serialize(new List<object>
                {
                    new { factor = "CGPA", status = "—" },
                    new { factor = "Coding", status = "—" },
                    new { factor = "Communication", status = "—" },
                    new { factor = "System Design", status = "—" }
                });
                emptyPrediction.MarketDemandJson = JsonSerializer.Serialize(new List<object>());
                emptyPrediction.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();
                return emptyPrediction;
            }

            // 2. Base placement probability calculations
            // CGPA Score (20%)
            double cgpa = student.CGPA > 0 ? student.CGPA : 7.0;
            double cgpaScore = Math.Min(100.0, (cgpa / 10.0) * 100.0);

            // Resume Quality Score (20%)
            var latestScan = await _context.ATSScans
                .Where(s => _context.Resumes.Any(r => r.Id == s.ResumeId && r.StudentId == studentId))
                .OrderByDescending(s => s.ScannedAt)
                .FirstOrDefaultAsync();
            double resumeScore = latestScan != null ? latestScan.Score : 75.0;

            // Assessments Score (25%)
            double dsaAssessScore = 70.0;
            double sqlAssessScore = 70.0;
            double cloudAssessScore = 50.0;

            var dsaProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("dsa") || p.SkillName.ToLower().Contains("data structure"));
            if (dsaProfile != null) dsaAssessScore = dsaProfile.AssessmentScore * 2.5;

            var sqlProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("sql") || p.SkillName.ToLower().Contains("database"));
            if (sqlProfile != null) sqlAssessScore = sqlProfile.AssessmentScore * 2.5;

            var cloudProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower().Contains("cloud") || p.SkillName.ToLower().Contains("devops"));
            if (cloudProfile != null) cloudAssessScore = cloudProfile.AssessmentScore * 2.5;

            double assessmentScore = (dsaAssessScore + sqlAssessScore + cloudAssessScore) / 3.0;

            // Mock Interviews Score (20%)
            double techMockScore = 70.0;
            double hrMockScore = 75.0;
            var techInterviews = interviews.Where(i => i.RoleType.ToLower() == "technical").ToList();
            if (techInterviews.Any()) techMockScore = techInterviews.Average(i => i.Score);

            var hrInterviews = interviews.Where(i => i.RoleType.ToLower() == "hr" || i.RoleType.ToLower() == "behavioral").ToList();
            if (hrInterviews.Any()) hrMockScore = hrInterviews.Average(i => i.Score);

            double mockScore = (techMockScore + hrMockScore) / 2.0;

            // Drive History Score (15%)
            var applications = await _context.Applications.Where(a => a.StudentId == studentId).ToListAsync();
            double driveScore = 75.0; // Base baseline
            if (applications.Any())
            {
                int total = applications.Count;
                int shortlisted = applications.Count(a => a.Status == "Shortlisted" || a.Status == "Interviewing" || a.Status == "Offered");
                int selectedCount = applications.Count(a => a.Status == "Offered");

                if (selectedCount > 0) driveScore = 100.0;
                else if (shortlisted > 0) driveScore = 85.0 + Math.Min(15.0, shortlisted * 3);
                else driveScore = 60.0 + Math.Min(15.0, total * 1.5);
            }

            int placementProbability = (int)Math.Round(
                cgpaScore * 0.20 + 
                resumeScore * 0.20 + 
                assessmentScore * 0.25 + 
                mockScore * 0.20 + 
                driveScore * 0.15
            );

            // 3. Estimated Package
            string estimatedPackage = placementProbability >= 85 ? "₹12–18 LPA" : placementProbability >= 75 ? "₹8–14 LPA" : "₹5–8 LPA";

            // 4. Matching Domains
            int softwareEngineerMatch = (int)Math.Round(dsaAssessScore * 0.6 + techMockScore * 0.4);
            int dataAnalystMatch = (int)Math.Round(sqlAssessScore * 0.6 + techMockScore * 0.4);
            int aiEngineerMatch = (int)Math.Round((dsaAssessScore + sqlAssessScore) / 2.0 * 0.6 + techMockScore * 0.4);
            int devopsMatch = (int)Math.Round(cloudAssessScore * 0.6 + techMockScore * 0.4);

            var matchingRoles = new List<object>
            {
                new { roleName = "Software Engineer", match = Math.Clamp(softwareEngineerMatch, 30, 99) },
                new { roleName = "Data Analyst", match = Math.Clamp(dataAnalystMatch, 30, 99) },
                new { roleName = "AI Engineer", match = Math.Clamp(aiEngineerMatch, 30, 99) },
                new { roleName = "DevOps", match = Math.Clamp(devopsMatch, 30, 99) }
            };

            string topDomain = "Software Engineer";
            int maxMatch = softwareEngineerMatch;
            if (dataAnalystMatch > maxMatch) { topDomain = "Data Analyst"; maxMatch = dataAnalystMatch; }
            if (aiEngineerMatch > maxMatch) { topDomain = "AI Engineer"; maxMatch = aiEngineerMatch; }
            if (devopsMatch > maxMatch) { topDomain = "DevOps"; }

            // 5. Risk Factors Checklist
            var riskFactors = new List<object>
            {
                new { factor = "CGPA", status = cgpa >= 7.5 ? "✅ Good" : "⚠️ Average" },
                new { factor = "Coding", status = dsaAssessScore >= 75 ? "✅ Good" : dsaAssessScore >= 55 ? "⚠️ Average" : "❌ Weak" },
                new { factor = "Communication", status = hrMockScore >= 80 ? "✅ Good" : hrMockScore >= 60 ? "⚠️ Average" : "❌ Weak" },
                new { factor = "System Design", status = techMockScore >= 75 ? "✅ Good" : "❌ Weak" }
            };

            // Calculate Profile Health
            int goodCount = 0;
            if (cgpa >= 7.5) goodCount++;
            if (dsaAssessScore >= 75) goodCount++;
            if (hrMockScore >= 80) goodCount++;
            if (techMockScore >= 75) goodCount++;

            string profileHealth = goodCount == 4 ? "Excellent" : goodCount == 3 ? "Good" : "Needs Work";

            // Save prediction to DB
            var prediction = await _context.AIPlacementPredictions.FindAsync(studentId);
            if (prediction == null)
            {
                prediction = new AIPlacementPrediction { StudentId = studentId };
                _context.AIPlacementPredictions.Add(prediction);
            }

            prediction.PlacementProbability = placementProbability;
            prediction.EstimatedPackage = estimatedPackage;
            prediction.TopDomain = topDomain;
            prediction.ProfileHealth = profileHealth;
            prediction.RiskFactorsJson = JsonSerializer.Serialize(riskFactors);
            prediction.MarketDemandJson = JsonSerializer.Serialize(matchingRoles);
            prediction.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return prediction;
        }
    }
}
