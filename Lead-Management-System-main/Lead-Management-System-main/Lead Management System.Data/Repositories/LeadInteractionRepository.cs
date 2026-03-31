using LeadManagementSystem.Data.Context;
using LeadManagementSystem.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace LeadManagementSystem.Data.Repositories
{
    public class LeadInteractionRepository : ILeadInteractionRepository
    {
        private readonly AppDbContext _context;

        public LeadInteractionRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddInteraction(LeadInteraction interaction)
        {
            _context.LeadInteractions.Add(interaction);
            _context.SaveChanges();
        }

        public List<LeadInteraction> GetInteractionsByLeadId(int leadId)
        {
            return _context.LeadInteractions
                .Where(i => i.LeadId == leadId)
                .ToList();
        }
    }
}

