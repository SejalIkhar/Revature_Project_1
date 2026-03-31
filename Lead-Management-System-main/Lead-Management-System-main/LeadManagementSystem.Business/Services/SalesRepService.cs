using LeadManagementSystem.Data.Models;
using LeadManagementSystem.Data.Repositories;
using System.Collections.Generic;

namespace LeadManagementSystem.Business.Services
{
    public class SalesRepService
    {
        private readonly ISalesRepRepository _salesRepRepository;

        public SalesRepService(ISalesRepRepository salesRepRepository)
        {
            _salesRepRepository = salesRepRepository;
        }

        public void AddSalesRep(SalesRepresentative rep)
        {
            _salesRepRepository.AddSalesRep(rep);
        }

        public List<SalesRepresentative> GetAllSalesReps()
        {
            return _salesRepRepository.GetAllSalesReps();
        }

        public SalesRepresentative GetRepById(int id)
        {
            return _salesRepRepository.GetRepById(id);
        }
    }
}
