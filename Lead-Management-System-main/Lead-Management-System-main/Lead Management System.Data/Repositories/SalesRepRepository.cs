using LeadManagementSystem.Data.Context;
using LeadManagementSystem.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace LeadManagementSystem.Data.Repositories
{
    public class SalesRepRepository : ISalesRepRepository
    {
        private readonly AppDbContext _context;

        public SalesRepRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddSalesRep(SalesRepresentative rep)
        {
            _context.SalesRepresentatives.Add(rep);
            _context.SaveChanges();
        }

        public List<SalesRepresentative> GetAllSalesReps()
        {
            return _context.SalesRepresentatives.ToList();
        }

        public SalesRepresentative GetRepById(int id)
        {
            return _context.SalesRepresentatives.Find(id);
        }
    }
}
