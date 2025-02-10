using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Dash
    {
        [Display(Name = "Dash ID")]
        public int DashID { get; set; }

        [Display(Name = "Job ID")]
        public int JobID { get; set; }

        [Display(Name = "Dash Name")]
        public string DashName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Creation Date")]
        public DateTime CreationDate { get; set; }

        [Display(Name = "Status ID")]
        public int StatusID { get; set; }

        [Display(Name = "Hold Reason")]
        public string HoldReason { get; set; }

        [Display(Name = "Hold Date")]
        public DateTime? HoldDate { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
    }

    public class APIDash
    {
        [Display(Name = "Dash ID")]
        public int DashID { get; set; }

        [Display(Name = "Job ID")]
        public int JobID { get; set; }

        [Display(Name = "Dash Name")]
        public string DashName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
    }
}
