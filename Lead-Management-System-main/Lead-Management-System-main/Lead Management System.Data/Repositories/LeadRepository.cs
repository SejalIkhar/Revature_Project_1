using LeadManagementSystem.Data.Context;
using LeadManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace LeadManagementSystem.Data.Repositories
{
    public class LeadRepository : ILeadRepository
    {
        public List<Lead> SearchLeadByName(string name)
        {
            return _context.Leads
                           .Where(l => l.Name.Contains(name))
                           .ToList();
        }

        private readonly AppDbContext _context;

        public LeadRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddLead(Lead lead)
        {
            _context.Leads.Add(lead);
            _context.SaveChanges();
        }

        public List<Lead> GetAllLeads()
        {
            return _context.Leads.ToList();
        }

        public Lead GetLeadById(int id)
        {
            return _context.Leads.Find(id);
        }

        public void UpdateLead(Lead lead)
        {
            _context.Leads.Update(lead);
            _context.SaveChanges();
        }

        public void DeleteLead(int id)
        {
            var lead = _context.Leads.Find(id);
            if (lead != null)
            {
                _context.Leads.Remove(lead);
                _context.SaveChanges();
            }
        }
    }
}

