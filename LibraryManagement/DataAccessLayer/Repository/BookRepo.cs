using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class BookRepo : IBookRepo
    {
        private readonly BMDbcontext db;

        public BookRepo(BMDbcontext db)
        {
            this.db = db;
        }

        public bool Add(Book book)
        {
           db.Add(book);
            return db.SaveChanges()  >0;
           
        }

        public bool AddIssueRecord(IssueRecord issueRecord)
        {
           db.Add(issueRecord);
            return db.SaveChanges() >0;
        }

        public bool Delete(int id)
        {
            var b = db.books.FirstOrDefault(x=>x.BookId==id);
            if (b == null)
            {
                return false;
            }

            db.Remove(b);
            return db.SaveChanges()>0;
        }

        public List<Book> GetAllBooks()
        {
            return db.books.ToList();
        }

        public List<IssueRecord> GetAllIssueRecords()
        {
            return db.issues.Include(x => x.Book).ToList();
        }

        public Book GetByID(int id)
        {
            return db.books.FirstOrDefault(x => x.BookId == id);
        }
    }
}
