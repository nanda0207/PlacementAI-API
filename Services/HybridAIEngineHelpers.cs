using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public partial class AIEngineService
    {
        private async Task<ResumeExtractedData?> ExtractResumeDataAsync(string apiKey, string model, string resumeText)
        {
            var systemPrompt = @"You are an expert technical recruiter AI. Extract the exact structural data from the resume.
Output strict JSON only. Be deterministic — always return the same output for the same input.

CRITICAL RULE FOR EXPERIENCE: You MUST explicitly detect and count the following keywords as valid Experience: 'Intern', 'Internship', 'Industrial Training', 'Virtual Internship', 'Apprenticeship', 'Training Program', 'Microsoft Internship', 'Eduskills Internship'. Do not return 0 years if these are present!

CRITICAL INSTRUCTION: Implement a Skill Inference Layer.
Do not just extract explicit keywords. You MUST deeply infer implicit technical skills from project descriptions and experience points.
Example: If a project says 'Built AI crop disease detection system using TensorFlow', your Inference Layer MUST derive: ['Machine Learning', 'Computer Vision', 'Model Training', 'Image Classification', 'TensorFlow'] even if the student never wrote 'Machine Learning' explicitly.
Populate these inferred skills into the respective 'skills', 'frameworks', and 'projects.skillsDerived' arrays. Profile the candidate natively and dynamically predict their top career paths based on this inferred data.

CRITICAL SKILL CLEANLINESS RULE: Each element in the 'skills', 'frameworks', and 'cloudAndDevOps' arrays MUST be a proper, single-word or short multi-word technology name, tool, framework, library, language, or standard industry concept (e.g., 'React', 'TypeScript', 'Node.js', 'PostgreSQL', 'Docker', 'Machine Learning', 'Git'). You MUST NEVER extract descriptive phrases, prepositions, verbs, or text fragments (e.g., do NOT extract 'focusing on industrial automation', 'and data-driven', 'understanding', 'solutions for manufacturing', etc.). Keep skills clean, concise, and professional.

{
  ""candidateName"": ""John Doe"",
  ""skills"": [""Java"", ""Python""],
  ""frameworks"": [""Spring Boot""],
  ""cloudAndDevOps"": [""Docker""],
  ""certifications"": [""AWS Certified""],
  ""projects"": [
     {
        ""projectName"": ""E-Commerce Platform"",
        ""complexity"": ""Advanced"",
        ""domain"": ""Web Development"",
        ""architecture"": ""Microservices"",
        ""skillsDerived"": [""Java"", ""Spring Boot"", ""Docker""],
        ""industryRelevance"": ""High""
     }
  ],
  ""experience"": [""Cybersecurity Intern"", ""AI Intern - Microsoft""],
  ""experienceYears"": 1,
  ""confidenceScore"": 95,
  ""profile"": {
     ""candidateType"": ""Backend Developer"",
     ""experienceLevel"": ""Fresher"",
     ""strengthAreas"": [""Java"", ""Backend APIs""],
     ""weakAreas"": [""Frontend"", ""UI/UX""]
  },
  ""careerPaths"": [
     { ""role"": ""AI Engineer"", ""matchPercentage"": 84 },
     { ""role"": ""Data Analyst"", ""matchPercentage"": 81 },
     { ""role"": ""Software Engineer"", ""matchPercentage"": 63 }
  ]
}";
            
            var content = await CallLlmApiAsync(systemPrompt, $"Resume Text:\n{resumeText}", forceJson: true);
            if (!string.IsNullOrEmpty(content))
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<ResumeExtractedData>(content, options);
            }
            return null;
        }

        private MatchingEngineResult CalculateMatchingScore(ResumeExtractedData extracted, string targetRole)
        {
            var result = new MatchingEngineResult();
            
            // Database lookup for Role Requirements
            var roleReq = _dbContext.RoleRequirements.FirstOrDefault(r => r.RoleName.ToLower() == targetRole.ToLower());
            
            List<string> requiredSkills = new();
            if (roleReq != null)
            {
                try { requiredSkills = JsonSerializer.Deserialize<List<string>>(roleReq.RequiredSkillsJson) ?? new(); } catch { }
            }
            
            // Fallback if DB empty or not seeded
            if (requiredSkills.Count == 0)
            {
                var fallbackKb = MasterRoleKnowledgeBase.GetRole(targetRole);
                requiredSkills = fallbackKb.Programming.Concat(fallbackKb.Cloud).Concat(fallbackKb.DevOps).Concat(fallbackKb.Architecture).Concat(fallbackKb.CoreConcepts).ToList();
            }

            var allCandidateSkills = extracted.Skills.Concat(extracted.Frameworks).Concat(extracted.CloudAndDevOps).Select(s => s.ToLower()).ToList();
            // Also include implicit skills derived from deep project intelligence
            foreach (var proj in extracted.Projects)
            {
                allCandidateSkills.AddRange(proj.SkillsDerived.Select(s => s.ToLower()));
            }
            allCandidateSkills = allCandidateSkills.Distinct().ToList();

            double skillsMatchScore = 0;
            foreach (var req in requiredSkills)
            {
                var reqLower = req.ToLower();
                bool found = allCandidateSkills.Any(s => s.Contains(reqLower) || reqLower.Contains(s));
                
                if (found)
                {
                    result.SkillsFound.Add(req);
                    skillsMatchScore++;
                }
                else
                {
                    result.SkillsMissing.Add(req);
                }
            }

            double skillScorePercent = requiredSkills.Count == 0 ? 100 : (skillsMatchScore / requiredSkills.Count) * 100;
            
            // FULLY DETERMINISTIC SCORING — No randomness
            // Skills 30%, Projects 25%, Internships 15%, Certifications 10%, Education 10%, Resume Quality 10%
            double projScore = Math.Min(100, extracted.ProjectsCount * 33.3); // max 3 projects = 100%
            double internScore = Math.Min(100, extracted.ExperienceYears * 50); // 2 yrs = 100% for freshers
            double certScore = Math.Min(100, extracted.Certifications.Count * 50);
            double eduScore = 100; // Degree assumed to exist at baseline
            double resumeQuality = extracted.ConfidenceScore > 0 ? extracted.ConfidenceScore : 70;

            // REMOVED: new Random().Next(70, 95) — was the source of score randomness
            // ATS compliance is now derived deterministically from confidence score
            double atsQuality = Math.Clamp(resumeQuality * 0.9, 60, 95);
            
            double finalScore = (skillScorePercent * 0.30) + 
                                (projScore * 0.25) + 
                                (internScore * 0.15) + 
                                (certScore * 0.10) + 
                                (eduScore * 0.10) + 
                                (resumeQuality * 0.05) + 
                                (atsQuality * 0.05);

            result.MatchScore = (int)Math.Round(finalScore);
            result.AtsScore = (int)Math.Round(atsQuality);
            
            return result;
        }

        private List<EvidenceStoreItem> GenerateEvidenceStore(MatchingEngineResult matchingResult, ResumeExtractedData extracted)
        {
            var evidenceStore = new List<EvidenceStoreItem>();
            foreach (var skill in matchingResult.SkillsFound)
            {
                var evidenceList = new List<string>();
                int confidenceScore = 0;

                // 1. Skills Section Weight
                if (extracted.Skills.Concat(extracted.Frameworks).Concat(extracted.CloudAndDevOps).Any(s => s.Equals(skill, StringComparison.OrdinalIgnoreCase)))
                {
                    evidenceList.Add("Listed in Skills Section");
                    confidenceScore += 45;
                }
                
                // 2. Project Evidence Weight
                var derivedProjects = extracted.Projects.Where(p => p.SkillsDerived.Any(s => s.Equals(skill, StringComparison.OrdinalIgnoreCase))).ToList();
                if (derivedProjects.Any())
                {
                    foreach (var dp in derivedProjects)
                        evidenceList.Add($"Derived from project '{dp.ProjectName}'");
                    confidenceScore += 35;
                }

                // 3. Internship/Experience Evidence Weight
                if (extracted.Experience.Any(e => e.Contains(skill, StringComparison.OrdinalIgnoreCase)))
                {
                    evidenceList.Add("Verified by Internship/Experience");
                    confidenceScore += 40;
                }

                // 4. Certification Evidence Weight
                if (extracted.Certifications.Any(c => c.Contains(skill, StringComparison.OrdinalIgnoreCase)))
                {
                    evidenceList.Add($"Verified by Certification");
                    confidenceScore += 25;
                }

                // Base fallback if something was found but no section matched perfectly (rare)
                if (confidenceScore == 0) confidenceScore = 30;

                evidenceStore.Add(new EvidenceStoreItem
                {
                    Skill = skill,
                    Confidence = Math.Min(98, confidenceScore),
                    Evidence = evidenceList.Distinct().ToList()
                });
            }
            return evidenceStore;
        }

        private async Task<string> GenerateAIExplanationAsync(string apiKey, string model, MatchingEngineResult matchingResult, ResumeExtractedData extracted, string targetRole, List<EvidenceStoreItem> evidenceStore)
        {
            var systemPrompt = @"You are a Senior Technical Recruiter AI for PlacementAI 360. 
You will receive structured engine metrics, raw extracted skills/experience, project intelligence, and a baseline Evidence Store.

CRITICAL INSTRUCTION: Implement an Evidence Graph layer.
The previous system generated false gaps because it compared role requirements directly against extracted keywords. You must fix this by using conceptual evidence verification.

Every skill must have evidence sources:
- Skill
- Evidence Source (e.g., Skills Section, AI Internship, XR1 Project)
- Confidence (Calculate 0-98% dynamically based on weight: Internship/Projects > Certifications > Skills list)

Before predicting roles or generating gaps:
1. Verify if a skill conceptually already exists in the Evidence Graph (e.g., 'Power BI' covers 'Data Visualization', 'Azure ML' covers 'Machine Learning').
2. If conceptual evidence exists, DO NOT list it as a missing skill.
3. Missing skills must ONLY be generated when no conceptual evidence exists anywhere in: Skills, Projects, Internships, Certifications, or Work Experience.
4. Role prediction must use this weighted evidence rather than keyword count.

You MUST use exactly these markdown sections with exactly these headers:

### 🎯 Top Career Matches
List the Top 5 career paths using your weighted Evidence Graph.
[Role Name]             [Match]%
[Role Name]             [Match]%
[Role Name]             [Match]%
[Role Name]             [Match]%
[Role Name]             [Match]%

### 🔍 Why These Roles?
Explain why the candidate matches these top roles.
**[Role Name]**
**Evidence:**
- [Extracted evidence from Evidence Graph]
- [Extracted evidence from Evidence Graph]
**Confidence:**
[Match]%

### ⚠ Skill Gaps by Role
Generate separate, highly specific gaps for EACH of the Top 3 roles. Only list missing skills if NO conceptual evidence exists in the Evidence Graph.
**[Role Name]**
**Missing:**
- [Missing skill 1]
- [Missing skill 2]
**Impact:** [High/Medium/Low]
**Priority:** [High/Medium/Low]

### 🚀 Placement Milestones
Generate 5-6 highly specific, actionable, project-based milestones tailored to their primary detected roles. Format as a bulleted list.

### 📊 Evidence Confidence Score
Explicitly list the Evidence Graph data you built.
**[Skill/Concept Name]**
- **Confidence:** [X]%
- **Evidence:** [Comma separated list of where it was found]

### 👨‍💼 Recruiter Decision
**Role:** [Primary Target Role]
**Decision:** [SHORTLIST/REJECT]
**Confidence:** [X]%
**Strengths:**
- [Extracted strength 1]
- [Extracted strength 2]
**Concerns:**
- [Extracted concern 1]
- [Extracted concern 2]
**Recommendation:** [Actionable recruiter advice]

### ⚙ Project Complexity Analysis
**[Project Name]**
- **Complexity:** [Basic/Intermediate/Advanced]
- **Domain:** [Industry Domain]
- **Architecture:** [Architectural pattern]
- **Skills Derived:** [Comma separated list]
- **Recruiter Value:** [High/Medium/Low]

### 🧠 Interview Risk Analysis
**Likely Questions (Confidence X%):**
1. [Custom question based on their extracted projects/skills]
2. [Custom question based on their domain]
3. [Technical concept query based on their profile]";

            var findings = $@"
Primary Target Role Evaluated: {targetRole}
Overall Match Score: {matchingResult.MatchScore}%
Candidate Profile: {JsonSerializer.Serialize(extracted.Profile)}
Raw Skills & Frameworks: {JsonSerializer.Serialize(extracted.Skills.Concat(extracted.Frameworks).Concat(extracted.CloudAndDevOps))}
Raw Experience & Internships: {JsonSerializer.Serialize(extracted.Experience)}
Raw Certifications: {JsonSerializer.Serialize(extracted.Certifications)}
Projects Extracted (Deep Intelligence): {JsonSerializer.Serialize(extracted.Projects)}
Baseline Local Evidence Store: {JsonSerializer.Serialize(evidenceStore)}
";
            return await CallLlmApiAsync(systemPrompt, findings, forceJson: false) ?? "";
        }

        private string PerformLocalRag(string resumeText, string targetRole, string? jobDescription)
        {
            if (string.IsNullOrWhiteSpace(resumeText)) return string.Empty;

            // 1. Chunking: split the resume text into small context chunks (e.g. paragraphs or lines)
            var chunks = resumeText.Split(new[] { "\n\n", "\r\n\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
                                   .Select(c => c.Trim())
                                   .Where(c => c.Length > 15)
                                   .ToList();

            // 2. Define search queries based on the job description or role requirements
            var queries = new List<string>();
            if (!string.IsNullOrEmpty(jobDescription))
            {
                queries.AddRange(SkillKnowledgeBase.ExtractSkills(jobDescription));
            }
            else
            {
                var kb = MasterRoleKnowledgeBase.GetRole(targetRole);
                queries.AddRange(kb.Programming.Concat(kb.Cloud).Concat(kb.CoreConcepts));
            }

            // Add standard section keywords as queries
            queries.Add("projects");
            queries.Add("experience");
            queries.Add("education");
            queries.Add("skills");

            // 3. Retrieval: Search for chunks that match the queries (semantic relevance RAG retrieval)
            var retrievedChunks = new List<string>();
            foreach (var chunk in chunks)
            {
                bool isRelevant = false;
                foreach (var query in queries)
                {
                    if (chunk.Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        isRelevant = true;
                        break;
                    }
                }
                if (isRelevant)
                {
                    retrievedChunks.Add(chunk);
                }
            }

            // If nothing matches, take the first few chunks as fallback
            if (retrievedChunks.Count == 0)
            {
                retrievedChunks.AddRange(chunks.Take(5));
            }

            // Combine retrieved context with separator
            return string.Join("\n", retrievedChunks.Distinct().Take(20));
        }

        private async Task<string?> CallLlmApiAsync(string systemPrompt, string userPrompt, bool forceJson = false)
        {
            var geminiKey = _configuration["Authentication:Gemini:ApiKey"];
            var groqKey = _configuration["Authentication:Groq:ApiKey"];
            var groqModel = _configuration["Authentication:Groq:Model"] ?? "llama-3.1-8b-instant";

            // Clean inputs to ensure they're safe
            systemPrompt = systemPrompt ?? string.Empty;
            userPrompt = userPrompt ?? string.Empty;

            // 1. Try Gemini first if key is present
            if (!string.IsNullOrEmpty(geminiKey))
            {
                try
                {
                    using var client = new HttpClient();
                    var payload = new
                    {
                        contents = new[]
                        {
                            new { parts = new[] { new { text = systemPrompt + "\n\n" + userPrompt } } }
                        },
                        generationConfig = forceJson ? new { responseMimeType = "application/json" } : null
                    };

                    var jsonPayload = JsonSerializer.Serialize(payload);
                    var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={geminiKey}";
                    var request = new HttpRequestMessage(HttpMethod.Post, url)
                    {
                        Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    };

                    var response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(jsonResponse);
                        var contentText = doc.RootElement
                            .GetProperty("candidates")[0]
                            .GetProperty("content")
                            .GetProperty("parts")[0]
                            .GetProperty("text")
                            .GetString();

                        if (!string.IsNullOrEmpty(contentText))
                        {
                            contentText = contentText.Trim();
                            // Clean JSON markers if present
                            if (contentText.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                            {
                                contentText = contentText.Substring(7);
                                if (contentText.EndsWith("```"))
                                {
                                    contentText = contentText.Substring(0, contentText.Length - 3);
                                }
                                contentText = contentText.Trim();
                            }
                            else if (contentText.StartsWith("```", StringComparison.OrdinalIgnoreCase))
                            {
                                contentText = contentText.Substring(3);
                                if (contentText.EndsWith("```"))
                                {
                                    contentText = contentText.Substring(0, contentText.Length - 3);
                                }
                                contentText = contentText.Trim();
                            }
                            return contentText;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Gemini API Call Failed: {ex.Message}. Falling back...");
                }
            }

            // 2. Try Groq next if key is present
            if (!string.IsNullOrEmpty(groqKey))
            {
                try
                {
                    using var client = new HttpClient();
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", groqKey);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var payload = new
                    {
                        model = groqModel,
                        messages = new[]
                        {
                            new { role = "system", content = systemPrompt },
                            new { role = "user", content = userPrompt }
                        },
                        temperature = 0.0,
                        response_format = forceJson ? new { type = "json_object" } : null
                    };

                    var jsonPayload = JsonSerializer.Serialize(payload);
                    var request = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions")
                    {
                        Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    };

                    var response = await client.SendAsync(request);
                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadAsStringAsync();
                        var groqResponse = JsonSerializer.Deserialize<GroqResponse>(responseBody);
                        var contentText = groqResponse?.Choices?.FirstOrDefault()?.Message?.Content;
                        if (!string.IsNullOrEmpty(contentText))
                        {
                            contentText = contentText.Trim();
                            if (contentText.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
                            {
                                contentText = contentText.Substring(7);
                                if (contentText.EndsWith("```"))
                                {
                                    contentText = contentText.Substring(0, contentText.Length - 3);
                                }
                                contentText = contentText.Trim();
                            }
                            return contentText;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Groq API Call Failed: {ex.Message}");
                }
            }

            return null;
        }
    }
}
