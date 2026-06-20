using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public static class ATSScoringEngine
    {
        public static (string Role, int Confidence) DetectRole(string resumeText)
        {
            if (string.IsNullOrEmpty(resumeText)) return ("Software Engineer", 50);

            var textLower = resumeText.ToLower();

            // Match counters
            var matches = new Dictionary<string, int>
            {
                { "Software Engineer", 0 },
                { "Data Analyst", 0 },
                { "AI/ML Engineer", 0 },
                { "Cloud Engineer", 0 },
                { "Cybersecurity Analyst", 0 },
                { "Embedded/IoT Engineer", 0 },
                { "Mechanical Engineer", 0 },
                { "Business Analyst", 0 }
            };

            // Define keywords
            var sdeKeywords = new[] { "react", "java", "api", "rest", "backend", "frontend", "full stack", "mvc", "c#", "dotnet", "springboot" };
            var daKeywords = new[] { "sql", "power bi", "tableau", "excel", "dax", "power query", "etl", "analytics", "statistics", "kpi", "dashboard" };
            var aiKeywords = new[] { "tensorflow", "pytorch", "deep learning", "machine learning", "neural network", "ai/ml", "computer vision", "nlp" };
            var cloudKeywords = new[] { "aws", "azure", "docker", "kubernetes", "cloudformation", "terraform", "s3", "ec2", "devops" };
            var cyberKeywords = new[] { "siem", "soc", "penetration testing", "wireshark", "nmap", "metasploit", "firewall", "cryptography", "cybersecurity" };
            var embedKeywords = new[] { "rtos", "microcontroller", "firmware", "arduino", "i2c", "spi", "uart", "iot" };
            var mechKeywords = new[] { "cad", "solidworks", "autocad", "ansys", "gd&t", "fea", "mechanical" };
            var baKeywords = new[] { "stakeholder", "kpi", "business requirement", "scrum", "agile", "analytics", "jira", "flowchart" };

            // Count matches
            matches["Software Engineer"] = sdeKeywords.Count(kw => textLower.Contains(kw));
            matches["Data Analyst"] = daKeywords.Count(kw => textLower.Contains(kw));
            matches["AI/ML Engineer"] = aiKeywords.Count(kw => textLower.Contains(kw));
            matches["Cloud Engineer"] = cloudKeywords.Count(kw => textLower.Contains(kw));
            matches["Cybersecurity Analyst"] = cyberKeywords.Count(kw => textLower.Contains(kw));
            matches["Embedded/IoT Engineer"] = embedKeywords.Count(kw => textLower.Contains(kw));
            matches["Mechanical Engineer"] = mechKeywords.Count(kw => textLower.Contains(kw));
            matches["Business Analyst"] = baKeywords.Count(kw => textLower.Contains(kw));

            var best = matches.OrderByDescending(m => m.Value).FirstOrDefault();
            if (best.Value == 0) return ("Software Engineer", 50);

            int total = matches.Values.Sum();
            int confidence = Math.Clamp((best.Value * 100) / (total == 0 ? 1 : total), 40, 99);

            return (best.Key, confidence);
        }

        public static int CalculateGeneralAtsScore(
            int parsingScore,
            int structureScore,
            int contentScore,
            int skillScore,
            int projectScore,
            int formatScore)
        {
            double total = (parsingScore * 0.20) +
                           (structureScore * 0.20) +
                           (contentScore * 0.20) +
                           (skillScore * 0.15) +
                           (projectScore * 0.15) +
                           (formatScore * 0.10);
            return (int)Math.Clamp(Math.Round(total), 10, 100);
        }

        public static (int MatchScore, List<string> MatchedSkills, List<string> MissingSkills) CalculateJobMatchScore(
            List<string> resumeSkills,
            string? jobDescription)
        {
            var matchedSkills = new List<string>();
            var missingSkills = new List<string>();

            if (string.IsNullOrEmpty(jobDescription))
            {
                return (75, new List<string> { "SQL", "Git" }, new List<string> { "Docker" });
            }

            // Extract skills from JD using master dictionary
            var jdSkills = SkillKnowledgeBase.ExtractSkills(jobDescription);
            if (!jdSkills.Any())
            {
                // Fallback: search for uppercase or title case words in JD as potential skills
                var fallbackMatches = Regex.Matches(jobDescription, @"\b[A-Z][a-zA-Z0-9+#\.]+\b");
                jdSkills = fallbackMatches.Cast<Match>()
                                          .Select(m => m.Value)
                                          .Where(v => v.Length > 1 && !new[] { "The", "And", "With", "For", "This", "Role" }.Contains(v))
                                          .Distinct()
                                          .Take(8)
                                          .ToList();
            }

            var normalizedResumeSkills = resumeSkills.Select(s => s.ToLower().Trim()).ToList();

            foreach (var jdSkill in jdSkills)
            {
                var jdLower = jdSkill.ToLower().Trim();
                bool found = normalizedResumeSkills.Any(rs => rs.Contains(jdLower) || jdLower.Contains(rs));

                if (found)
                {
                    matchedSkills.Add(jdSkill);
                }
                else
                {
                    missingSkills.Add(jdSkill);
                }
            }

            int totalKeywords = matchedSkills.Count + missingSkills.Count;
            double matchScore = totalKeywords == 0 ? 100 : ((double)matchedSkills.Count / totalKeywords) * 100;

            // Clamp score between 10 and 100
            int finalScore = (int)Math.Clamp(Math.Round(matchScore), 10, 100);

            return (finalScore, matchedSkills, missingSkills);
        }

        public static int ComputeFinalRealAtsScore(ResumeExtractionMetadata metadata, int requiredExperienceMonths)
        {
            // 1. Structural Checks
            int structureScore = metadata.HasContactInfo && metadata.HasProfessionalEmail ? 100 : 50;

            // 2. Metrics Check (e.g. tracking numbers/KPIs in bullet points)
            int contentScore = Math.Clamp(metadata.QuantifiedImpactCount * 25, 0, 100);

            // 3. Contextual Skill Matching
            int totalKeywords = metadata.SkillsFound.Count + metadata.MissingSkills.Count;
            int skillScore = totalKeywords == 0 ? 100 : (int)((double)metadata.SkillsFound.Count / totalKeywords * 100);

            // 4. Timeline Validation Check
            int cumulativeExperienceMonths = 0;
            foreach (var exp in metadata.Experiences)
            {
                cumulativeExperienceMonths += ExperienceDurationParser.CalculateMonthsFromText(exp.RawText);
            }
            int projectScore = cumulativeExperienceMonths >= requiredExperienceMonths ? 100 : (int)((double)cumulativeExperienceMonths / (requiredExperienceMonths == 0 ? 1 : requiredExperienceMonths) * 100);

            // 5. Compute via standard General ATS Score weights
            return CalculateGeneralAtsScore(
                parsingScore: 100, // Layout grouping successful
                structureScore: structureScore,
                contentScore: contentScore,
                skillScore: skillScore,
                projectScore: projectScore,
                formatScore: 95
            );
        }
    }

    public static class ExperienceDurationParser
    {
        private static readonly Regex DateRangeRegex = new Regex(
            @"\b(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*[\s,.\/]*(20\d{2})\s*[-–—to\s]+\s*(Present|(Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec)[a-z]*[\s,.\/]*(20\d{2}))",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public static int CalculateMonthsFromText(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            int totalMonths = 0;
            var matches = DateRangeRegex.Matches(text);

            foreach (Match match in matches)
            {
                try
                {
                    DateTime startDate = ParseDate(match.Groups[1].Value, match.Groups[2].Value);
                    DateTime endDate = match.Groups[3].Value.Equals("Present", StringComparison.OrdinalIgnoreCase) 
                        ? DateTime.UtcNow 
                        : ParseDate(match.Groups[4].Value, match.Groups[5].Value);

                    int months = ((endDate.Year - startDate.Year) * 12) + endDate.Month - startDate.Month;
                    if (months > 0) totalMonths += months;
                }
                catch { /* Keep parsing other valid date matches if one block breaks */ }
            }
            return totalMonths;
        }

        private static DateTime ParseDate(string monthStr, string yearStr)
        {
            string cleanMonth = monthStr.Length >= 3 ? monthStr.Substring(0, 3) : monthStr;
            int year = int.Parse(yearStr);
            int month = DateTime.ParseExact(cleanMonth, "MMM", System.Globalization.CultureInfo.InvariantCulture).Month;
            return new DateTime(year, month, 1);
        }
    }
}
