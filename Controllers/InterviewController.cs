using System;
using System.Collections.Generic;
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
    public class InterviewController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IAIEngineService _aiService;

        public InterviewController(AppDbContext context, IAIEngineService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartSession([FromBody] StartRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return BadRequest("Student details missing.");

            // Generate customized resume-aware questions
            var questions = await _aiService.GenerateResumeAwareQuestionsAsync(student, request.RoleType);

            var session = new InterviewSession
            {
                StudentId = student.Id,
                RoleType = request.RoleType,
                Status = "Started",
                TranscriptsJson = JsonSerializer.Serialize(new { questions = questions, answers = new List<string>() })
            };

            _context.InterviewSessions.Add(session);
            await _context.SaveChangesAsync();

            // Return session along with custom questions
            return Ok(new { session = session, questions = questions });
        }

        [HttpPost("answer")]
        public async Task<IActionResult> SubmitAnswer([FromBody] AnswerRequest request)
        {
            var session = await _context.InterviewSessions.FindAsync(request.SessionId);
            if (session == null) return NotFound("Interview session not found.");

            // Evaluate answer and get follow-up question using Groq Realtime Brain
            var resultJson = await _aiService.EvaluateAnswerAndGetFollowUpAsync(session.TranscriptsJson, request.Question, request.Answer, session.RoleType);

            return Ok(JsonDocument.Parse(resultJson));
        }

        [HttpPost("evaluate")]
        public async Task<IActionResult> EvaluateSession([FromBody] EvaluationRequest request)
        {
            var session = await _context.InterviewSessions.FindAsync(request.SessionId);
            if (session == null) return NotFound("Interview session not found.");

            session.TranscriptsJson = request.TranscriptsJson;
            session.Score = await _aiService.EvaluateInterviewTranscriptAsync(request.TranscriptsJson, session.RoleType);
            session.Feedback = await _aiService.GetInterviewFeedbackAsync(request.TranscriptsJson, session.Score);
            session.Status = "Completed";

            await _context.SaveChangesAsync();
            return Ok(session);
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetSessionHistory()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null) return Unauthorized();

            var userId = Guid.Parse(userIdClaim);
            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student == null) return BadRequest("Student details missing.");

            var sessions = await _context.InterviewSessions
                .Where(s => s.StudentId == student.Id)
                .OrderByDescending(s => s.StartedAt)
                .ToListAsync();

            return Ok(sessions);
        }

        public record StartRequest(string RoleType);
        public record AnswerRequest(Guid SessionId, string Question, string Answer);
        public record EvaluationRequest(Guid SessionId, string TranscriptsJson);
    }
}
