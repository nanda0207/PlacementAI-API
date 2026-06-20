using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public static class MasterRoleKnowledgeBase
    {
        public static readonly Dictionary<string, RoleRequirements> Roles = new(StringComparer.OrdinalIgnoreCase)
        {
            {
                "Software Engineer", new RoleRequirements
                {
                    RoleName = "Software Engineer",
                    Programming = new List<string> { "Java", "Python", "C++", "C#" },
                    Cloud = new List<string> { "AWS", "Azure", "GCP" },
                    DevOps = new List<string> { "Git", "GitHub", "CI/CD" },
                    Architecture = new List<string> { "System Design", "Microservices" },
                    CoreConcepts = new List<string> { "DSA", "OOP", "REST APIs", "SQL" }
                }
            },
            {
                "Google SDE", new RoleRequirements
                {
                    RoleName = "Google SDE",
                    Programming = new List<string> { "C++", "Java", "Python", "Go" },
                    Cloud = new List<string> { "GCP" },
                    DevOps = new List<string> { "Git", "Linux" },
                    Architecture = new List<string> { "Distributed Systems", "System Design", "Scalability" },
                    CoreConcepts = new List<string> { "Advanced DSA", "Graph Theory", "Dynamic Programming", "Concurrency" }
                }
            },
            {
                "Data Analyst", new RoleRequirements
                {
                    RoleName = "Data Analyst",
                    Programming = new List<string> { "Python", "R", "SQL" },
                    Cloud = new List<string> { "AWS", "Azure" },
                    DevOps = new List<string> { "Git" },
                    Architecture = new List<string> { "Data Warehousing" },
                    CoreConcepts = new List<string> { "Excel", "Power BI", "Tableau", "Statistics", "Data Cleaning" }
                }
            },
            {
                "Cloud Engineer", new RoleRequirements
                {
                    RoleName = "Cloud Engineer",
                    Programming = new List<string> { "Python", "Bash", "Go" },
                    Cloud = new List<string> { "AWS", "Azure", "GCP" },
                    DevOps = new List<string> { "Docker", "Kubernetes", "Terraform", "CI/CD", "Linux" },
                    Architecture = new List<string> { "Microservices", "Serverless" },
                    CoreConcepts = new List<string> { "Networking", "Security", "IAM" }
                }
            },
            {
                "Full Stack Developer", new RoleRequirements
                {
                    RoleName = "Full Stack Developer",
                    Programming = new List<string> { "JavaScript", "TypeScript", "Node.js", "React", "Angular", "Vue" },
                    Cloud = new List<string> { "AWS", "Vercel", "Netlify" },
                    DevOps = new List<string> { "Git", "Docker" },
                    Architecture = new List<string> { "REST APIs", "GraphQL" },
                    CoreConcepts = new List<string> { "HTML", "CSS", "SQL", "MongoDB", "Authentication" }
                }
            }
        };

        public static RoleRequirements GetRole(string roleQuery)
        {
            if (string.IsNullOrEmpty(roleQuery)) return Roles["Software Engineer"];
            
            foreach (var role in Roles)
            {
                if (roleQuery.Contains(role.Key, StringComparison.OrdinalIgnoreCase))
                {
                    return role.Value;
                }
            }
            return Roles["Software Engineer"]; // Fallback
        }
    }
}
