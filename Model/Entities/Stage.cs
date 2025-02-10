using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class WorkStage
    {
        [Display(Name = "Stage ID")]
        public int StageID { get; set; }

        [Display(Name = "Dash ID")]
        public int DashID { get; set; }

        [Display(Name = "Stage Name")]
        public string StageName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Status ID")]
        public int StatusID { get; set; }

        [Display(Name = "Hold Reason")]
        public string HoldReason { get; set; }

        [Display(Name = "Hold Date")]
        public DateTime? HoldDate { get; set; }

        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
    }

    public class APIStage
    {
        [Display(Name = "Stage ID")]
        public int StageID { get; set; }

        [Display(Name = "Dash ID")]
        public int DashID { get; set; }

        [Display(Name = "Stage Name")]
        public string StageName { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Start Date")]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Completion Date")]
        public DateTime? CompletionDate { get; set; }
    }
}
