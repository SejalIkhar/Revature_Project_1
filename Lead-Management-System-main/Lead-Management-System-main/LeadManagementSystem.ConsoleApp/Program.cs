using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using LeadManagementSystem.Data.Context;
using LeadManagementSystem.Data.Repositories;
using LeadManagementSystem.Business.Services;
using LeadManagementSystem.Data.Models;
using System;

// Dependency Root
var serviceProvider = new ServiceCollection()
    .AddDbContext<AppDbContext>(options =>
        options.UseSqlServer("Server=.\\SQLEXPRESS;Database=LeadDB;Trusted_Connection=True;TrustServerCertificate=True"))
    .AddScoped<ILeadRepository, LeadRepository>()
    .AddScoped<LeadService>()
    .AddScoped<ILeadInteractionRepository, LeadInteractionRepository>()
    .AddScoped<InteractionService>()
    .AddScoped<ISalesRepRepository, SalesRepRepository>()
    .AddScoped<SalesRepService>()
    .AddScoped<ReportService>()

    .BuildServiceProvider();

var leadService = serviceProvider.GetService<LeadService>();
var interactionService = serviceProvider.GetService<InteractionService>();
var salesRepService = serviceProvider.GetService<SalesRepService>();
var reportService = serviceProvider.GetService<ReportService>();


while (true)
{
    Console.WriteLine("\n1. Add Lead");
    Console.WriteLine("2. View All Leads");
    Console.WriteLine("3. Update Lead");
    Console.WriteLine("4. Delete Lead");
    Console.WriteLine("5. Exit");
    Console.WriteLine("6. Add Interaction");
    Console.WriteLine("7. View Interactions");
    Console.WriteLine("8. Convert Lead");
    Console.WriteLine("9. Search Lead");
    Console.WriteLine("10. Add Sales Representative");
    Console.WriteLine("11. Assign Lead to Sales Rep");
    Console.WriteLine("12. Export Leads Report (CSV)");


    Console.Write("Enter Choice: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            Console.Write("Enter Phone: ");
            string phone = Console.ReadLine();

            Lead lead = new Lead()
            {
                Name = name,
                Email = email,
                Phone = phone,
                Company = "ABC",
                Position = "Manager",
                Status = "New",
                Source = "Website",
                Priority = "High",
                CreatedDate = DateTime.Now
            };

            leadService.CreateLead(lead);
            Console.WriteLine("Lead Added Successfully!");
            break;

        case 2:
            var leads = leadService.GetAllLeads();
            foreach (var l in leads)
            {
                Console.WriteLine($"{l.LeadId} - {l.Name} - {l.Email} - {l.Phone} - {l.Status}");
            }
            break;

        case 3:
            Console.Write("Enter Lead ID to Update: ");
            int uid = Convert.ToInt32(Console.ReadLine());

            var ulead = leadService.GetLeadById(uid);
            if (ulead != null)
            {
                Console.Write("Enter New Name: ");
                ulead.Name = Console.ReadLine();
                leadService.UpdateLead(ulead);
                Console.WriteLine("Updated Successfully!");
            }
            break;

        case 4:
            Console.Write("Enter Lead ID to Delete: ");
            int did = Convert.ToInt32(Console.ReadLine());
            leadService.DeleteLead(did);
            Console.WriteLine("Deleted Successfully!");
            break;

        case 5:
            return;

        case 6:
            Console.Write("Enter Lead ID: ");
            int lid = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Interaction Type (Call/Email/Meeting): ");
            string type = Console.ReadLine();

            Console.Write("Enter Details: ");
            string details = Console.ReadLine();

            LeadInteraction interaction = new LeadInteraction()
            {
                LeadId = lid,
                InteractionType = type,
                Details = details,
                InteractionDate = DateTime.Now
            };

            interactionService.AddInteraction(interaction);
            Console.WriteLine("Interaction Added!");
            break;

        case 7:
            Console.Write("Enter Lead ID: ");
            int vid = Convert.ToInt32(Console.ReadLine());

            var interactions = interactionService.GetInteractions(vid);

            foreach (var i in interactions)
            {
                Console.WriteLine($"{i.InteractionType} - {i.Details} - {i.InteractionDate}");
            }
            break;

        case 8:
            Console.Write("Enter Lead ID to Convert: ");
            int cid = Convert.ToInt32(Console.ReadLine());
            leadService.ConvertLead(cid);
            Console.WriteLine("Lead Converted Successfully!");
            break;

        case 9:
            Console.Write("Enter Name to Search: ");
            string searchName = Console.ReadLine();

            var result = leadService.SearchLead(searchName);

            foreach (var l in result)
            {
                Console.WriteLine($"{l.LeadId} - {l.Name} - {l.Email}");
            }
            break;

        case 10:
            Console.Write("Enter Rep Name: ");
            string rname = Console.ReadLine();

            Console.Write("Enter Email: ");
            string remail = Console.ReadLine();

            Console.Write("Enter Department: ");
            string dept = Console.ReadLine();

            SalesRepresentative rep = new SalesRepresentative()
            {
                Name = rname,
                Email = remail,
                Department = dept
            };

            salesRepService.AddSalesRep(rep);
            Console.WriteLine("Sales Representative Added!");
            break;

        case 11:
            Console.Write("Enter Lead ID: ");
            int alid = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Sales Rep ID: ");
            int rid = Convert.ToInt32(Console.ReadLine());

            leadService.AssignLead(alid, rid);
            Console.WriteLine("Lead Assigned Successfully!");
            break;
        case 12:
            var allLeads = leadService.GetAllLeads();
            reportService.ExportLeadsToCSV(allLeads);
            Console.WriteLine("Lead Report Exported Successfully!");
            break;

    }
}


