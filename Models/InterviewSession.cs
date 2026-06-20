using System;

namespace PlacementAI.API.Models
{
    public class InterviewSession
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public string RoleType { get; set; } = "Technical"; // HR, Technical, Behavioral
        public string Status { get; set; } = "Started"; // Started, Completed
        public string TranscriptsJson { get; set; } = "[]"; // List of Q&As
        public int Score { get; set; } // 0-100
        public string Feedback { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    }
}
