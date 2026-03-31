using LeadManagementSystem.Data.Models;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LeadManagementSystem.Business.Services
{
    public class ReportService
    {
        public void ExportLeadsToCSV(List<Lead> leads)
        {
            var sb = new StringBuilder();
            sb.AppendLine("LeadId,Name,Email,Phone,Status");

            foreach (var l in leads)
            {
                sb.AppendLine($"{l.LeadId},{l.Name},{l.Email},{l.Phone},{l.Status}");
            }

            File.WriteAllText("LeadReport.csv", sb.ToString());
        }
    }
}
