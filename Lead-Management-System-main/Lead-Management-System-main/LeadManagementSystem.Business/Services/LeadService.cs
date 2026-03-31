using LeadManagementSystem.Data.Models;
using LeadManagementSystem.Data.Repositories;
using System;
using System.Collections.Generic;

namespace LeadManagementSystem.Business.Services
{
    public class LeadService
    {
        private readonly ILeadRepository _leadRepository;

        public LeadService(ILeadRepository leadRepository)
        {
            _leadRepository = leadRepository;
        }

        public void CreateLead(Lead lead)
        {
            if (string.IsNullOrEmpty(lead.Name))
                throw new Exception("Name is required");

            _leadRepository.AddLead(lead);
        }

        public List<Lead> GetAllLeads()
        {
            return _leadRepository.GetAllLeads();
        }

        public Lead GetLeadById(int id)
        {
            return _leadRepository.GetLeadById(id);
        }

        public void UpdateLead(Lead lead)
        {
            _leadRepository.UpdateLead(lead);
        }

        public void DeleteLead(int id)
        {
            _leadRepository.DeleteLead(id);
        }

        public void ConvertLead(int id)
        {
            var lead = _leadRepository.GetLeadById(id);

            if (lead != null)
            {
                lead.Status = "Converted";
                lead.ConversionDate = DateTime.Now;
                _leadRepository.UpdateLead(lead);
            }
        }

        public List<Lead> SearchLead(string name)
        {
            return _leadRepository.SearchLeadByName(name);
        }

        public void AssignLead(int leadId, int repId)
        {
            var lead = _leadRepository.GetLeadById(leadId);

            if (lead != null)
            {
                lead.AssignedToRepId = repId;
                _leadRepository.UpdateLead(lead);
            }
        }
    }
}

