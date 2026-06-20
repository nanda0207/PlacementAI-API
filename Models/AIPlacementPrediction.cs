using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlacementAI.API.Models
{
    [Table("ai_placement_predictions")]
    public class AIPlacementPrediction
    {
        [Key]
        public Guid StudentId { get; set; }

        public int PlacementProbability { get; set; }
        
        public string EstimatedPackage { get; set; } = string.Empty;
        
        public string TopDomain { get; set; } = string.Empty;
        
        public string ProfileHealth { get; set; } = string.Empty;
        
        public string RiskFactorsJson { get; set; } = string.Empty; // JSON format of risk factors checklist
        
        public string MarketDemandJson { get; set; } = string.Empty; // JSON format of domain market demand
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
