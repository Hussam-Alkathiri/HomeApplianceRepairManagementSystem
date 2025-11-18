using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeApplianceRepairManagementSystem.System.Context
{
    public class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string con = "Server=. ;Database=RepairManagementSystem ;Integrated Security=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(con);
        }

        public DbSet<Models.Customer> Customers { get; set; }
        public DbSet<Models.Technician> Technicians { get; set; }
        public DbSet<Models.RepairOrder> RepairOrders { get; set; }
        public DbSet<Models.SparePart> SpareParts { get; set; }
        public DbSet<Models.Invoice> Invoices { get; set; }
    }
}
