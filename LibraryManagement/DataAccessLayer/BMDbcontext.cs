using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DataAccessLayer
{
    public class BMDbcontext : DbContext
    {
      public BMDbcontext() { }

      public BMDbcontext(DbContextOptions<BMDbcontext> options) : base(options) { }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=AZ-LKM-DNET-002;Initial Catalog=BookManagement;Integrated Security=true;MultipleActiveResultSets=true;TrustServerCertificate=true;");
            }
        }

        public DbSet<Book> books { get; set; }
        public DbSet<IssueRecord> issues { get; set; }
        


    }
}
