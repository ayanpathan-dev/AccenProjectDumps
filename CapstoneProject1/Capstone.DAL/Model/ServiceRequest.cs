using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Capstone.DAL.Model
{
    public class ServiceRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(50)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Details are required.")]
        [StringLength(100)]
        public string Details { get; set; } = string.Empty;

        [Required(ErrorMessage = "RaisedBy is required.")]
        [StringLength(20)]
        public string RaisedBy { get; set; } = string.Empty;

        [Required]
        public DateTime RaisedOn { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Justification is required.")]
        [StringLength(50)]
        public string Justification { get; set; } = string.Empty;

        
        public int ReqStatus { get; set; }

        [ForeignKey("ReqStatus")]
        public Status? Status { get; set; }
    }
}
