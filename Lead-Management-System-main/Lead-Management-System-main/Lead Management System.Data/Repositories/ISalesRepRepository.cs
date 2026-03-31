using LeadManagementSystem.Data.Models;
using System.Collections.Generic;

namespace LeadManagementSystem.Data.Repositories
{
    public interface ISalesRepRepository
    {
        void AddSalesRep(SalesRepresentative rep);
        List<SalesRepresentative> GetAllSalesReps();
        SalesRepresentative GetRepById(int id);
    }
}

