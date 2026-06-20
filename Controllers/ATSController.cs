using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlacementAI.API.Data;
using PlacementAI.API.Services;
using PlacementAI.API.Models;
using Microsoft.EntityFrameworkCore;

namespace PlacementAI.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ATSController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAIEngineService _aiService;

        public ATSController(AppDbContext context, IAIEngineService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        [HttpPost("scan")]
        public async Task<IActionResult> ScanResume([FromBody] ScanRequest request)
        {
            var resume = await _context.Resumes.FindAsync(request.ResumeId);
            var job = await _context.JobPostings.FindAsync(request.JobPostingId);

            if (resume == null || job == null) return BadRequest("Invalid resume or job posting reference.");

            var scanResult = await _aiService.ScanResumeAgainstJdAsync(
                resume.Id, 
                job.Id, 
                resume.ParsedText, 
                job.Description
            );

            _context.ATSScans.Add(scanResult);
            await _context.SaveChangesAsync();

            return Ok(scanResult);
        }

        [AllowAnonymous]
        [HttpPost("screen-direct")]
        public async Task<IActionResult> ScreenResumeDirect([FromBody] ScreenDirectRequest request)
        {
            var result = await _aiService.ScreenResumeDirectAsync(request.ResumeText, request.TargetRole, request.JobDescription);
            
            try
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                Guid userId;
                if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedId))
                {
                    userId = parsedId;
                }
                else
                {
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
                }
                
                // Ensure User exists
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null)
                {
                    user = new User
                    {
                        Id = userId,
                        Email = userIdClaim != null ? "user@placementai.com" : "guest@placementai.com",
                        FullName = userIdClaim != null ? "Student User" : "Guest Student",
                        Role = "Student",
                        PasswordHash = "hashedPassword"
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                // Ensure Student exists
                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null)
                {
                    student = new Student
                    {
                        UserId = userId,
                        Department = "Computer Science",
                        GraduationYear = "2026",
                        CGPA = 8.7,
                        Skills = result.ParsedTechStack != null && result.ParsedTechStack.Any() 
                            ? SkillGapController.CleanAndFilterSkills(result.ParsedTechStack.ToList()) 
                            : new List<string> { "JavaScript", "HTML", "CSS" }
                    };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    if (result.ParsedTechStack != null && result.ParsedTechStack.Any())
                    {
                        student.Skills = SkillGapController.CleanAndFilterSkills(result.ParsedTechStack.ToList());
                        _context.Entry(student).State = EntityState.Modified;
                    }
                }

                var resume = new Resume
                {
                    StudentId = student.Id,
                    FilePath = "ScreenDirectAnalysis",
                    ParsedText = request.ResumeText
                };
                _context.Resumes.Add(resume);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"DB Save error during direct screening: {ex.Message}");
            }

            return Ok(result);
        }

        public record ScanRequest(Guid ResumeId, Guid JobPostingId);
        public record ScreenDirectRequest(string ResumeText, string TargetRole, string? JobDescription = null);
    }
}
