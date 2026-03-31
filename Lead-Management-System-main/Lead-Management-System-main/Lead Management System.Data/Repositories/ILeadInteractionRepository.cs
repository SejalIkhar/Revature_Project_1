using LeadManagementSystem.Data.Models;
using System.Collections.Generic;

namespace LeadManagementSystem.Data.Repositories
{
    public interface ILeadInteractionRepository
    {
        void AddInteraction(LeadInteraction interaction);
        List<LeadInteraction> GetInteractionsByLeadId(int leadId);
    }
}
