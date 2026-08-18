using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccessLayer.Models
{
    public class IssueRecord
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IssueId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public  DateTime IssueDate { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }
    }
}