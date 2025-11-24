using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanGiay.Models;
namespace WebBanGiay.Controllers
{
    public class HomeController : Controller
    {
        private myDbQL_BanGiay db = new myDbQL_BanGiay();
        // GET: Hone
        public ActionResult Index()
        {
            var sanPhams = db.sanPham.ToList();
            return View(sanPhams);
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SendContact(string Name, string Email, string Phone, string Message)
        {
            TempData["Success"] = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi sớm.";
            return RedirectToAction("Contact");
        }

    }
}