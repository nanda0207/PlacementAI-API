using System;

namespace PlacementAI.API.Models
{
    public class Resume
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string ParsedText { get; set; } = string.Empty;
        public string RewrittenContent { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
