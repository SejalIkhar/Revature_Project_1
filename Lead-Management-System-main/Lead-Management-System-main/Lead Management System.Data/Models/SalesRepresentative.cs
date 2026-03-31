using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LeadManagementSystem.Data.Models
{
    public class SalesRepresentative
    {
        [Key]
        public int RepId { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }

        public ICollection<Lead> Leads { get; set; }
    }
}

