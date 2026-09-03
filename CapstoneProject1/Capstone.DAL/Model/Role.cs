using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capstone.DAL.Model
{
        public class Role
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int RoleId { get; set; }

            [Required(ErrorMessage = "Role name is required.")]
            [StringLength(35, ErrorMessage = "Role name cannot exceed 35 characters.")]
            public string RoleName { get; set; } = string.Empty;
        }
}
