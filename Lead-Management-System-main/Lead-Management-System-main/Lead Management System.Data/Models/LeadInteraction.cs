using System.ComponentModel.DataAnnotations;

namespace LeadManagementSystem.Data.Models
{
    public class LeadInteraction
    {
        [Key]
        public int InteractionId { get; set; }

        public int LeadId { get; set; }
        public string InteractionType { get; set; }
        public string Details { get; set; }
        public DateTime InteractionDate { get; set; }
        public DateTime FollowUpDate { get; set; }

        public Lead Lead { get; set; }
    }
}

