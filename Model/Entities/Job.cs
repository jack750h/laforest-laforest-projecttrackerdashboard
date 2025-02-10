using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Job
    {
        [Display(Name = "Job ID")]
        public int JobID { get; set; }

        [Display(Name = "Job Name")]
        public string JobName { get; set; }

        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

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

    public class APIJob
    {
        [Display(Name = "Job ID")]
        public int JobID { get; set; }

        [Display(Name = "Job Name")]
        public string JobName { get; set; }

        [Display(Name = "Client Name")]
        public string ClientName { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
    }
}
