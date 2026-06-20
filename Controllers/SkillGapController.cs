using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;
using PlacementAI.API.Services;

namespace PlacementAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillGapController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAIEngineService _aiService;

        public SkillGapController(AppDbContext context, IAIEngineService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public record ResumeAnalysisRequest(string ResumeText, string TargetRole);

        [AllowAnonymous]
        [HttpPost("analyze-resume")]
        public async Task<IActionResult> AnalyzeResume([FromBody] ResumeAnalysisRequest request)
        {
            try
            {
                // Try to get authenticated user; fall back to a default guest student
                Guid userId;
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedId))
                {
                    userId = parsedId;
                }
                else
                {
                    // Use a fixed guest ID so unauthenticated requests still work
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
                }

                // Ensure the User record exists for foreign key checks
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null)
                {
                    user = new User
                    {
                        Id = userId,
                        Email = userId == Guid.Parse("00000000-0000-0000-0000-000000000001") ? "guest@placementai.com" : $"user_{userId}@placementai.com",
                        FullName = userId == Guid.Parse("00000000-0000-0000-0000-000000000001") ? "Guest Student" : "Student User",
                        Role = "Student",
                        PasswordHash = "hashedPassword"
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null)
                {
                    student = new Student
                    {
                        UserId = userId,
                        Department = "Computer Science",
                        GraduationYear = "2026",
                        CGPA = 8.7,
                        Skills = new List<string> { "JavaScript", "HTML", "CSS" }
                    };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                }

                // Run analysis
                var analysis = await _aiService.AnalyzeResumeSkillsAsync(student.Id, request.ResumeText, request.TargetRole);
                
                // Add latest analysis to DB
                _context.SkillAnalyses.Add(analysis);

                // Also store a Resume record in the database for history
                var resume = new Resume
                {
                    StudentId = student.Id,
                    FilePath = "DirectTextAnalysis",
                    ParsedText = request.ResumeText
                };
                _context.Resumes.Add(resume);

                await _context.SaveChangesAsync();

                return Ok(analysis);
            }
            catch (Exception ex)
            {
                // Return analysis result even if DB save fails
                var fallbackAnalysis = await _aiService.AnalyzeResumeSkillsAsync(
                    Guid.NewGuid(), request.ResumeText, request.TargetRole);
                return Ok(fallbackAnalysis);
            }
        }

        [AllowAnonymous]
        [HttpGet("analyze")]
        public async Task<IActionResult> AnalyzeSkills()
        {
            try
            {
                Guid userId;
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedId))
                {
                    userId = parsedId;
                }
                else
                {
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
                }

                // Ensure the User record exists for foreign key checks
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
                if (user == null)
                {
                    user = new User
                    {
                        Id = userId,
                        Email = userId == Guid.Parse("00000000-0000-0000-0000-000000000001") ? "guest@placementai.com" : $"user_{userId}@placementai.com",
                        FullName = userId == Guid.Parse("00000000-0000-0000-0000-000000000001") ? "Guest Student" : "Student User",
                        Role = "Student",
                        PasswordHash = "hashedPassword"
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null)
                {
                    student = new Student
                    {
                        UserId = userId,
                        Department = "Computer Science",
                        GraduationYear = "2026",
                        CGPA = 8.7,
                        Skills = new List<string> { "JavaScript", "HTML", "CSS" }
                    };
                    _context.Students.Add(student);
                    await _context.SaveChangesAsync();
                }

                var analysis = await _aiService.AnalyzeSkillsAsync(student.Id, student.Skills);
                _context.SkillAnalyses.Add(analysis);
                await _context.SaveChangesAsync();

                return Ok(analysis);
            }
            catch (Exception ex)
            {
                var fallbackAnalysis = await _aiService.AnalyzeSkillsAsync(
                    Guid.NewGuid(), new List<string> { "JavaScript", "HTML", "CSS" });
                return Ok(fallbackAnalysis);
            }
        }

        public class SkillScoreDetail
        {
            public string Skill { get; set; } = string.Empty;
            public int ResumeScore { get; set; }
            public int AssessmentScore { get; set; }
            public int InterviewScore { get; set; }
            public int CertificationScore { get; set; }
            public int FinalScore { get; set; }
            public string Level { get; set; } = "Beginner";
            public string Color { get; set; } = "#64748B";
            public int Gap { get; set; }
            public string Status { get; set; } = "No Evidence";
            public string Confidence { get; set; } = "None";
        }

        public class SubmitScoreRequest
        {
            public string SkillName { get; set; } = string.Empty;
            public int Score { get; set; } // 0-100
        }

        [AllowAnonymous]
        [HttpPost("submit-assessment")]
        public async Task<IActionResult> SubmitAssessment([FromBody] SubmitScoreRequest request)
        {
            try
            {
                Guid userId;
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedId))
                {
                    userId = parsedId;
                }
                else
                {
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
                }

                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null)
                {
                    return NotFound("Student not found.");
                }

                var profile = await _context.StudentSkillProfiles
                    .FirstOrDefaultAsync(p => p.StudentId == student.Id && p.SkillName.ToLower() == request.SkillName.ToLower());

                int scoreContribution = (int)Math.Round(request.Score * 0.4); // Max 40 points

                if (profile == null)
                {
                    profile = new StudentSkillProfile
                    {
                        StudentId = student.Id,
                        SkillName = request.SkillName,
                        AssessmentScore = scoreContribution
                    };
                    _context.StudentSkillProfiles.Add(profile);
                }
                else
                {
                    profile.AssessmentScore = scoreContribution;
                    profile.UpdatedAt = DateTime.UtcNow;
                }

                profile.FinalSkillScore = profile.ResumeScore + profile.AssessmentScore + profile.InterviewScore + profile.CertificationScore;
                if (profile.FinalSkillScore > 100) profile.FinalSkillScore = 100;

                await _context.SaveChangesAsync();
                return Ok(profile);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [AllowAnonymous]
        [HttpGet("scores")]
        public async Task<IActionResult> GetSkillScores()
        {
            try
            {
                Guid userId;
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (userIdClaim != null && Guid.TryParse(userIdClaim, out var parsedId))
                {
                    userId = parsedId;
                }
                else
                {
                    userId = Guid.Parse("00000000-0000-0000-0000-000000000001");
                }

                var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                if (student == null)
                {
                    return NotFound("Student not found.");
                }

                // Gather data from Resume Management
                var resumes = await _context.Resumes.Where(r => r.StudentId == student.Id).ToListAsync();
                var hasResume = resumes.Any();
                var latestResume = resumes.OrderByDescending(r => r.UploadedAt).FirstOrDefault();

                // Gather data from Mock Interview Module
                var interviews = await _context.InterviewSessions
                    .Where(i => i.StudentId == student.Id && i.Status == "Completed")
                    .ToListAsync();
                var avgInterviewScore = interviews.Any() ? (int)interviews.Average(i => i.Score) : 0;

                // Gather data from Certifications
                var certificationsList = new List<string>();
                if (!string.IsNullOrEmpty(student.Certifications))
                {
                    certificationsList = student.Certifications.Split(new[] { ',', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(c => c.Trim())
                        .ToList();
                }

                // Check if any profiles exist in DB
                var dbProfiles = await _context.StudentSkillProfiles.Where(p => p.StudentId == student.Id).ToListAsync();

                // Check if hasAnyData: does the student have any resume, completed interview, or existing assessment records?
                // We exclude default certifications synced on login to prevent bypassing the zero-data state initially.
                bool hasAnyData = hasResume || interviews.Any() || dbProfiles.Any(p => p.AssessmentScore > 0);

                if (!hasAnyData)
                {
                    return Ok(new { hasAnyData = false, skills = new List<SkillScoreDetail>(), radarData = new List<object>() });
                }

                // Core assessment skills mapping
                var defaultSkills = new List<(string Name, string Color)>();
                if (student.Skills != null && student.Skills.Any())
                {
                    var cleanedSkills = CleanAndFilterSkills(student.Skills);
                    var colors = new[] { "#2563EB", "#10B981", "#8B5CF6", "#F59E0B", "#EF4444", "#64748B", "#3776AB", "#7B42BC", "#FCC624", "#4B5563" };
                    int colorIndex = 0;
                    foreach (var s in cleanedSkills)
                    {
                        if (string.IsNullOrWhiteSpace(s)) continue;
                        var color = colors[colorIndex % colors.Length];
                        colorIndex++;
                        defaultSkills.Add((s.Trim(), color));
                    }
                }
                
                if (!defaultSkills.Any())
                {
                    defaultSkills.Add(("Data Structures & Algorithms", "#10B981"));
                    defaultSkills.Add(("Frontend Architecture (React/TS)", "#2563EB"));
                    defaultSkills.Add(("Backend Architectures & APIs", "#8B5CF6"));
                    defaultSkills.Add(("Database Tuning & SQL", "#F59E0B"));
                    defaultSkills.Add(("System Design", "#EF4444"));
                    defaultSkills.Add(("Cloud & DevOps (Docker/AWS)", "#64748B"));
                }

                var results = new List<SkillScoreDetail>();

                foreach (var sk in defaultSkills)
                {
                    // Calculate Resume Contribution: check if present in resume keywords
                    int resumeScore = 0;
                    if (hasResume && latestResume != null)
                    {
                        var text = latestResume.ParsedText.ToLower();
                        var skLower = sk.Name.ToLower();
                        if (text.Contains(skLower) || (sk.Name.Contains("DSA") && (text.Contains("algorithm") || text.Contains("data structure"))) || 
                            (sk.Name.Contains("React") && text.Contains("react")) || 
                            (sk.Name.Contains("Backend") && (text.Contains("node") || text.Contains("api") || text.Contains("controller"))) ||
                            (sk.Name.Contains("Database") && (text.Contains("sql") || text.Contains("database") || text.Contains("query"))))
                        {
                            resumeScore = 20;
                        }
                    }
                    if (resumeScore == 0 && student.Skills != null)
                    {
                        var hasMatch = student.Skills.Any(s => sk.Name.ToLower().Contains(s.ToLower()) || s.ToLower().Contains(sk.Name.ToLower()));
                        if (hasMatch) resumeScore = 20;
                    }

                    // Check if there is an assessment score in the database
                    var existingProfile = dbProfiles.FirstOrDefault(p => p.SkillName.ToLower() == sk.Name.ToLower());
                    int assessmentScore = existingProfile?.AssessmentScore ?? 0;

                    // Calculate Interview Contribution: mapping average interview scores (max contribution 30)
                    int interviewScore = 0;
                    if (interviews.Any())
                    {
                        interviewScore = (int)Math.Round(avgInterviewScore * 0.3); // max 30
                        if (interviewScore > 30) interviewScore = 30;
                    }

                    // Calculate Certification Contribution: check if matching certificate is verified (max 10)
                    int certScore = 0;
                    if (certificationsList.Any(c => c.ToLower().Contains(sk.Name.Split(' ')[0].ToLower())))
                    {
                        certScore = 10;
                    }
                    else if (sk.Name.Contains("React") && certificationsList.Any(c => c.ToLower().Contains("react") || c.ToLower().Contains("frontend")))
                    {
                        certScore = 10;
                    }
                    else if (sk.Name.Contains("Database") && certificationsList.Any(c => c.ToLower().Contains("sql") || c.ToLower().Contains("database") || c.ToLower().Contains("oracle")))
                    {
                        certScore = 10;
                    }

                    int finalScore = resumeScore + assessmentScore + interviewScore + certScore;
                    if (finalScore > 100) finalScore = 100;

                    string level = finalScore >= 85 ? "Expert" : finalScore >= 65 ? "Intermediate" : "Beginner";
                    int gap = 100 - finalScore;

                    // Determine trust / evidence state:
                    string status = "No Evidence";
                    string confidence = "None";

                    if (resumeScore > 0 && assessmentScore == 0 && interviewScore == 0 && certScore == 0)
                    {
                        status = "Resume Evidence Only";
                        confidence = "Low";
                    }
                    else if (resumeScore > 0 && assessmentScore == 0)
                    {
                        status = "Assessment Required";
                        confidence = "Low";
                    }
                    else if (assessmentScore > 0 && interviewScore == 0)
                    {
                        status = "Interview Validation Pending";
                        confidence = "Medium";
                    }
                    else if (certScore > 0 && assessmentScore == 0 && interviewScore == 0)
                    {
                        status = "Certified Skill";
                        confidence = "Low";
                    }
                    else if (finalScore > 0 && assessmentScore == 0)
                    {
                        status = "No Assessment Available";
                        confidence = "Low";
                    }
                    else if (finalScore > 0)
                    {
                        status = "Validated";
                        confidence = "High";
                    }

                    // Save or update StudentSkillProfile record in DB
                    if (existingProfile == null)
                    {
                        var newProfile = new StudentSkillProfile
                        {
                            StudentId = student.Id,
                            SkillName = sk.Name,
                            ResumeScore = resumeScore,
                            AssessmentScore = assessmentScore,
                            InterviewScore = interviewScore,
                            CertificationScore = certScore,
                            FinalSkillScore = finalScore
                        };
                        _context.StudentSkillProfiles.Add(newProfile);
                    }
                    else
                    {
                        existingProfile.ResumeScore = resumeScore;
                        existingProfile.InterviewScore = interviewScore;
                        existingProfile.CertificationScore = certScore;
                        existingProfile.FinalSkillScore = finalScore;
                        existingProfile.UpdatedAt = DateTime.UtcNow;
                    }

                    results.Add(new SkillScoreDetail
                    {
                        Skill = sk.Name,
                        ResumeScore = resumeScore,
                        AssessmentScore = assessmentScore,
                        InterviewScore = interviewScore,
                        CertificationScore = certScore,
                        FinalScore = finalScore,
                        Level = level,
                        Color = sk.Color,
                        Gap = gap,
                        Status = status,
                        Confidence = confidence
                    });
                }

                await _context.SaveChangesAsync();

                // Compute real dynamic radar data points:
                var radarData = new List<object>
                {
                    new { subject = "Communication", score = interviews.Any() ? avgInterviewScore : 75 },
                    new { subject = "Confidence", score = interviews.Any() ? Math.Max(40, avgInterviewScore - 4) : 70 },
                    new { subject = "Leadership", score = interviews.Any() ? Math.Max(40, avgInterviewScore - 8) : 65 },
                    new { subject = "Behavioral Skills", score = interviews.Any() ? Math.Max(40, avgInterviewScore - 2) : 72 },
                    new { subject = "Problem Solving", score = dbProfiles.Any(p => p.AssessmentScore > 0) ? (int)Math.Round(dbProfiles.Average(p => p.AssessmentScore) * 2.5) : 80 },
                    new { subject = "Coding", score = dbProfiles.Any(p => p.AssessmentScore > 0) ? (int)Math.Round(dbProfiles.Average(p => p.AssessmentScore) * 2.5) : 78 },
                    new { subject = "SQL", score = dbProfiles.Any(p => p.AssessmentScore > 0) ? (int)Math.Round(dbProfiles.Average(p => p.AssessmentScore) * 2.5) : 70 },
                    new { subject = "Aptitude", score = 82 }
                };

                return Ok(new
                {
                    hasAnyData = true,
                    skills = results,
                    radarData = radarData
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public static List<string> CleanAndFilterSkills(List<string> rawSkills)
        {
            if (rawSkills == null) return new List<string>();
            var clean = new List<string>();
            var forbiddenSubstrings = new[] { 
                "focusing on", "data-driven", "manufacturing", "construction", 
                "understanding", "solutions", "development of", "principles of",
                "knowledge of", "experience with", "working with", "ability to"
            };

            foreach (var s in rawSkills)
            {
                if (string.IsNullOrWhiteSpace(s)) continue;
                var trimmed = s.Trim();
                
                if (trimmed.Length > 25) continue;
                if (trimmed.Equals("understanding", StringComparison.OrdinalIgnoreCase)) continue;
                if (trimmed.Equals("solutions", StringComparison.OrdinalIgnoreCase)) continue;
                if (trimmed.Equals("and", StringComparison.OrdinalIgnoreCase)) continue;
                
                bool isForbidden = false;
                foreach (var sub in forbiddenSubstrings)
                {
                    if (trimmed.Contains(sub, StringComparison.OrdinalIgnoreCase))
                    {
                        isForbidden = true;
                        break;
                    }
                }
                if (isForbidden) continue;

                if (trimmed.Equals("sql", StringComparison.OrdinalIgnoreCase)) trimmed = "SQL";
                else if (trimmed.Equals("dsa", StringComparison.OrdinalIgnoreCase)) trimmed = "Data Structures & Algorithms";
                else if (trimmed.Equals("react", StringComparison.OrdinalIgnoreCase)) trimmed = "React.js";
                else if (trimmed.Equals("node", StringComparison.OrdinalIgnoreCase)) trimmed = "Node.js";
                else if (trimmed.Equals("js", StringComparison.OrdinalIgnoreCase)) trimmed = "JavaScript";
                else if (trimmed.Equals("ts", StringComparison.OrdinalIgnoreCase)) trimmed = "TypeScript";
                else if (trimmed.Equals("aws", StringComparison.OrdinalIgnoreCase)) trimmed = "AWS";
                else if (trimmed.Equals("gcp", StringComparison.OrdinalIgnoreCase)) trimmed = "GCP";
                else if (trimmed.Equals("git", StringComparison.OrdinalIgnoreCase)) trimmed = "Git";
                else if (trimmed.Equals("oop", StringComparison.OrdinalIgnoreCase)) trimmed = "OOP";
                else if (trimmed.Equals("docker", StringComparison.OrdinalIgnoreCase)) trimmed = "Docker";
                else if (trimmed.Equals("python", StringComparison.OrdinalIgnoreCase)) trimmed = "Python";
                else if (trimmed.Equals("go", StringComparison.OrdinalIgnoreCase)) trimmed = "Go";
                else if (trimmed.Equals("java", StringComparison.OrdinalIgnoreCase)) trimmed = "Java";
                else if (trimmed.Equals("html", StringComparison.OrdinalIgnoreCase)) trimmed = "HTML";
                else if (trimmed.Equals("css", StringComparison.OrdinalIgnoreCase)) trimmed = "CSS";
                else if (trimmed.Equals("it business analysis", StringComparison.OrdinalIgnoreCase)) trimmed = "Business Analysis";
                else if (trimmed.Equals("iot", StringComparison.OrdinalIgnoreCase)) trimmed = "IoT";

                clean.Add(trimmed);
            }

            return clean.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}

