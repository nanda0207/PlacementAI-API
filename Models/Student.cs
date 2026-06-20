using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public string Department { get; set; } = string.Empty;
        public string GraduationYear { get; set; } = string.Empty;
        public double CGPA { get; set; }
        public List<string> Skills { get; set; } = new();
        public string EducationDetails { get; set; } = string.Empty;
        public string Certifications { get; set; } = string.Empty;
        public string Projects { get; set; } = string.Empty;
        public string ProfileJson { get; set; } = string.Empty;
    }
}
