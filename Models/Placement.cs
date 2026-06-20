using System;

namespace PlacementAI.API.Models
{
    public class Placement
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid StudentId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string PackageLPA { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Status { get; set; } = "Placed"; // Placed, Offered, Joined
        public DateTime JoiningDate { get; set; } = DateTime.UtcNow.AddMonths(1);
        public string OfferLetterPath { get; set; } = string.Empty;
    }
}
