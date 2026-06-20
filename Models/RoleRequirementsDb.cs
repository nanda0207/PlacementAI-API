using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace PlacementAI.API.Models
{
    public class RoleRequirement
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        
        [Required]
        public string RoleName { get; set; } = string.Empty;
        
        // Storing as JSON string in Postgres
        public string RequiredSkillsJson { get; set; } = "[]";
        
        // Storing as JSON string in Postgres
        public string PreferredSkillsJson { get; set; } = "[]";
    }

    public class CompanyRequirement
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string CompanyName { get; set; } = string.Empty;

        [Required]
        public string RoleName { get; set; } = string.Empty;

        // E.g., "Google SDE", "TCS Digital"
        public string RequiredSkillsJson { get; set; } = "[]";
    }
}
