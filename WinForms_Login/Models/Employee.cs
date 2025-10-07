using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinForms_Login.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; }

        [Required]
        public decimal FixedSalary { get; set; }

        [Required]
        public int WorkingDays { get; set; } = 0;

        [Required]
        public decimal CalculatedSalary { get; set; } = decimal.Zero;
    }
}
