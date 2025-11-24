using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanGiay.Controllers;
using WebBanGiay.Models;
using WebBanGiay.Models.Identity;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [AuthenFilter]
    public class UserController : Controller
    {
        // GET: Admin/Account
        DbProcess db = new DbProcess();
        public ActionResult KhachHang()
        {
            List<AppUser> dsUser = db.getUserByRole("user");
            return View(dsUser);
        }
        public ActionResult QuanTriVien()
        {
            List<AppUser> dsUser = db.getUserByRole("admin");
            return View(dsUser);
        }

        public ActionResult Info(string id)
        {
            AppUser user = db.getUserByID(id);
            return View(user);
        }

        [HttpPost]
        public ActionResult thuQuyen(string id)
        {
            db.ThuQuyen(id);
            List<AppUser> dsUser = db.getUserByRole("admin");
            return View("QuanTriVien", dsUser);
        }

        [HttpPost]
        public ActionResult capQuyen(string id)
        {
            db.capQuyen(id);
            List<AppUser> dsUser = db.getUserByRole("user");
            return View("KhachHang", dsUser);
        }

        [HttpPost]
        public ActionResult updateInfo(AppUser user)
        {
            db.updateUser(user);
            AppUser users = db.getUserByID(user.Id);
            return View("Info", users);
        }

        public ActionResult Roles()
        {
            List<IdentityRole> dsRoles = db.getListRolses();
            return View(dsRoles);
        }

        public ActionResult EditRole(string id)
        {
            ViewBag.Mess = "Edit";
            List<IdentityRole> dsRoles = db.getListRolses();
            ViewBag.Role = db.getRolseById(id);
            return View("Roles", dsRoles);
        }


        [HttpPost]
        public ActionResult EditRole(IdentityRole role)
        {
            db.UpdateNameRols(role);
            return RedirectToAction("Roles", "User");
        }

        [HttpPost]
        public ActionResult Delete(string id)
        {
            db.DeleteAccount(id);
            return RedirectToAction("KhachHang", "User");
        }
    }
}