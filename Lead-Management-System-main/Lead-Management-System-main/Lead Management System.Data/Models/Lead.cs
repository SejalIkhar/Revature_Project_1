using System;
using System.ComponentModel.DataAnnotations;

namespace LeadManagementSystem.Data.Models
{
    public class Lead
    {
        [Key]
        public int LeadId { get; set; }

        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Company { get; set; }
        public string? Position { get; set; }
        public string? Status { get; set; }
        public string? Source { get; set; }
        public string? Priority { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ConversionDate { get; set; }   // ✅ ADD THIS LINE

        public int? AssignedToRepId { get; set; }
        public SalesRepresentative? SalesRepresentative { get; set; }
    }
}
