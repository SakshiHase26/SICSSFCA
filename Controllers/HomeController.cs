using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    public class HomeController : Controller
    {
        private Data.ApplicationDbContext db=new Data.ApplicationDbContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            //ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [Authorize(Roles=MyConstants.RoleAdmin)]
        public ActionResult AdminArea()
        {
            return View();
        }
        [Authorize(Roles = MyConstants.RoleUser)]
      
        public ActionResult UserArea()
        {
            // Debugging: Print session values
            System.Diagnostics.Debug.WriteLine("🔍 Checking Session in UserArea:");

            // ✅ Check if session exists
            if (Session["StudentID"] == null || Session["UserID"] == null)
            {
                System.Diagnostics.Debug.WriteLine("❌ Session Variables Are Empty!");
                return RedirectToAction("Login", "Account"); // Force re-login if session is missing
            }

            System.Diagnostics.Debug.WriteLine("✅ Session in UserArea - StudentID: " + Session["StudentID"]);
            System.Diagnostics.Debug.WriteLine("✅ Session in UserArea - UserID: " + Session["UserID"]);
            System.Diagnostics.Debug.WriteLine("✅ Session in UserArea - Username: " + Session["Username"]);

            return View();
        }


        public ActionResult dashpartial()
        {
            return View();
        }
        public JsonResult GetDashboardCounts()
        {
            var data = new
            {
                totalUsers = db.Student.Count(),
                totalIDCards = db.AccessLogs.Count(),
                totalAttendance = db.Attendance.Count()
            };
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAttendanceChartData()
        {
            var attendanceData = db.Attendance
                .GroupBy(a => a.ClassName)
                .Select(g => new
                {
                    ClassName = g.Key,
                    Present = g.Count(a => a.Status == "Present"),
                    Absent = g.Count(a => a.Status == "Absent")
                }).ToList();

            return Json(attendanceData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Placement()
        {
            return View();
        }
        public ActionResult Adimition()
        {
            return View();
        }
    }
}