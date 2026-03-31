using LeadManagementSystem.Data.Models;
using LeadManagementSystem.Data.Repositories;
using System.Collections.Generic;

namespace LeadManagementSystem.Business.Services
{
    public class InteractionService
    {
        private readonly ILeadInteractionRepository _interactionRepository;

        public InteractionService(ILeadInteractionRepository interactionRepository)
        {
            _interactionRepository = interactionRepository;
        }

        public void AddInteraction(LeadInteraction interaction)
        {
            _interactionRepository.AddInteraction(interaction);
        }

        public List<LeadInteraction> GetInteractions(int leadId)
        {
            return _interactionRepository.GetInteractionsByLeadId(leadId);
        }
    }
}
