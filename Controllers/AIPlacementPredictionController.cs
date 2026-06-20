using System;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;
using PlacementAI.API.Services;

namespace PlacementAI.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AIPlacementPredictionController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAIPlacementPredictionService _predictionService;

        public AIPlacementPredictionController(AppDbContext context, IAIPlacementPredictionService predictionService)
        {
            _context = context;
            _predictionService = predictionService;
        }

        [HttpGet("insights")]
        public async Task<IActionResult> GetInsights()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound("Student not found.");

            var prediction = await _predictionService.GetOrCreatePredictionAsync(student.Id);
            if (prediction == null) return NotFound("Prediction stats could not be generated.");

            // Check details of Resume, Assessment and Mock Interview completions
            var resumes = await _context.Resumes.Where(r => r.StudentId == student.Id).ToListAsync();
            var hasResume = resumes.Any();

            var dbProfiles = await _context.StudentSkillProfiles.Where(p => p.StudentId == student.Id).ToListAsync();
            var hasAssessment = dbProfiles.Any(p => p.AssessmentScore > 0);

            var interviews = await _context.InterviewSessions
                .Where(i => i.StudentId == student.Id && i.Status == "Completed")
                .ToListAsync();
            var hasMockInterview = interviews.Any();

            bool isCompleted = hasResume && hasAssessment && hasMockInterview;

            return Ok(new
            {
                hasEnoughData = isCompleted,
                hasResume = hasResume,
                hasAssessment = hasAssessment,
                hasMockInterview = hasMockInterview,
                placementProbability = prediction.PlacementProbability,
                estimatedPackage = prediction.EstimatedPackage,
                topDomain = prediction.TopDomain,
                profileHealth = prediction.ProfileHealth,
                riskFactors = JsonSerializer.Deserialize<object>(prediction.RiskFactorsJson),
                marketDemand = JsonSerializer.Deserialize<object>(prediction.MarketDemandJson),
                updatedAt = prediction.UpdatedAt
            });
        }

        [HttpPost("recalculate")]
        public async Task<IActionResult> Recalculate()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound("Student not found.");

            var prediction = await _predictionService.RecalculatePredictionAsync(student.Id);
            
            // Check details of completions
            var resumes = await _context.Resumes.Where(r => r.StudentId == student.Id).ToListAsync();
            var hasResume = resumes.Any();

            var dbProfiles = await _context.StudentSkillProfiles.Where(p => p.StudentId == student.Id).ToListAsync();
            var hasAssessment = dbProfiles.Any(p => p.AssessmentScore > 0);

            var interviews = await _context.InterviewSessions
                .Where(i => i.StudentId == student.Id && i.Status == "Completed")
                .ToListAsync();
            var hasMockInterview = interviews.Any();

            bool isCompleted = hasResume && hasAssessment && hasMockInterview;

            return Ok(new
            {
                hasEnoughData = isCompleted,
                hasResume = hasResume,
                hasAssessment = hasAssessment,
                hasMockInterview = hasMockInterview,
                placementProbability = prediction.PlacementProbability,
                estimatedPackage = prediction.EstimatedPackage,
                topDomain = prediction.TopDomain,
                profileHealth = prediction.ProfileHealth,
                riskFactors = JsonSerializer.Deserialize<object>(prediction.RiskFactorsJson),
                marketDemand = JsonSerializer.Deserialize<object>(prediction.MarketDemandJson),
                updatedAt = prediction.UpdatedAt
            });
        }
    }
}
