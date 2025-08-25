using BroadbandBazaar.Models;
using System.Collections.Generic;
using System.Web.Mvc;

namespace BroadbandBazaar.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/AdminLogin
        [HttpGet]
        public ActionResult AdminLogin()
        {
            return View();
        }

        // POST: /Account/AdminLogin
        [HttpPost]
        public ActionResult AdminLogin(string Username, string Password)
        {
            // Replace this with your actual database authentication
            if (Username == "admin" && Password == "admin123")
            {
                // Clear any existing session
                Session.Abandon();

                // Set new session variables
                Session["AdminId"] = 1; // Replace with real AdminId from DB
                Session["AdminName"] = "Administrator"; // Replace with real name

                return RedirectToAction("Dashboard", "Account");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // GET: /Account/OperatorLogin
        [HttpGet]
        public ActionResult OperatorLogin()
        {
            return View();
        }

        // POST: /Account/OperatorLogin
        [HttpPost]
        public ActionResult OperatorLogin(string Username, string Password)
        {
            // Replace this with your actual database authentication
            if (Username == "operator" && Password == "operator123")
            {
                // Clear any existing session
                Session.Abandon();

                // Set new session variables
                Session["OperatorId"] = 101; // Replace with real OperatorId from DB
                Session["OperatorName"] = "Operator One"; // Replace with real name

                return RedirectToAction("OperatorDashboard", "Account");
            }

            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        // GET: /Account/Logout
        public ActionResult Logout()
        {
            string name = Session["AdminName"] as string ?? Session["OperatorName"] as string;
            TempData["LogoutName"] = name ?? "You";
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // Admin Dashboard (requires authentication)
        public ActionResult Dashboard()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("AdminLogin", "Account");
            }

            ViewBag.AdminName = Session["AdminName"];
            // TODO: Load dashboard data
            return View();
        }

        // Operator Dashboard (requires authentication)
        public ActionResult OperatorDashboard()
        {
            if (Session["OperatorId"] == null)
            {
                return RedirectToAction("OperatorLogin", "Account");
            }

            ViewBag.OperatorName = Session["OperatorName"];
            // TODO: Load operator dashboard data
            return View();
        }

        // Simulated data store (replace with your database logic)
        private static readonly List<MemberViewModel> _members = new List<MemberViewModel>();
    }
}
