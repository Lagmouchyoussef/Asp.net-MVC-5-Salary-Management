using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalaryManagement.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 10, ErrorMessage = "Please enter a size of more than 10 characters")]
        public string Description { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
    }
}
