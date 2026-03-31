using LeadManagementSystem.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LeadManagementSystem.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Lead> Leads { get; set; }
        public DbSet<LeadInteraction> LeadInteractions { get; set; }
        public DbSet<SalesRepresentative> SalesRepresentatives { get; set; }
    }
}
