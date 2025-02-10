using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Employee
    {
        [Display(Name = "Employee ID")]
        public int EmployeeID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Employee Number - Full Name")]
        public string FullName { get; set; }

        [Display(Name = "Card Number")]
        public int? CardNumber { get; set; }

        [Display(Name = "Enabled")]
        public bool Enabled { get; set; }
    }
}
