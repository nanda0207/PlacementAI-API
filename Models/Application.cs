using System;

namespace PlacementAI.API.Models
{
    public class Application
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public Guid JobPostingId { get; set; }
        public double MatchPercentage { get; set; }
        public string Status { get; set; } = "Applied"; // Applied, Shortlisted, Interviewing, Offered, Rejected
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }
}
