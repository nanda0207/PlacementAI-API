using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.DTOs;
using PlacementAI.API.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace PlacementAI.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return NotFound("Student profile not initialized.");
            return Ok(student);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] StudentProfileDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null)
            {
                student = new Student { UserId = userId };
                _context.Students.Add(student);
            }

            student.Department = dto.Department;
            student.GraduationYear = dto.GraduationYear;
            student.CGPA = dto.CGPA;
            student.Skills = dto.Skills;
            student.EducationDetails = dto.EducationDetails;
            student.Certifications = dto.Certifications;
            student.Projects = dto.Projects;
            student.ProfileJson = dto.ProfileJson;

            await _context.SaveChangesAsync();
            return Ok(student);
        }

        [AllowAnonymous]
        [HttpGet("roster")]
        public async Task<IActionResult> GetStudentRoster()
        {
            var students = await _context.Students.Include(s => s.User).ToListAsync();
            var rosterList = new List<object>();

            foreach (var student in students)
            {
                string rollNo = "2022A3PS0142P"; // default for Rohan Verma
                int backlogs = 0;
                string attendance = "88%";
                string resumeStatus = "Approved";
                string status = "Cleared";

                if (!string.IsNullOrEmpty(student.ProfileJson))
                {
                    try
                    {
                        using (var doc = JsonDocument.Parse(student.ProfileJson))
                        {
                            var root = doc.RootElement;
                            if (root.TryGetProperty("rollNo", out var rollProp)) rollNo = rollProp.GetString() ?? rollNo;
                            if (root.TryGetProperty("backlogs", out var backlogProp))
                            {
                                if (backlogProp.ValueKind == JsonValueKind.Number) backlogs = backlogProp.GetInt32();
                                else if (backlogProp.ValueKind == JsonValueKind.String && int.TryParse(backlogProp.GetString(), out var parsedBacklogs)) backlogs = parsedBacklogs;
                            }
                            if (root.TryGetProperty("attendance", out var attProp)) attendance = attProp.GetString() ?? attendance;
                            if (root.TryGetProperty("resumeStatus", out var resStatusProp)) resumeStatus = resStatusProp.GetString() ?? resumeStatus;
                            if (root.TryGetProperty("clearanceStatus", out var statusProp)) status = statusProp.GetString() ?? status;
                            else if (root.TryGetProperty("status", out var statusProp2)) status = statusProp2.GetString() ?? status;
                        }
                    }
                    catch { }
                }

                rosterList.Add(new
                {
                    id = student.Id.ToString(),
                    name = student.User?.FullName ?? "Student User",
                    rollNo = rollNo,
                    branch = student.Department,
                    cgpa = student.CGPA,
                    backlogs = backlogs,
                    attendance = attendance,
                    resumeStatus = resumeStatus,
                    status = status
                });
            }

            var mockStudents = new[]
            {
                new { id = "s-1", name = "Amit Sharma", rollNo = "2022A7PS0015P", branch = "Computer Science", cgpa = 9.2, backlogs = 0, attendance = "94%", resumeStatus = "Approved", status = "Cleared" },
                new { id = "s-2", name = "Rohan Verma", rollNo = "2022A3PS0142P", branch = "Electrical & Electronics", cgpa = 7.8, backlogs = 0, attendance = "88%", resumeStatus = "Approved", status = "Cleared" },
                new { id = "s-3", name = "Priyasri Sen", rollNo = "2022AAPS0210P", branch = "Electronics & Instrumentation", cgpa = 8.5, backlogs = 1, attendance = "91%", resumeStatus = "Pending", status = "Flagged" },
                new { id = "s-4", name = "Sidharth Roy", rollNo = "2022A1PS0045P", branch = "Mechanical Eng.", cgpa = 6.8, backlogs = 0, attendance = "68%", resumeStatus = "Flagged", status = "Disqualified" },
                new { id = "s-5", name = "Ananya Iyer", rollNo = "2022A7PS0056P", branch = "Computer Science", cgpa = 8.9, backlogs = 0, attendance = "95%", resumeStatus = "Approved", status = "Cleared" }
            };

            foreach (var mock in mockStudents)
            {
                if (mock.name == "Rohan Verma" && rosterList.Any(r => ((dynamic)r).name == "Rohan Verma"))
                {
                    continue;
                }
                if (rosterList.Any(r => ((dynamic)r).name == mock.name)) continue;

                rosterList.Add(mock);
            }

            return Ok(rosterList);
        }

        [AllowAnonymous]
        [HttpPut("{studentId}/clearance")]
        public async Task<IActionResult> UpdateClearance(string studentId, [FromBody] ClearanceUpdateDto dto)
        {
            Student? student = null;
            if (Guid.TryParse(studentId, out var parsedGuid))
            {
                student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.Id == parsedGuid);
            }
            
            if (student == null)
            {
                if (studentId == "s-2")
                {
                    student = await _context.Students.Include(s => s.User).FirstOrDefaultAsync(s => s.User.FullName == "Rohan Verma" || s.User.Email == "rohan.verma@bits.ac.in");
                }
            }

            if (student == null)
            {
                return NotFound("Student not found.");
            }

            student.CGPA = dto.CGPA;
            
            var profileData = new Dictionary<string, object>();
            if (!string.IsNullOrEmpty(student.ProfileJson))
            {
                try
                {
                    profileData = JsonSerializer.Deserialize<Dictionary<string, object>>(student.ProfileJson) ?? new();
                }
                catch { }
            }

            profileData["clearanceStatus"] = dto.Status;
            profileData["status"] = dto.Status;
            profileData["cgpa"] = dto.CGPA.ToString();
            profileData["backlogs"] = dto.Backlogs;
            profileData["attendance"] = dto.Attendance;
            profileData["resumeStatus"] = dto.ResumeStatus;

            student.ProfileJson = JsonSerializer.Serialize(profileData);
            _context.Entry(student).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                id = student.Id.ToString(),
                name = student.User?.FullName ?? "Rohan Verma",
                rollNo = profileData.ContainsKey("rollNo") ? profileData["rollNo"].ToString() : "2022A3PS0142P",
                branch = student.Department,
                cgpa = student.CGPA,
                backlogs = dto.Backlogs,
                attendance = dto.Attendance,
                resumeStatus = dto.ResumeStatus,
                status = dto.Status
            });
        }

        public class ClearanceUpdateDto
        {
            public string Status { get; set; } = "Cleared";
            public double CGPA { get; set; }
            public int Backlogs { get; set; }
            public string Attendance { get; set; } = "88%";
            public string ResumeStatus { get; set; } = "Approved";
        }
    }
}
