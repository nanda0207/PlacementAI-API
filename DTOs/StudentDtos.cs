using System;
using System.Collections.Generic;

namespace PlacementAI.API.DTOs
{
    public record StudentProfileDto(
        string Department, 
        string GraduationYear, 
        double CGPA, 
        List<string> Skills, 
        string EducationDetails, 
        string Certifications, 
        string Projects,
        string ProfileJson = ""
    );
}
