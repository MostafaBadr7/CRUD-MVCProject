    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccessLayer.Models
{
    public class Department: BaseEntity
    {
        public string Code { get; set; } = null!;
        [Required(ErrorMessage ="Code is required")]
        public string Name { get; set; }  = null!;

        public string? Description { get; set; }
    }
}
