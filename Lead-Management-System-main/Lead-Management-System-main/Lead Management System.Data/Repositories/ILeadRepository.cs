using LeadManagementSystem.Data.Models;
using System.Collections.Generic;

namespace LeadManagementSystem.Data.Repositories
{
    public interface ILeadRepository
    {
        void AddLead(Lead lead);
        List<Lead> GetAllLeads();
        Lead GetLeadById(int id);
        void UpdateLead(Lead lead);
        void DeleteLead(int id);

        List<Lead> SearchLeadByName(string name);
    }
}
