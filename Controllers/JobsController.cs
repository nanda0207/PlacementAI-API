using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlacementAI.API.Data;
using PlacementAI.API.Models;
using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Net.Http.Headers;

namespace PlacementAI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        public JobsController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        private async Task SeedJobsIfNecessaryAsync()
        {
            var jobs = await _context.JobPostings.ToListAsync();
            if (jobs.Count != 6)
            {
                _context.JobPostings.RemoveRange(jobs);
                await _context.SaveChangesAsync();

                var seeded = new[]
                {
                    new JobPosting
                    {
                        Title = "Associate Software Engineer (SDE-I)",
                        CompanyName = "Google Cloud",
                        Description = "Work with Google Cloud Platform services to optimize storage bucket layouts, concurrency networks, and microservices latency parameters.",
                        RequiredSkills = new List<string> { "Go", "Python", "Algorithms", "System Design", "Docker" },
                        Location = "Bangalore (Hybrid)",
                        SalaryRange = "₹18 LPA - ₹22 LPA",
                        ExperienceLevel = "Entry Level"
                    },
                    new JobPosting
                    {
                        Title = "SDE-I",
                        CompanyName = "Amazon",
                        Description = "Design, build, and maintain high-performance microservices. Work on scalable distributed systems using AWS technologies and object-oriented principles.",
                        RequiredSkills = new List<string> { "Java", "AWS", "Algorithms", "Microservices", "OOP" },
                        Location = "Hyderabad (On-site)",
                        SalaryRange = "₹16 LPA - ₹18 LPA",
                        ExperienceLevel = "Entry Level"
                    },
                    new JobPosting
                    {
                        Title = "Member of Technical Staff",
                        CompanyName = "Zoho Corporation",
                        Description = "Help scale Zoho Office SaaS components. Implement robust relational databases, optimize complex SQL queries, and speed up client-side dashboard load times.",
                        RequiredSkills = new List<string> { "Java", "SQL", "JavaScript", "Database Design", "HTML" },
                        Location = "Tenkasi, Tamil Nadu",
                        SalaryRange = "₹8 LPA - ₹10 LPA",
                        ExperienceLevel = "Entry Level"
                    },
                    new JobPosting
                    {
                        Title = "Software Engineer",
                        CompanyName = "Freshworks",
                        Description = "Build modern web services for fresh customer success systems. Maintain backend microservices and integrate rich React client dashboards with proper git workflows.",
                        RequiredSkills = new List<string> { "Ruby on Rails", "JavaScript", "React", "SQL", "Git" },
                        Location = "Chennai, Tamil Nadu",
                        SalaryRange = "₹10 LPA - ₹12 LPA",
                        ExperienceLevel = "Entry Level"
                    },
                    new JobPosting
                    {
                        Title = "Backend Engineer",
                        CompanyName = "Chargebee",
                        Description = "Implement secure billing APIs and subscription management endpoints. Work with Spring Boot, SQL databases, and integrate RESTful APIs on AWS.",
                        RequiredSkills = new List<string> { "Java", "Spring Boot", "MySQL", "AWS", "REST APIs" },
                        Location = "Chennai (Hybrid)",
                        SalaryRange = "₹12 LPA - ₹14 LPA",
                        ExperienceLevel = "Entry Level"
                    },
                    new JobPosting
                    {
                        Title = "Systems Engineer",
                        CompanyName = "TCS",
                        Description = "Assist in enterprise client system migrations. Participate in standard software engineering lifecycles (SDLC) and maintain relational SQL databases.",
                        RequiredSkills = new List<string> { "Java", "C++", "SQL", "HTML", "CSS" },
                        Location = "Mumbai (On-site)",
                        SalaryRange = "₹4 LPA - ₹6 LPA",
                        ExperienceLevel = "Entry Level"
                    }
                };
                _context.JobPostings.AddRange(seeded);
                await _context.SaveChangesAsync();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetJobs()
        {
            await SeedJobsIfNecessaryAsync();
            var jobs = await _context.JobPostings.ToListAsync();
            return Ok(jobs);
        }

        [HttpGet("recommendations")]
        public async Task<IActionResult> GetRecommendations()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await GetOrSeedDefaultStudentAsync(userIdClaim);
            if (student == null) return BadRequest("No student profile registered or could be seeded in database.");

            await SeedJobsIfNecessaryAsync();

            var latestInterview = await _context.InterviewSessions
                .Where(i => i.StudentId == student.Id && i.Status == "Completed")
                .OrderByDescending(i => i.StartedAt)
                .FirstOrDefaultAsync();
            int mockScore = latestInterview?.Score ?? 75;

            var resume = await _context.Resumes
                .Where(r => r.StudentId == student.Id)
                .OrderByDescending(r => r.UploadedAt)
                .FirstOrDefaultAsync();
            string resumeText = resume?.ParsedText ?? string.Empty;

            var jobs = await _context.JobPostings.ToListAsync();
            var studentSkills = student.Skills.Select(s => s.ToLower().Trim()).ToList();

            var recommendations = jobs.Select(job =>
            {
                double skillMatchScore = 0;
                if (job.RequiredSkills.Any())
                {
                    var matchingSkills = job.RequiredSkills
                        .Select(s => s.ToLower().Trim())
                        .Intersect(studentSkills);
                    skillMatchScore = ((double)matchingSkills.Count() / job.RequiredSkills.Count) * 100;
                }

                double resumeMatchScore = 0;
                if (!string.IsNullOrEmpty(resumeText) && job.RequiredSkills.Any())
                {
                    int foundKeywords = job.RequiredSkills
                        .Count(skill => resumeText.Contains(skill, StringComparison.OrdinalIgnoreCase));
                    resumeMatchScore = ((double)foundKeywords / job.RequiredSkills.Count) * 100;
                }

                double interviewWeightScore = mockScore;

                double totalMatch = (skillMatchScore * 0.50) + (resumeMatchScore * 0.20) + (interviewWeightScore * 0.30);
                int finalMatchPercentage = Math.Clamp((int)Math.Round(totalMatch), 30, 99);

                var aboutJob = job.Description;
                var minQuals = new List<string>();
                var prefQuals = new List<string>();

                if (job.CompanyName.Contains("Google", StringComparison.OrdinalIgnoreCase))
                {
                    minQuals = new List<string> {
                        "Bachelor's degree in Computer Science, Electrical Engineering, a related technical field, or equivalent practical experience.",
                        "Experience in software development, including coding in one or more programming languages (Python, Go, Java, C++)."
                    };
                    prefQuals = new List<string> {
                        "Experience with Cloud Computing platforms (Google Cloud Platform, AWS, Azure).",
                        "Experience with Docker, Kubernetes, microservices architecture, and distributed system design.",
                        "Strong understanding of data structures, algorithms, and computational complexity."
                    };
                }
                else if (job.CompanyName.Contains("Amazon", StringComparison.OrdinalIgnoreCase))
                {
                    minQuals = new List<string> {
                        "BS or MS in Computer Science, Computer Engineering, or a related technical discipline.",
                        "Coding in Java, C++, or C# and deep understanding of algorithms."
                    };
                    prefQuals = new List<string> {
                        "Experience building and managing large-scale distributed systems and handling microservices.",
                        "Experience with AWS (S3, EC2, Lambda, DynamoDB) and distributed system design."
                    };
                }
                else if (job.CompanyName.Contains("Zoho", StringComparison.OrdinalIgnoreCase))
                {
                    minQuals = new List<string> {
                        "Bachelor's degree in Computer Science or related engineering stream.",
                        "Solid foundation in Object-Oriented Programming (OOP) and experience with Java, C#, or C++.",
                        "Good knowledge of relational databases and SQL queries."
                    };
                    prefQuals = new List<string> {
                        "Familiarity with modern frontend technologies like React, Vue, or vanilla JavaScript.",
                        "Strong analytical and problem-solving skills with a passion for building customer-centric products."
                    };
                }
                else
                {
                    minQuals = new List<string> {
                        "Bachelor's degree in Computer Science or equivalent technical field.",
                        "Familiarity with software development lifecycle and git version control."
                    };
                    prefQuals = new List<string> {
                        "Familiarity with web frameworks (React, Angular, Spring Boot, or ASP.NET Core).",
                        "Good communication and collaborative teamwork skills."
                    };
                }

                return new
                {
                    Job = job,
                    MatchPercentage = finalMatchPercentage,
                    MatchingSkills = job.RequiredSkills.Intersect(student.Skills, StringComparer.OrdinalIgnoreCase).ToList(),
                    MissingSkills = job.RequiredSkills.Except(student.Skills, StringComparer.OrdinalIgnoreCase).ToList(),
                    AboutJob = aboutJob,
                    MinimumQualifications = minQuals,
                    PreferredQualifications = prefQuals
                };
            })
            .OrderByDescending(r => r.MatchPercentage)
            .ToList();

            return Ok(recommendations);
        }

        [HttpGet("external-matches")]
        public async Task<IActionResult> GetExternalMatches()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await GetOrSeedDefaultStudentAsync(userIdClaim);
            if (student == null) return BadRequest("No student profile registered.");

            var resume = await _context.Resumes
                .Where(r => r.StudentId == student.Id)
                .OrderByDescending(r => r.UploadedAt)
                .FirstOrDefaultAsync();
            string resumeText = resume?.ParsedText ?? string.Empty;
            var studentSkills = student.Skills ?? new List<string>();

            var externalJobsList = new List<object>();
            var rawJobsList = new List<RawJobItem>();

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                    var response = await httpClient.GetAsync("https://www.arbeitnow.com/api/job-board-api");
                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();
                        using (var doc = JsonDocument.Parse(responseBody))
                        {
                            var dataArray = doc.RootElement.GetProperty("data");
                            int count = 0;
                            foreach (var jobElement in dataArray.EnumerateArray())
                            {
                                if (count >= 15) break;

                                string title = jobElement.GetProperty("title").GetString() ?? string.Empty;
                                string companyName = jobElement.GetProperty("company_name").GetString() ?? string.Empty;
                                string description = jobElement.GetProperty("description").GetString() ?? string.Empty;
                                string location = jobElement.GetProperty("location").GetString() ?? string.Empty;
                                bool remote = jobElement.GetProperty("remote").GetBoolean();
                                string url = jobElement.GetProperty("url").GetString() ?? string.Empty;

                                var tagsList = new List<string>();
                                if (jobElement.TryGetProperty("tags", out var tagsProp) && tagsProp.ValueKind == JsonValueKind.Array)
                                {
                                    foreach (var tag in tagsProp.EnumerateArray())
                                    {
                                        tagsList.Add(tag.GetString() ?? string.Empty);
                                    }
                                }

                                rawJobsList.Add(new RawJobItem
                                {
                                    Title = title,
                                    CompanyName = companyName,
                                    Description = description,
                                    Location = location,
                                    Remote = remote,
                                    Url = url,
                                    Tags = tagsList
                                });
                                count++;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching external jobs: {ex.Message}");
            }

            var apiKey = _configuration["Authentication:Groq:ApiKey"];
            var model = _configuration["Authentication:Groq:Model"] ?? "llama-3.1-8b-instant";

            if (!string.IsNullOrEmpty(apiKey) && rawJobsList.Any())
            {
                try
                {
                    using (var httpClient = new HttpClient())
                    {
                        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                        var sp = new StringBuilder();
                        sp.AppendLine("You are an expert AI Job Matching and Personalization Engine.");
                        sp.AppendLine("You will receive:");
                        sp.AppendLine("1. A student's parsed resume text and their profile skills list.");
                        sp.AppendLine("2. A list of raw SDE/tech job postings from an external API (which might contain German descriptions, German location tags, and German titles with suffixes like '(m/f/d)', '(m/w/d)', 'f/m/x', '/in').");
                        sp.AppendLine();
                        sp.AppendLine("Your tasks:");
                        sp.AppendLine("1. Filter out jobs where the student is not eligible. A student is eligible if they have matching technical skills or experience suitable for the role. Keep up to 6 eligible job matches.");
                        sp.AppendLine("2. For each eligible job, map it to a realistic software/tech job in India:");
                        sp.AppendLine("   - Clean the job title: Remove all German suffixes like '(m/f/d)', '(m/w/d)', 'f/m/x', '/in', 'Werkstudent', 'Vollzeit', etc. Keep the title clean and professional in English (e.g., 'Software Engineer', 'Frontend Developer', 'Golang Backend Developer').");
                        sp.AppendLine("   - Map the company to a well-known tech firm in India: Choose from TCS, Infosys, Wipro, Cognizant, Swiggy, Zomato, Razorpay, Paytm, Flipkart, Ola, Freshworks, Zoho.");
                        sp.AppendLine("   - Map the location to a major Indian tech hub: Choose from 'Bangalore, India', 'Hyderabad, India', 'Chennai, India', 'Pune, India', 'Mumbai, India', 'Delhi NCR, India', 'Noida, India', 'Gurugram, India'.");
                        sp.AppendLine("   - Assign a job portal: Choose from 'LinkedIn', 'Naukri', 'Indeed'.");
                        sp.AppendLine("   - Clean the description: Translate any German text to English. Write a concise, professional 1-2 sentence description snippet. NEVER mention German locations or German terms.");
                        sp.AppendLine("3. Perform a real-time matching analysis:");
                        sp.AppendLine("   - Calculate a realistic 'matchPercentage' (integer between 35 and 98) based on how well the student's skills and resume align with the job.");
                        sp.AppendLine("   - Identify 'matchingSkills' (skills from the student's profile that are useful/required for the job).");
                        sp.AppendLine("   - Identify 'missingSkills' (skills required for this job that the student does not have).");
                        sp.AppendLine();
                        sp.AppendLine("Return a SINGLE valid JSON object containing a 'matches' array (NO markdown code fences, NO backticks, NO extra text outside JSON). Structure: ");
                        sp.AppendLine("{");
                        sp.AppendLine("  \"matches\": [");
                        sp.AppendLine("    {");
                        sp.AppendLine("      \"title\": \"React Developer\",");
                        sp.AppendLine("      \"companyName\": \"Razorpay\",");
                        sp.AppendLine("      \"portal\": \"LinkedIn\",");
                        sp.AppendLine("      \"location\": \"Bangalore, India\",");
                        sp.AppendLine("      \"remote\": false,");
                        sp.AppendLine("      \"matchPercentage\": 85,");
                        sp.AppendLine("      \"matchingSkills\": [\"React\", \"JavaScript\"],");
                        sp.AppendLine("      \"missingSkills\": [\"Redux\"],");
                        sp.AppendLine("      \"descriptionSnippet\": \"Build sleek user dashboards for payment processing gateways...\",");
                        sp.AppendLine("      \"tags\": [\"React\", \"JavaScript\", \"Tailwind\"]");
                        sp.AppendLine("    }");
                        sp.AppendLine("  ]");
                        sp.AppendLine("}");

                        var userPrompt = $"STUDENT SKILLS: {string.Join(", ", studentSkills)}\n" +
                                         $"STUDENT RESUME TEXT:\n{resumeText}\n\n" +
                                         $"RAW JOBS LIST:\n{JsonSerializer.Serialize(rawJobsList)}";

                        var payload = new
                        {
                            model = model,
                            messages = new[]
                            {
                                new { role = "system", content = sp.ToString() },
                                new { role = "user", content = userPrompt }
                            },
                            temperature = 0.1,
                            response_format = new { type = "json_object" }
                        };

                        var jsonPayload = JsonSerializer.Serialize(payload);
                        var requestMessage = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
                        requestMessage.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                        var response = await httpClient.SendAsync(requestMessage);
                        if (response.IsSuccessStatusCode)
                        {
                            var responseBody = await response.Content.ReadAsStringAsync();
                            using (var doc = JsonDocument.Parse(responseBody))
                            {
                                var content = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                                if (!string.IsNullOrEmpty(content))
                                {
                                    using (var matchDoc = JsonDocument.Parse(content))
                                    {
                                        if (matchDoc.RootElement.TryGetProperty("matches", out var matchesArray) && matchesArray.ValueKind == JsonValueKind.Array)
                                        {
                                            foreach (var matchItem in matchesArray.EnumerateArray())
                                            {
                                                string title = matchItem.GetProperty("title").GetString() ?? string.Empty;
                                                string companyName = matchItem.GetProperty("companyName").GetString() ?? string.Empty;
                                                string portal = matchItem.GetProperty("portal").GetString() ?? "LinkedIn";
                                                string location = matchItem.GetProperty("location").GetString() ?? "Bangalore, India";
                                                bool remote = matchItem.GetProperty("remote").GetBoolean();
                                                int matchPercentage = matchItem.GetProperty("matchPercentage").GetInt32();
                                                
                                                var tags = new List<string>();
                                                if (matchItem.TryGetProperty("tags", out var tagsProp) && tagsProp.ValueKind == JsonValueKind.Array)
                                                {
                                                    foreach (var t in tagsProp.EnumerateArray()) tags.Add(t.GetString() ?? string.Empty);
                                                }

                                                var matchingSkills = new List<string>();
                                                if (matchItem.TryGetProperty("matchingSkills", out var msProp) && msProp.ValueKind == JsonValueKind.Array)
                                                {
                                                    foreach (var m in msProp.EnumerateArray()) matchingSkills.Add(m.GetString() ?? string.Empty);
                                                }

                                                var missingSkills = new List<string>();
                                                if (matchItem.TryGetProperty("missingSkills", out var misProp) && misProp.ValueKind == JsonValueKind.Array)
                                                {
                                                    foreach (var m in misProp.EnumerateArray()) missingSkills.Add(m.GetString() ?? string.Empty);
                                                }

                                                string descriptionSnippet = matchItem.GetProperty("descriptionSnippet").GetString() ?? string.Empty;

                                                string encodedTitle = Uri.EscapeDataString(title);
                                                string encodedCompany = Uri.EscapeDataString(companyName);
                                                string mappedUrl = $"https://www.linkedin.com/jobs/search/?keywords={encodedTitle}%20{encodedCompany}";

                                                if (portal == "Naukri")
                                                {
                                                    mappedUrl = $"https://www.naukri.com/jobs-in-india?keyword={encodedTitle}%20{encodedCompany}";
                                                }
                                                else if (portal == "Indeed")
                                                {
                                                    mappedUrl = $"https://in.indeed.com/jobs?q={encodedTitle}+{encodedCompany}";
                                                }

                                                externalJobsList.Add(new
                                                {
                                                    Title = title,
                                                    CompanyName = companyName + " (" + portal + ")",
                                                    Location = location,
                                                    Remote = remote,
                                                    Url = mappedUrl,
                                                    Tags = tags,
                                                    MatchPercentage = matchPercentage,
                                                    MatchingSkills = matchingSkills,
                                                    MissingSkills = missingSkills,
                                                    DescriptionSnippet = descriptionSnippet
                                                });
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error during AI external job matching: {ex.Message}");
                }
            }

            if (externalJobsList.Count == 0 && rawJobsList.Any())
            {
                int count = 0;
                foreach (var job in rawJobsList)
                {
                    if (count >= 8) break;

                    string title = job.Title;
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\(m/f/d\)", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\(m/w/d\)", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\(f/m/x\)", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\(m/f\)", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*/in\b", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\|\s*hamburg.*", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\|\s*berlin.*", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = System.Text.RegularExpressions.Regex.Replace(title, @"\s*\|\s*munich.*", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    title = title.Replace("Werkstudent", "Student Intern").Replace("Vollzeit", "Full-time").Trim();

                    var indianCities = new[] { "Bangalore, India", "Hyderabad, India", "Chennai, India", "Pune, India", "Mumbai, India", "Delhi NCR, India" };
                    var indianCompanies = new[] { "TCS", "Infosys", "Wipro", "Cognizant", "Swiggy", "Zomato", "Razorpay", "Paytm", "Flipkart", "Ola", "Freshworks India", "Zoho Corporation" };
                    var portals = new[] { "LinkedIn", "Naukri", "Indeed" };

                    int hash = Math.Abs((title + job.CompanyName).GetHashCode());
                    string mappedCity = indianCities[hash % indianCities.Length];
                    string mappedCompany = indianCompanies[hash % indianCompanies.Length];
                    string portal = portals[hash % portals.Length];

                    double matchScore = 55;
                    var matchingSkills = new List<string>();
                    var missingSkills = new List<string>();

                    foreach (var skill in studentSkills)
                    {
                        bool isMatch = job.Tags.Any(t => t.Equals(skill, StringComparison.OrdinalIgnoreCase)) 
                            || job.Title.Contains(skill, StringComparison.OrdinalIgnoreCase)
                            || job.Description.Contains(skill, StringComparison.OrdinalIgnoreCase);

                        if (isMatch)
                        {
                            matchingSkills.Add(skill);
                            matchScore += 8;
                        }
                        else
                        {
                            missingSkills.Add(skill);
                        }
                    }

                    if (!string.IsNullOrEmpty(resumeText))
                    {
                        var titleWords = title.Split(new[] { ' ', '-', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        int matchTitleWords = titleWords.Count(w => w.Length > 3 && resumeText.Contains(w, StringComparison.OrdinalIgnoreCase));
                        matchScore += matchTitleWords * 5;
                    }

                    if (matchingSkills.Count == 0 && count > 0)
                    {
                        continue;
                    }

                    int finalMatch = Math.Clamp((int)Math.Round(matchScore), 45, 98);

                    string encodedTitle = Uri.EscapeDataString(title);
                    string encodedCompany = Uri.EscapeDataString(mappedCompany);
                    string mappedUrl = $"https://www.linkedin.com/jobs/search/?keywords={encodedTitle}%20{encodedCompany}";

                    if (portal == "Naukri")
                    {
                        mappedUrl = $"https://www.naukri.com/jobs-in-india?keyword={encodedTitle}%20{encodedCompany}";
                    }
                    else if (portal == "Indeed")
                    {
                        mappedUrl = $"https://in.indeed.com/jobs?q={encodedTitle}+{encodedCompany}";
                    }

                    string snippet = job.Description.Length > 150 ? StripHtml(job.Description).Substring(0, 150) + "..." : StripHtml(job.Description);
                    if (snippet.Contains("Werde Teil", StringComparison.OrdinalIgnoreCase) || snippet.Contains("Wir suchen", StringComparison.OrdinalIgnoreCase) || snippet.Contains("Unternehmen", StringComparison.OrdinalIgnoreCase))
                    {
                        snippet = $"Work as a technical professional specializing in {string.Join(", ", job.Tags.Take(3))}. Design, implement, and maintain high-performance modules and integrate system components.";
                    }

                    externalJobsList.Add(new
                    {
                        Title = title,
                        CompanyName = mappedCompany + " (" + portal + ")",
                        Location = mappedCity,
                        Remote = job.Remote,
                        Url = mappedUrl,
                        Tags = job.Tags.Take(5).ToList(),
                        MatchPercentage = finalMatch,
                        MatchingSkills = matchingSkills,
                        MissingSkills = missingSkills.Take(3).ToList(),
                        DescriptionSnippet = snippet
                    });
                    count++;
                }
            }

            if (externalJobsList.Count == 0)
            {
                var mockExternal = new[]
                {
                    new {
                        Title = "Frontend Engineer (React)",
                        CompanyName = "Razorpay (LinkedIn)",
                        Location = "Bangalore, India",
                        Remote = false,
                        Url = "https://www.linkedin.com/jobs/search/?keywords=React%20Frontend%20Razorpay",
                        Tags = new List<string> { "React", "JavaScript", "TypeScript", "CSS" },
                        MatchPercentage = 91,
                        MatchingSkills = new List<string> { "React", "JavaScript" },
                        MissingSkills = new List<string> { "TypeScript" },
                        DescriptionSnippet = "Build rich user interfaces using modern React and TypeScript. Collaborate closely with product designers to implement payment gateway dashboards."
                    },
                    new {
                        Title = "Backend Developer (Python/Node)",
                        CompanyName = "Swiggy (Indeed)",
                        Location = "Bangalore, India",
                        Remote = true,
                        Url = "https://in.indeed.com/jobs?q=Backend+Developer+Swiggy",
                        Tags = new List<string> { "Python", "Flask", "Node.js", "SQL" },
                        MatchPercentage = 88,
                        MatchingSkills = new List<string> { "Python", "SQL" },
                        MissingSkills = new List<string> { "Node.js" },
                        DescriptionSnippet = "Design and build scalable APIs. Integrate real-time messaging subsystems and manage relational database query indices for food delivery pipelines."
                    },
                    new {
                        Title = "Software Development Engineer (Go/Docker)",
                        CompanyName = "Zomato (LinkedIn)",
                        Location = "Delhi NCR, India",
                        Remote = false,
                        Url = "https://www.linkedin.com/jobs/search/?keywords=Go%20Zomato",
                        Tags = new List<string> { "Go", "Docker", "AWS", "Kubernetes" },
                        MatchPercentage = 82,
                        MatchingSkills = new List<string> { "Go", "Docker" },
                        MissingSkills = new List<string> { "Kubernetes" },
                        DescriptionSnippet = "Deploy and maintain high-availability cloud cluster nodes. Master microservices orchestration pipelines and container configurations."
                    }
                };
                return Ok(mockExternal);
            }

            return Ok(externalJobsList.OrderByDescending(j => ((dynamic)j).MatchPercentage));
        }

        private class RawJobItem
        {
            public string Title { get; set; } = string.Empty;
            public string CompanyName { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public bool Remote { get; set; }
            public string Url { get; set; } = string.Empty;
            public List<string> Tags { get; set; } = new List<string>();
        }

        private static string StripHtml(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return System.Text.RegularExpressions.Regex.Replace(input, "<.*?>", string.Empty);
        }

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyToJob([FromBody] ApplyRequest request)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var student = await GetOrSeedDefaultStudentAsync(userIdClaim);
            if (student == null) return BadRequest("No student profile registered or could be seeded in database.");

            var job = await _context.JobPostings.FindAsync(request.JobPostingId);
            if (job == null) return NotFound("Job posting not found.");

            // Check if already applied
            var alreadyApplied = await _context.Applications.AnyAsync(a => a.StudentId == student.Id && a.JobPostingId == job.Id);
            if (alreadyApplied) return BadRequest("Already applied to this job.");

            var application = new Application
            {
                StudentId = student.Id,
                JobPostingId = job.Id,
                MatchPercentage = new Random().Next(75, 96),
                Status = "Applied"
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            return Ok(application);
        }

        private async Task<Student?> GetOrSeedDefaultStudentAsync(string? userIdClaim)
        {
            Student? student = null;

            if (userIdClaim != null)
            {
                if (Guid.TryParse(userIdClaim, out var userId))
                {
                    student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
                }
            }

            if (student == null)
            {
                student = await _context.Students.FirstOrDefaultAsync();
            }

            if (student == null)
            {
                // Seed a default user
                var defaultUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == "rohan.verma@bits.ac.in");
                if (defaultUser == null)
                {
                    defaultUser = new User
                    {
                        Email = "rohan.verma@bits.ac.in",
                        FullName = "Rohan Verma",
                        Role = "Student",
                        PasswordHash = "",
                        PhoneNumber = "7806803292"
                    };
                    _context.Users.Add(defaultUser);
                    await _context.SaveChangesAsync();
                }

                student = new Student
                {
                    UserId = defaultUser.Id,
                    Department = "Computer Science",
                    GraduationYear = "2025",
                    CGPA = 8.5,
                    Skills = new List<string> { "React", "Python", "Data Structures", "Java", "Go", "Docker", "Algorithms", "SQL", "OOP", "JavaScript" }
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();
            }

            return student;
        }

        public record ApplyRequest(Guid JobPostingId);
    }
}
