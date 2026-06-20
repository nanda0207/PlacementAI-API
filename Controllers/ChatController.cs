using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using PlacementAI.API.Data;
using PlacementAI.API.Models;

namespace PlacementAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public ChatController(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetChatHistory()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = userIdClaim != null ? Guid.Parse(userIdClaim) : Guid.Parse("11111111-1111-1111-1111-111111111111");

            var messages = await _context.ChatMessages
                .Where(m => m.UserId == userId)
                .OrderBy(m => m.Timestamp)
                .Select(m => new {
                    id = m.Id.ToString(),
                    from = m.Sender,
                    text = m.Text,
                    time = m.Timestamp.ToLocalTime().ToString("hh:mm tt")
                })
                .ToListAsync();

            return Ok(messages);
        }

        [HttpPost]
        public async Task<IActionResult> GetChatResponse([FromBody] ChatRequest request)
        {
            if (string.IsNullOrEmpty(request.Prompt))
            {
                return BadRequest("Prompt cannot be empty.");
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = userIdClaim != null ? Guid.Parse(userIdClaim) : Guid.Parse("11111111-1111-1111-1111-111111111111");

            using var client = new HttpClient();
            var geminiKey = _config["Authentication:Gemini:ApiKey"] ?? string.Empty;
            var useLocalAI = _config.GetValue<bool>("Authentication:Gemini:UseLocalAIEngine");
            var groqKey = _config["Authentication:Groq:ApiKey"] ?? string.Empty;
            var groqModel = _config["Authentication:Groq:Model"] ?? "llama-3.1-8b-instant";

            var systemDirective = GetSystemDirective(request);

            // 1. Check if we should skip Gemini and use Groq directly
            if (useLocalAI || string.IsNullOrEmpty(geminiKey))
            {
                if (!string.IsNullOrEmpty(groqKey))
                {
                    var groqResponse = await CallGroqApiAsync(request.Prompt, systemDirective, groqKey, groqModel);
                    if (!string.IsNullOrEmpty(groqResponse))
                    {
                        var userMsg = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                        var aiMsg = new ChatMessage { UserId = userId, Sender = "ai", Text = groqResponse };
                        _context.ChatMessages.AddRange(userMsg, aiMsg);
                        await _context.SaveChangesAsync();
                        return Ok(new { Response = groqResponse });
                    }
                }

                var smartFallback = GetSmartFallback(request);
                var userMsgLocal = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                var aiMsgLocal = new ChatMessage { UserId = userId, Sender = "ai", Text = smartFallback };
                _context.ChatMessages.AddRange(userMsgLocal, aiMsgLocal);
                await _context.SaveChangesAsync();

                return Ok(new { Response = smartFallback });
            }

            try
            {
                var payload = new
                {
                    contents = new[]
                    {
                        new { parts = new[] { new { text = systemDirective + request.Prompt } } }
                    }
                };

                var jsonPayload = JsonSerializer.Serialize(payload);

                var urlsToTry = new List<(string Url, string ModelInfo)>
                {
                    ($"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={geminiKey}", "gemini-2.5-flash (v1beta)"),
                    ($"https://generativelanguage.googleapis.com/v1/models/gemini-1.5-flash:generateContent?key={geminiKey}", "gemini-1.5-flash (v1)"),
                    ($"https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent?key={geminiKey}", "gemini-1.5-flash (v1beta)")
                };

                HttpResponseMessage response = null!;
                string jsonResponse = string.Empty;
                string successfulModel = string.Empty;

                foreach (var target in urlsToTry)
                {
                    var requestMessage = new HttpRequestMessage(HttpMethod.Post, target.Url)
                    {
                        Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    };
                    
                    response = await client.SendAsync(requestMessage);
                    jsonResponse = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        successfulModel = target.ModelInfo;
                        break;
                    }
                    else if (response.StatusCode != System.Net.HttpStatusCode.NotFound)
                    {
                        break;
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    // Fallback to Groq if Gemini key fails
                    if (!string.IsNullOrEmpty(groqKey))
                    {
                        var groqResponse = await CallGroqApiAsync(request.Prompt, systemDirective, groqKey, groqModel);
                        if (!string.IsNullOrEmpty(groqResponse))
                        {
                            var userMsgGroqFallback = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                            var aiMsgGroqFallback = new ChatMessage { UserId = userId, Sender = "ai", Text = groqResponse };
                            _context.ChatMessages.AddRange(userMsgGroqFallback, aiMsgGroqFallback);
                            await _context.SaveChangesAsync();
                            return Ok(new { Response = groqResponse });
                        }
                    }

                    string fallbackText;
                    if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                    {
                        fallbackText = $"[Gemini API: Rate Limit Exceeded (429 TooManyRequests)] Your API key is authorized, but Google's free-tier rate limits have been temporarily exceeded. Fallback: {GetSmartFallback(request)}";
                    }
                    else
                    {
                        fallbackText = $"[Gemini API Error: {response.StatusCode}] The Gemini API key configured in appsettings.json appears to be invalid, expired, or unsupported. Fallback: {GetSmartFallback(request)}";
                    }
                    
                    var userMsgGeminiErr = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                    var aiMsgGeminiErr = new ChatMessage { UserId = userId, Sender = "ai", Text = fallbackText };
                    _context.ChatMessages.AddRange(userMsgGeminiErr, aiMsgGeminiErr);
                    await _context.SaveChangesAsync();

                    return Ok(new { Response = fallbackText });
                }

                using var doc = JsonDocument.Parse(jsonResponse);
                var responseText = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                if (!string.IsNullOrEmpty(responseText))
                {
                    responseText = responseText.Replace("\r\n* ", "\r\n• ")
                                               .Replace("\n* ", "\n• ")
                                               .Replace("\r\n- ", "\r\n• ")
                                               .Replace("\n- ", "\n• ")
                                               .Replace("\r\n•  ", "\r\n• ")
                                               .Replace("\n•  ", "\n• ");

                    responseText = responseText.Replace("**", "")
                                               .Replace("*", "")
                                               .Replace("`", "")
                                               .Replace("#", "")
                                               .Replace("_", "");
                }

                var userChat = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                var aiChat = new ChatMessage { UserId = userId, Sender = "ai", Text = responseText ?? "" };
                _context.ChatMessages.AddRange(userChat, aiChat);
                await _context.SaveChangesAsync();

                return Ok(new { Response = responseText });
            }
            catch (Exception ex)
            {
                // Fallback to Groq in case of request exception
                if (!string.IsNullOrEmpty(groqKey))
                {
                    var groqResponse = await CallGroqApiAsync(request.Prompt, systemDirective, groqKey, groqModel);
                    if (!string.IsNullOrEmpty(groqResponse))
                    {
                        var userMsgCatchGroq = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                        var aiMsgCatchGroq = new ChatMessage { UserId = userId, Sender = "ai", Text = groqResponse };
                        _context.ChatMessages.AddRange(userMsgCatchGroq, aiMsgCatchGroq);
                        await _context.SaveChangesAsync();
                        return Ok(new { Response = groqResponse });
                    }
                }

                var errorFallbackText = $"[Offline Fallback] {GetSmartFallback(request)} (Reason: {ex.Message})";
                
                var userMsgCatchFallback = new ChatMessage { UserId = userId, Sender = "user", Text = request.Prompt };
                var aiMsgCatchFallback = new ChatMessage { UserId = userId, Sender = "ai", Text = errorFallbackText };
                _context.ChatMessages.AddRange(userMsgCatchFallback, aiMsgCatchFallback);
                await _context.SaveChangesAsync();

                return Ok(new { Response = errorFallbackText });
            }
        }

        private string GetSystemDirective(ChatRequest request)
        {
            var systemDirective = "Answer the student's query directly. " +
                                  "CRITICAL RULE: You will be provided with the student's profile context. Do NOT print, list, or summarize any part of this profile context (such as skill gaps, CGPA, or student name) in your response UNLESS the student's query explicitly asks about their profile, skills, gaps, resume, or eligibility. " +
                                  "For all other general knowledge, technical, or non-profile queries, answer the question directly and do NOT include any profile context, bulleted lists of skills, or references to their student dashboard. " +
                                  "When the query explicitly asks about skill gaps, structure your response in this format:\n\n1. An introductory sentence outlining the overall status.\n2. A double line break.\n3. A clean list summarizing each skill gap with the Unicode bullet symbol '•', formatted precisely as: '• Skill Name: X% gap (Current: Y%, Target: Z%)', with a line break between each item.\n4. A double line break.\n5. Detailed analysis paragraphs.\n\nDo NOT use markdown asterisks '*' or bolding '**'. Keep code block formatting clean. Do not include greetings, introductions, or disclaimers. ";

            if (!string.IsNullOrEmpty(request.FullName))
            {
                var contextBuilder = new StringBuilder();
                contextBuilder.AppendLine("Here is the student's profile context from the dashboard modules:");
                contextBuilder.AppendLine($"- Student Name: {request.FullName}");
                if (!string.IsNullOrEmpty(request.Degree)) contextBuilder.AppendLine($"- Degree/Branch: {request.Degree}");
                if (!string.IsNullOrEmpty(request.University)) contextBuilder.AppendLine($"- University: {request.University}");
                if (!string.IsNullOrEmpty(request.CGPA)) contextBuilder.AppendLine($"- CGPA: {request.CGPA}");
                if (!string.IsNullOrEmpty(request.EnrollmentId)) contextBuilder.AppendLine($"- Enrollment ID: {request.EnrollmentId}");
                if (!string.IsNullOrEmpty(request.Interests)) contextBuilder.AppendLine($"- Technical Interests: {request.Interests}");
                if (!string.IsNullOrEmpty(request.Certifications)) contextBuilder.AppendLine($"- Certifications: {request.Certifications}");
                if (!string.IsNullOrEmpty(request.Projects)) contextBuilder.AppendLine($"- Projects: {request.Projects}");
                if (!string.IsNullOrEmpty(request.RoleSelection)) contextBuilder.AppendLine($"- Desired Role: {request.RoleSelection}");
                if (!string.IsNullOrEmpty(request.Languages)) contextBuilder.AppendLine($"- Languages: {request.Languages}");
                if (request.ScreenScore.HasValue) contextBuilder.AppendLine($"- Active Resume ATS Score: {request.ScreenScore}/100");
                if (request.PredictProb.HasValue) contextBuilder.AppendLine($"- Placement Probability Projection: {request.PredictProb}%");

                if (request.SkillGaps != null && request.SkillGaps.Count > 0)
                {
                    contextBuilder.AppendLine("- Skill Gap Analysis Matrix:");
                    foreach (var gap in request.SkillGaps)
                    {
                        var gapVal = gap.Target - gap.Current;
                        contextBuilder.AppendLine($"  • {gap.Skill}: Current Proficiency={gap.Current}%, Placement Target={gap.Target}%, Gap={gapVal}%");
                    }
                }
                if (!string.IsNullOrEmpty(request.ActivePage))
                {
                    contextBuilder.AppendLine($"- Currently Active Dashboard Module/Page: {request.ActivePage}");
                }
                contextBuilder.AppendLine("Use this real-time profile data to analyze and answer the query if they ask about their skill gaps, profile metrics, placement chances, eligibility, or dashboard details. Otherwise, just use it as background context. Do not output symbols like '**' or '*'. Here is the student query: ");
                systemDirective += contextBuilder.ToString();
            }
            else
            {
                systemDirective += "Here is the student query: ";
            }

            return systemDirective;
        }

        private async Task<string?> CallGroqApiAsync(string prompt, string systemDirective, string groqKey, string modelName)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", groqKey);

            var payload = new
            {
                model = modelName,
                messages = new[]
                {
                    new { role = "user", content = systemDirective + prompt }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("https://api.groq.com/openai/v1/chat/completions", content);
                if (!response.IsSuccessStatusCode) return null;

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(jsonResponse);
                
                var contentText = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (!string.IsNullOrEmpty(contentText))
                {
                    contentText = contentText.Replace("\r\n* ", "\r\n• ")
                                             .Replace("\n* ", "\n• ")
                                             .Replace("\r\n- ", "\r\n• ")
                                             .Replace("\n- ", "\n• ")
                                             .Replace("\r\n•  ", "\r\n• ")
                                             .Replace("\n•  ", "\n• ");

                    contentText = contentText.Replace("**", "")
                                             .Replace("*", "")
                                             .Replace("`", "")
                                             .Replace("#", "")
                                             .Replace("_", "");
                }

                return contentText;
            }
            catch
            {
                return null;
            }
        }

        private string GetSmartFallback(ChatRequest request)
        {
            var prompt = request.Prompt.ToLower();
            var name = request.FullName ?? "Student";
            var cgpa = request.CGPA ?? "8.7";
            var degree = request.Degree ?? "B.Tech CSE";
            var score = request.ScreenScore?.ToString() ?? "82";

            if (prompt.Contains("rewrite") && prompt.Contains("bullet"))
            {
                if (prompt.Contains("dashboard"))
                {
                    return "{\n  \"beforeCritique\": \"✗ Lacks quantification & strong action verb\",\n  \"afterOptimized\": \"Developed interactive Power BI dashboards that reduced reporting cycle times by 30%.\",\n  \"scoreImpact\": \"+24% ATS Score Impact\"\n}";
                }
                return "{\n  \"beforeCritique\": \"✗ Weak description, missing tools & outcomes\",\n  \"afterOptimized\": \"Spearheaded development of scalable React components and optimized API latency by 40%.\",\n  \"scoreImpact\": \"+18% ATS Score Impact\"\n}";
            }

            if (prompt.Contains("mca") || prompt.Contains("master of computer applications"))
            {
                return $"Hi {name}, as an MCA (Master of Computer Applications) graduate, you have access to a wide array of premium placement opportunities. Tech recruiters highly value the advanced practical application focus of your degree.\n\n" +
                       "Key job opportunities and career pathways include:\n" +
                       "• Software Development Engineer (SDE): Developing, testing, and shipping production-ready web and desktop software applications.\n" +
                       "• Full Stack Developer: Working on end-to-end features using modern stacks like MERN (React, Express, Node.js) or .NET + React.\n" +
                       "• Cloud Support & DevOps Engineer: Automating deployments and managing microservices infrastructure using Docker, Kubernetes, and AWS.\n" +
                       "• Database Administrator / Engineer: Managing relational databases, writing complex SQL queries, and optimizing PostgreSQL servers.\n" +
                       "• QA Automation Engineer: Building automated test suites to maintain application quality.\n\n" +
                       "To maximize your placement prospects, focus heavily on practicing DSA (graphs, dynamic programming) and completing your active resume ATS verification.";
            }

            if (prompt.Contains("role") && (prompt.Contains("software developer") || prompt.Contains("developer") || prompt.Contains("sde")))
            {
                return "The role of a Software Developer (SDE) is to design, implement, test, and maintain software programs that solve complex real-world problems. In a production environment, developers collaborate across teams to build scalable and reliable user experiences.\n\n" +
                       "Main responsibilities of a developer include:\n" +
                       "• System & Database Design: Planning clean software architectures, data structures, and database schemas before writing code.\n" +
                       "• Software Development: Writing clean, efficient, and well-documented code in languages like JavaScript, TypeScript, C#, Java, or Python.\n" +
                       "• Quality Assurance: Writing unit and integration tests to ensure code correctness and robust edge-case handling.\n" +
                       "• Deployment & CI/CD: Building, packaging, and deploying code using containerization (Docker) and automated pipelines.\n" +
                       "• Refactoring & Debugging: Identifying performance bottlenecks, resolving bugs, and upgrading legacy codebases.\n\n" +
                       "A successful developer balances technical coding skills with strong communication, problem-solving, and adaptability to new engineering stacks.";
            }

            if (prompt.Contains("gap") || prompt.Contains("skill"))
            {
                if (request.SkillGaps != null && request.SkillGaps.Count > 0)
                {
                    var gapsStr = string.Join("\n", request.SkillGaps.Select(g => $"• {g.Skill}: Proficiency {g.Current}% vs Target {g.Target}% (Gap: {g.Target - g.Current}%)"));
                    return $"Hi {name}, here is your current Skill Gap Analysis:\n{gapsStr}\n\nI recommend focusing on the modules with the highest gaps (like System Design) to reach your target placement readiness.";
                }
                return $"Hi {name}, based on your profile, you have critical gaps in: \n• System Design (current 35% vs target 80%)\n• Database Tuning (current 60% vs target 75%)\n• Docker/K8s (current 20% vs target 60%).";
            }
            if (prompt.Contains("eligible") || prompt.Contains("eligibility"))
            {
                return $"Based on your {degree} profile with {cgpa} CGPA, you are highly eligible for the upcoming SDE recruitment drives at Google and Microsoft (Cutoff: 7.5 CGPA). Ensure you complete the resume verification queue in the student dashboard.";
            }
            if (prompt.Contains("ats") || prompt.Contains("resume"))
            {
                return $"Your current ATS score matches at {score}%. To boost it to 90%+, consider explicitly adding keywords like 'PostgreSQL', 'Docker', and 'Microservices design' which are highly sought after by recruiters this placement week.";
            }
            if (prompt.Contains("dsa") || prompt.Contains("topics"))
            {
                return "Active recruiter assessments focus heavily on: \n1. Graphs (Detecting cycles, DFS/BFS traversals)\n2. Dynamic Programming (Knapsack problem, state transitions)\n3. Relational databases (PostgreSQL indices, query optimization)";
            }
            if (prompt.Contains("interview"))
            {
                return "You can practice in real-time under the 'AI Mock Interviews' dashboard using speech-to-text. I recommend selecting the System Design focus round to address your primary gaps.";
            }

            return $"Hi {name}, I've analyzed your query. To optimize your placement strategy, I recommend focusing on DSA cycle detection, reviewing your active resume ATS keyword indicators, and checking the Eligibility Rules list.";
        }

        public record ChatRequest(
            string Prompt,
            string? FullName = null,
            string? Degree = null,
            string? University = null,
            string? CGPA = null,
            string? EnrollmentId = null,
            string? Interests = null,
            string? Certifications = null,
            string? Projects = null,
            string? RoleSelection = null,
            string? Languages = null,
            int? ScreenScore = null,
            int? PredictProb = null,
            List<SkillGapItem>? SkillGaps = null,
            string? ActivePage = null
        );

        public record SkillGapItem(string Skill, int Current, int Target, string Color);
    }
}
