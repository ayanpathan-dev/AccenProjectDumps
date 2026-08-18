using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookManagementWeb.Models
{
    public class Book
    {
        [Key]
        
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(50)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author Name is required")]
        [StringLength(35,MinimumLength =3)]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20)]
        public string ISBN { get; set; }

      




    }
}
