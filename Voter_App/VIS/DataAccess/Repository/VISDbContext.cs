using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class VISDbContext : DbContext
    {
        public VISDbContext() { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=AZ-LKM-DNET-002;Initial Catalog=VISDB;Integrated Security=true;MultipleActiveResultSets=true;TrustServerCertificate=true;");
        }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<Voter> Voters { get; set; }    
        public DbSet<City> Cities { get; set; }
    }
}
