using System;
using System.Collections.Generic;

namespace PlacementAI.API.Models
{
    public class ATSScan
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ResumeId { get; set; }
        public Guid JobPostingId { get; set; }
        public int Score { get; set; } // 0 - 100
        public List<string> MissingKeywords { get; set; } = new();
        public List<string> MatchingKeywords { get; set; } = new();
        public string Suggestions { get; set; } = string.Empty;
        public DateTime ScannedAt { get; set; } = DateTime.UtcNow;
    }
}
