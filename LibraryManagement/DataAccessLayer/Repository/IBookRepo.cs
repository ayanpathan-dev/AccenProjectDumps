using DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public interface IBookRepo
    {
       public bool Add(Book book);
       public Book GetByID(int id);
       
       public List<Book> GetAllBooks();
       public bool AddIssueRecord (IssueRecord issueRecord);
       public List<IssueRecord> GetAllIssueRecords();

       public bool Delete(int id);

    }
}
