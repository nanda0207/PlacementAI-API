using System;

namespace PlacementAI.API.Models
{
    public class ResumeScanHistory
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ResumeHash { get; set; } = string.Empty;
        public string JdHash { get; set; } = string.Empty;
        public int Score { get; set; }
        public string Verdict { get; set; } = string.Empty;
        public string KeywordsFoundJson { get; set; } = string.Empty;
        public string KeywordsMissingJson { get; set; } = string.Empty;
        public string ResultJson { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
