using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class User
    {
        [Key]
        public String Username { get; set; }
        [Required]
        [StringLength(14,MinimumLength =4)]
        public String Password { get; set; }
    }
}
