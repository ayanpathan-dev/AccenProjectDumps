using BookManagementWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementWeb.Data
{
    public class TempDbContext : DbContext
    {
       
        DbSet<Book> books {  get; set; }
        DbSet<IssueRecord> issues { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(" ");
        }
    }
}
