using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeService service = new EmployeeService();

        public ActionResult ManageEmployees()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetEmployees());
        }

        public ActionResult CreateEmployee()
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(new Employee());
        }

        [HttpPost]
        public ActionResult CreateEmployee(Employee info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.FirstName) || string.IsNullOrWhiteSpace(info.FirstName) || info.FirstName.Length > 100)
            {
                ViewBag.Msg = "First Name is requried!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.LastName) || string.IsNullOrWhiteSpace(info.LastName) || info.LastName.Length > 100)
            {
                ViewBag.Msg = "Last Name is requried!";
                return View(info);
            }
            if (!info.CardNumber.HasValue || info.CardNumber.Value <= 0)
            {
                ViewBag.Msg = "Card Number is required and must be a positive number!";
                return View(info);
            }
            if (!service.CreateEmployee(info))
            {
                ViewBag.Msg = "There was a problem creating that Employee.";
                return View(info);
            }

            return RedirectToAction("ManageEmployees");
        }

        public ActionResult UpdateEmployee(int employeeID)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            return View(service.GetEmployee(employeeID));
        }

        [HttpPost]
        public ActionResult UpdateEmployee(Employee info)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            if (string.IsNullOrEmpty(info.FirstName) || string.IsNullOrWhiteSpace(info.FirstName) || info.FirstName.Length > 100)
            {
                ViewBag.Msg = "First Name is requried!";
                return View(info);
            }
            if (string.IsNullOrEmpty(info.LastName) || string.IsNullOrWhiteSpace(info.LastName) || info.LastName.Length > 100)
            {
                ViewBag.Msg = "Last Name is requried!";
                return View(info);
            }
            if (!info.CardNumber.HasValue || info.CardNumber.Value <= 0)
            {
                ViewBag.Msg = "Card Number is required and must be a positive number!";
                return View(info);
            }
            if (!service.UpdateEmployee(info))
            {
                ViewBag.Msg = "There was a problem saving that Employee.";
                return View(info);
            }

            return RedirectToAction("ManageEmployees");
        }

        public ActionResult EnableDisableEmployee(int employeeID, int value)
        {
            if (Session["Username"] == null)
                return RedirectToAction("NoPermission", "Login");

            service.EnableDisableEmployee(employeeID, value);

            return RedirectToAction("ManageEmployees");
        }
    }
}