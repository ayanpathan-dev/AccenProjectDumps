using LHM.DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LHM.DataAccess
{
    public class LHMDbContext : DbContext
    {
        public LHMDbContext()
        {

        }
        public LHMDbContext(DbContextOptions<LHMDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // base.OnConfiguring(optionsBuilder);
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LHM;Integrated Security=True;TrustServerCertificate=False;");
                  //  "Data Source=AZ-LKM-DNET-002;Initial Catalog=LHM;Integrated Security=true;MultipleActiveResultSets=true;TrustServerCertificate=true;");
            }

            
        }

        public DbSet<Patient> Patients{ get; set; }
        public DbSet<Appointment> Appointments{ get; set; }
    }
}
