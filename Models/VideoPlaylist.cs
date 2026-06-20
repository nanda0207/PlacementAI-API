using System;

namespace PlacementAI.API.Models
{
    public class VideoPlaylist
    {
        public Guid Id { get; set; }
        public string VideoId { get; set; } = string.Empty; // e.g. "python-tamil"
        public string Title { get; set; } = string.Empty;
        public string EmbedUrl { get; set; } = string.Empty;
        public string Desc { get; set; } = string.Empty;
        public string Chapters { get; set; } = string.Empty; // e.g. "66 Chapters" or "Playlist"
        public string Tags { get; set; } = string.Empty; // semicolon separated tags: e.g. "Java;OOP;Telugu"
        public string Language { get; set; } = string.Empty; // e.g. "Tamil" | "Telugu" | "English" | "Malayalam"
        public string Module { get; set; } = "Technical";
    }
}
