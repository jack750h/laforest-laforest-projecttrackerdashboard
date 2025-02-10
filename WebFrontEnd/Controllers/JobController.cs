using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class JobController : Controller
    {
        private readonly JobService jobService = new JobService();
        private readonly DashService dashService = new DashService();
        private readonly StageService stageService = new StageService();

        public ActionResult ManageJobs()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            List<Job> jobs = jobService.GetJobs();
            List<Dash> dashes = new List<Dash>();
            List<Dash> jobDashes = new List<Dash>();
            List<WorkStage> stages = new List<WorkStage>();
            List<WorkStage> dashStages = new List<WorkStage>();
            foreach (Job job in jobs)
            {
                jobDashes = dashService.GetDashesByJob(job.JobID);
                foreach (Dash dash in jobDashes)
                {
                    dashes.Add(dash);
                    dashStages = stageService.GetWorkStagesByDash(dash.DashID);
                    foreach (WorkStage stage in dashStages)
                    {
                        stages.Add(stage);
                    }
                }
            }

            return View(Tuple.Create(jobs, dashes, stages));
        }

        public ActionResult CreateJob()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Job());
        }

        [HttpPost]
        public ActionResult CreateJob(Job info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.JobName) || string.IsNullOrWhiteSpace(info.JobName) || info.JobName.Length > 100)
            {
                ViewBag.Msg = "Job Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ClientName) || string.IsNullOrWhiteSpace(info.ClientName) || info.ClientName.Length > 100)
            {
                ViewBag.Msg = "Client Name is required.";
                return View(info);
            }
            if (!jobService.CreateJob(info))
            {
                ViewBag.Msg = "There was a problem creating that Job.";
                return View(info);
            }

            return RedirectToAction("ManageJobs");
        }

        public ActionResult UpdateJob(int jobID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(jobService.GetJob(jobID));
        }

        [HttpPost]
        public ActionResult UpdateJob(Job info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.JobName) || string.IsNullOrWhiteSpace(info.JobName) || info.JobName.Length > 100)
            {
                ViewBag.Msg = "Job Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.ClientName) || string.IsNullOrWhiteSpace(info.ClientName) || info.ClientName.Length > 100)
            {
                ViewBag.Msg = "Client Name is required.";
                return View(info);
            }
            if (!jobService.UpdateJob(info))
            {
                ViewBag.Msg = "There was a problem saving that Job.";
                return View(info);
            }

            return RedirectToAction("ManageJobs");
        }

        public ActionResult HoldJob(int jobID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(jobService.GetJob(jobID));
        }

        [HttpPost]
        public ActionResult HoldJob(Job info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.HoldReason) || string.IsNullOrWhiteSpace(info.HoldReason) || info.HoldReason.Length > 255)
            {
                ViewBag.Msg = "Hold Reason is required.";
                return View(info);
            }
            if (!jobService.HoldJob(info))
            {
                ViewBag.Msg = "There was a problem holding that Job.";
                return View(info);
            }

            return RedirectToAction("ManageJobs");
        }

        public ActionResult ReleaseJob(int jobID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            jobService.ReleaseJobHold(jobID);

            return RedirectToAction("ManageJobs");
        }

        public ActionResult CompleteJob(int jobID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            jobService.CompleteJob(jobID);

            return RedirectToAction("ManageJobs");
        }
    }
}