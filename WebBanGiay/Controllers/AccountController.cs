using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanGiay.Models.Account;
using WebBanGiay.Models.Identity;
using Microsoft.Owin.Security;
using WebBanGiay.Models;
using Microsoft.AspNet.Identity.Owin;
using System.Net;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.EnterpriseServices;

namespace WebBanGiay.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(DangNhap lg)
        {
            AppDbConText appDbCt = new AppDbConText();
            AppUserStore appUs = new AppUserStore(appDbCt);
            AppUserManager appUm = new AppUserManager(appUs);
            var User = appUm.Find(lg.UserName, lg.PassWord);
            if(User != null)
            {
                var xacThuc = HttpContext.GetOwinContext().Authentication;
                var userI = appUm.CreateIdentity(User,
                    DefaultAuthenticationTypes.ApplicationCookie);
                xacThuc.SignIn(new AuthenticationProperties(), userI);
            }
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(DangKy dk)
        {
            AppDbConText appDbCt = new AppDbConText();
            AppUserStore appUs = new AppUserStore(appDbCt);
            AppUserManager appUm = new AppUserManager(appUs);
            var passHash = Crypto.HashPassword(dk.PassWord);
            AppUser newUser = new AppUser()
            {
                UserName = dk.UserName,
                PasswordHash = passHash,
                HoTen = dk.HoTen,
                Email = dk.Gmail,
                PhoneNumber = dk.Phone
            };
            IdentityResult iden = appUm.Create(newUser);
            if (iden.Succeeded)
            {
                appUm.AddToRole(newUser.Id, "customer");
                var authen = HttpContext.GetOwinContext().Authentication;
                var userIdentity = appUm.CreateIdentity(newUser,
                    DefaultAuthenticationTypes.ApplicationCookie);
                authen.SignIn(new AuthenticationProperties(), userIdentity);
            }
            return RedirectToAction("Index", "Home");
        }

        [Authorize]
        public ActionResult Logout()
        {
            var authManager = HttpContext.GetOwinContext().Authentication;
            authManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "Account");
        }

        [Authorize]
        public ActionResult Profile()
        {
            string userId = User.Identity.GetUserId(); 

            using (var db = new AppDbConText())
            {
                var user = db.Users.Find(userId); 

                if (user == null)
                    return RedirectToAction("Login");

                return View(user);
            }
        }
        [Authorize]
        public ActionResult EditProfile()
        {
            string userId = User.Identity.GetUserId();
            var user = new AppDbConText().Users.Find(userId);

            if (user == null)
                return RedirectToAction("Login");

            return View(user); 
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult EditProfile(AppUser model)
        {
            DbProcess dbp = new DbProcess();
            if (ModelState.IsValid)
            {
                try
                {
                    bool result = dbp.updateUser(model);

                    if (result)
                    {
                        TempData["Success"] = "Cập nhật thông tin thành công!";
                        return RedirectToAction("Profile");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Cập nhật thất bại. Vui lòng thử lại.");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi: " + ex.Message);
                }
            }

            return View(model);
        }
        [Authorize]
        public ActionResult OrderHistory()
        {
            string userId = User.Identity.GetUserId();

            var dsHoaDon = new myDbQL_BanGiay()
                .hoaDon
                .Where(h => h.IdUser == userId)
                .OrderByDescending(h => h.NgayDat)
                .ToList();

            return View(dsHoaDon);
        }
        [Authorize]
        public ActionResult OrderDetail(int id)
        {
            string userId = User.Identity.GetUserId();

            var hd = new myDbQL_BanGiay()
                .hoaDon
                .FirstOrDefault(h => h.IdHoaDon == id && h.IdUser == userId);

            if (hd == null)
                return HttpNotFound();

            return View(hd);
        }
    }
}