using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class DashController : Controller
    {
        private readonly DashService service = new DashService();

        public ActionResult CreateDash(int jobID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            Dash info = new Dash()
            {
                JobID = jobID
            };

            return View(info);
        }

        [HttpPost]
        public ActionResult CreateDash(Dash info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.DashName) || string.IsNullOrWhiteSpace(info.DashName) || info.DashName.Length > 100)
            {
                ViewBag.Msg = "Dash Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 255)
            {
                ViewBag.Msg = "Description is required.";
                return View(info);
            }
            if (!service.CreateDash(info))
            {
                ViewBag.Msg = "There was a problem creating that Dash.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult UpdateDash(int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetDash(dashID));
        }

        [HttpPost]
        public ActionResult UpdateDash(Dash info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.DashName) || string.IsNullOrWhiteSpace(info.DashName) || info.DashName.Length > 100)
            {
                ViewBag.Msg = "Dash Name is required.";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.Description) || string.IsNullOrWhiteSpace(info.Description) || info.Description.Length > 255)
            {
                ViewBag.Msg = "Description is required.";
                return View(info);
            }
            if (!service.UpdateDash(info))
            {
                ViewBag.Msg = "There was a problem saving that Dash.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult DeleteDash(int jobID, int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.DeleteDash(dashID);

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult HoldDash(int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetDash(dashID));
        }

        [HttpPost]
        public ActionResult HoldDash(Dash info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.HoldReason) || string.IsNullOrWhiteSpace(info.HoldReason) || info.HoldReason.Length > 255)
            {
                ViewBag.Msg = "Hold Reason is required.";
                return View(info);
            }
            if (!service.HoldDash(info))
            {
                ViewBag.Msg = "There was a problem holding that Dash.";
                return View(info);
            }

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult ReleaseDash(int jobID, int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.ReleaseDashHold(dashID);

            return RedirectToAction("ManageJobs", "Job");
        }

        public ActionResult CompleteDash(int jobID, int dashID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.CompleteDash(dashID);

            return RedirectToAction("ManageJobs", "Job");
        }
    }
}