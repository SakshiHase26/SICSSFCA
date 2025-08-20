using WebApplication6.Models;
using System.Web.Mvc;
using WebApplication6.Service;
using System.Data.Entity;
using WebApplication3.Service;

namespace WebApplication6.Controllers
{
    public class AttendanceController : Controller
    {
        AttendanceDAL attendanceDAL = new AttendanceDAL();
        //GET: User
        public ActionResult List()
        {
            var data = attendanceDAL.GetUsers();
            return View(data);
        }



        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(AttendanceModel user)
        {
            if (attendanceDAL.InsertUser(user))
            {
                TempData["InsertMsg"] = "<script>alert('User saved sucessful..')</script>";
                return RedirectToAction("List");
            }
            else
            {
                TempData["InsertErrorMsg"] = "<script>alert('Data not Saved..')</script>";
            }
            return View();
        }

        public ActionResult Details(int Id)
        {
            var data = attendanceDAL.GetUsers().Find(a => a.AttendanceID == Id);
            return View(data);
        }
        public ActionResult Edit(int Id)
        {
            var data = attendanceDAL.GetUsers().Find(a => a.AttendanceID == Id);
            return View(data);
        }


        [HttpPost]

       
        public ActionResult Edit(AttendanceModel user)
        {
            if (ModelState.IsValid) // Ensure Model Validation
            {
                if (attendanceDAL.UpdateUser(user))
                {
                    TempData["UpdateMsg"] = "<script>alert('User updated successful..')</script>";
                    return RedirectToAction("List");
                }
                else
                {
                    TempData["UpdateErrorMsg"] = "<script>alert('Data not updated..')</script>";
                }
            }
            return View(user); // Return the user back for editing
        }


        public ActionResult Delete(int id)
        {
            int r = attendanceDAL.DeleteUser(id);
            if (r > 0)
            {

                TempData["DeleteMsg"] = "<script>alert('User deleted sucessful..')</script>";
                return RedirectToAction("List");
            }
            else
            {
                TempData["DeleteErrorMsg"] = "<script>alert('Data not deleted..')</script>";
            }
            return View();
        }
    }
}