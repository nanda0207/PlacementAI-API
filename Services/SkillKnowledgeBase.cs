using System;
using System.Collections.Generic;
using System.Linq;

namespace PlacementAI.API.Services
{
    public static class SkillKnowledgeBase
    {
        public static readonly Dictionary<string, string> Skills = new(StringComparer.OrdinalIgnoreCase)
        {
            // Frontend
            { "React", "Frontend" }, { "React.js", "Frontend" }, { "Angular", "Frontend" }, { "Vue.js", "Frontend" },
            { "HTML", "Frontend" }, { "HTML5", "Frontend" }, { "CSS", "Frontend" }, { "CSS3", "Frontend" },
            { "Tailwind", "Frontend" }, { "TailwindCSS", "Frontend" }, { "Bootstrap", "Frontend" }, { "Sass", "Frontend" },
            { "TypeScript", "Frontend" }, { "JavaScript", "Frontend" }, { "Next.js", "Frontend" }, { "Nuxt.js", "Frontend" },
            { "Redux", "Frontend" }, { "Webpack", "Frontend" }, { "Vite", "Frontend" }, { "jQuery", "Frontend" },

            // Backend
            { "ASP.NET", "Backend" }, { "ASP.NET Core", "Backend" }, { "C#", "Backend" }, { ".NET", "Backend" },
            { "Node.js", "Backend" }, { "Node", "Backend" }, { "Express", "Backend" }, { "Express.js", "Backend" },
            { "Spring Boot", "Backend" }, { "Spring", "Backend" }, { "Java", "Backend" }, { "Python", "Backend" },
            { "Django", "Backend" }, { "Flask", "Backend" }, { "Go", "Backend" }, { "Golang", "Backend" },
            { "Ruby on Rails", "Backend" }, { "Laravel", "Backend" }, { "PHP", "Backend" }, { "FastAPI", "Backend" },
            { "GraphQL", "Backend" }, { "REST API", "Backend" }, { "RESTful APIs", "Backend" }, { "gRPC", "Backend" },

            // Database
            { "SQL", "Database" }, { "MySQL", "Database" }, { "PostgreSQL", "Database" }, { "MongoDB", "Database" },
            { "Redis", "Database" }, { "Cassandra", "Database" }, { "DynamoDB", "Database" }, { "SQLite", "Database" },
            { "Oracle", "Database" }, { "SQL Server", "Database" }, { "MariaDB", "Database" }, { "NoSQL", "Database" },
            { "Firebase", "Database" }, { "Elasticsearch", "Database" }, { "Neo4j", "Database" },

            // Cloud
            { "AWS", "Cloud" }, { "Amazon Web Services", "Cloud" }, { "Azure", "Cloud" }, { "GCP", "Cloud" },
            { "Google Cloud", "Cloud" }, { "Docker", "Cloud" }, { "Kubernetes", "Cloud" }, { "Terraform", "Cloud" },
            { "CloudFormation", "Cloud" }, { "EC2", "Cloud" }, { "S3", "Cloud" }, { "Lambda", "Cloud" },
            { "Serverless", "Cloud" }, { "VPC", "Cloud" }, { "AWS VPC", "Cloud" },

            // AI/ML
            { "Machine Learning", "AI/ML" }, { "Deep Learning", "AI/ML" }, { "TensorFlow", "AI/ML" }, { "PyTorch", "AI/ML" },
            { "Scikit-Learn", "AI/ML" }, { "NLP", "AI/ML" }, { "Natural Language Processing", "AI/ML" }, { "Computer Vision", "AI/ML" },
            { "OpenCV", "AI/ML" }, { "Keras", "AI/ML" }, { "Pandas", "AI/ML" }, { "NumPy", "AI/ML" },
            { "Matplotlib", "AI/ML" }, { "LLM", "AI/ML" }, { "LLMs", "AI/ML" }, { "LangChain", "AI/ML" },
            { "RAG", "AI/ML" }, { "LlamaIndex", "AI/ML" }, { "Vector DB", "AI/ML" }, { "Prompt Engineering", "AI/ML" },

            // Analytics
            { "Power BI", "Analytics" }, { "Tableau", "Analytics" }, { "Excel", "Analytics" }, { "DAX", "Analytics" },
            { "Power Query", "Analytics" }, { "ETL", "Analytics" }, { "KPIs", "Analytics" }, { "KPI", "Analytics" },
            { "Data Modeling", "Analytics" }, { "Data Warehousing", "Analytics" }, { "Statistics", "Analytics" },
            { "SAS", "Analytics" }, { "SPSS", "Analytics" }, { "Looker", "Analytics" }, { "QlikView", "Analytics" },

            // Testing
            { "Selenium", "Testing" }, { "Unit Testing", "Testing" }, { "JUnit", "Testing" }, { "NUnit", "Testing" },
            { "Jest", "Testing" }, { "Cypress", "Testing" }, { "Playwright", "Testing" }, { "Postman", "Testing" },
            { "JMeter", "Testing" }, { "Integration Testing", "Testing" },

            // DevOps & Tools
            { "Git", "DevOps & Tools" }, { "GitHub", "DevOps & Tools" }, { "GitLab", "DevOps & Tools" },
            { "CI/CD", "DevOps & Tools" }, { "Jenkins", "DevOps & Tools" }, { "GitHub Actions", "DevOps & Tools" },
            { "Jira", "DevOps & Tools" }, { "Confluence", "DevOps & Tools" }, { "Agile", "DevOps & Tools" },
            { "Scrum", "DevOps & Tools" }, { "Linux", "DevOps & Tools" }, { "Unix", "DevOps & Tools" },
            { "Bash", "DevOps & Tools" }, { "PowerShell", "DevOps & Tools" },

            // Cybersecurity
            { "SIEM", "Cybersecurity" }, { "SOC", "Cybersecurity" }, { "Threat Hunting", "Cybersecurity" },
            { "Incident Response", "Cybersecurity" }, { "Penetration Testing", "Cybersecurity" }, { "Metasploit", "Cybersecurity" },
            { "Wireshark", "Cybersecurity" }, { "Nmap", "Cybersecurity" }, { "Firewall", "Cybersecurity" },
            { "Cryptography", "Cybersecurity" }, { "Identity Access Management", "Cybersecurity" }, { "IAM", "Cybersecurity" },

            // Embedded / IoT
            { "RTOS", "Embedded/IoT" }, { "Microcontroller", "Embedded/IoT" }, { "Firmware", "Embedded/IoT" },
            { "Arduino", "Embedded/IoT" }, { "Raspberry Pi", "Embedded/IoT" }, { "I2C", "Embedded/IoT" },
            { "SPI", "Embedded/IoT" }, { "UART", "Embedded/IoT" }, { "Robotics", "Embedded/IoT" },

            // Mechanical
            { "CAD", "Mechanical" }, { "SolidWorks", "Mechanical" }, { "AutoCAD", "Mechanical" },
            { "ANSYS", "Mechanical" }, { "GD&T", "Mechanical" }, { "FEA", "Mechanical" }, { "Finite Element Analysis", "Mechanical" },

            // Soft Skills
            { "Communication", "Soft Skills" }, { "Collaboration", "Soft Skills" }, { "Leadership", "Soft Skills" },
            { "Problem Solving", "Soft Skills" }, { "Critical Thinking", "Soft Skills" }, { "Time Management", "Soft Skills" },
            { "Teamwork", "Soft Skills" }, { "Adaptability", "Soft Skills" }
        };

        public static List<string> ExtractSkills(string text)
        {
            var detected = new List<string>();
            if (string.IsNullOrEmpty(text)) return detected;

            foreach (var skill in Skills.Keys)
            {
                // Exact word match to avoid subset matches (e.g. matching "Go" in "Good")
                string pattern = @"\b" + System.Text.RegularExpressions.Regex.Escape(skill) + @"\b";
                if (System.Text.RegularExpressions.Regex.IsMatch(text, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    detected.Add(skill);
                }
            }
            return detected.Distinct().ToList();
        }
    }
}
