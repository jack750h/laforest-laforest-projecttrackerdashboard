using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class StageController : Controller
    {
        private readonly StageService service = new StageService();

        public ActionResult CreateStage(int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            WorkStage info = new WorkStage()
            {
                DashID = dashID
            };

            return View(info);
        }

        [HttpPost]
        public ActionResult CreateStage(WorkStage info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.StageName) || string.IsNullOrWhiteSpace(info.StageName) || info.StageName.Length > 100)
            {
                ViewBag.Msg = "Stage Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 255)
            {
                ViewBag.Msg = "Description is required.";
                return View(info);
            }
            if (!service.CreateStage(info))
            {
                ViewBag.Msg = "There was a problem creating that Stage.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult UpdateStage(int stageID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetWorkStage(stageID));
        }

        [HttpPost]
        public ActionResult UpdateStage(WorkStage info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.StageName) || string.IsNullOrWhiteSpace(info.StageName) || info.StageName.Length > 100)
            {
                ViewBag.Msg = "Stage Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 255)
            {
                ViewBag.Msg = "Description is required.";
                return View(info);
            }
            if (!service.UpdateStage(info))
            {
                ViewBag.Msg = "There was a problem saving that Dash.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult DeleteStage(int dashID, int stageID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.DeleteWorkStage(stageID);

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult HoldStage(int stageID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetWorkStage(stageID));
        }

        [HttpPost]
        public ActionResult HoldStage(WorkStage info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.HoldReason) || string.IsNullOrWhiteSpace(info.HoldReason) || info.HoldReason.Length > 255)
            {
                ViewBag.Msg = "Hold Reason is required.";
                return View(info);
            }
            if (!service.HoldWorkStage(info))
            {
                ViewBag.Msg = "There was a problem holding that Stage.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult ReleaseStage(int dashID, int stageID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.ReleaseWorkStageHold(stageID);

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult CompleteStage(int dashID, int stageID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.CompleteWorkStage(stageID);

            return RedirectToAction("ManageJobs", "Job");
        }
    }
}