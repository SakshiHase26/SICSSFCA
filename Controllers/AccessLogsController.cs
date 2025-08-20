using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication6.Models;
using WebApplication6.Models;
using WebApplication6.Service;

namespace WebApplication3.Controllers
{
    public class AccessLogsController:Controller
    {
        AccessLogsDAL classDAL = new AccessLogsDAL();
        // GET: User
        public ActionResult List()
        {
            var data = classDAL.GetUsers();
            return View(data);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(AccessLogsModel user)
        {
            if (classDAL.InsertClass(user))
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
            var data = classDAL.GetUsers().Find(a => a.LogID == Id);
            return View(data);
        }
        public ActionResult Edit(int Id)
        {
            var data = classDAL.GetUsers().Find(a => a.LogID == Id);
            return View(data);
        }


        [HttpPost]
        public ActionResult Edit(AccessLogsModel user)
        {
            if (classDAL.UpdateClass(user))
            {
                TempData["UpdateMsg"] = "<script>alert('User updated sucessful..')</script>";
                return RedirectToAction("List");
            }
            else
            {
                TempData["UpdateErrorMsg"] = "<script>alert('Data not updated..')</script>";
            }
            return View();
        }

        public ActionResult Delete(int id)
        {
            int r = classDAL.DeleteClass(id);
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