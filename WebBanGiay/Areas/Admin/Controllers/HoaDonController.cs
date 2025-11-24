using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebBanGiay.Controllers;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [AuthenFilter]
    public class HoaDonController : Controller
    {
        // GET: Admin/HoaDon
        DbProcess db = new DbProcess();
        private List<string> getTinhTrang() { 
            List<string> list = new List<string>();
            list.Add("Chờ xử lý");
            list.Add("Đang xử lý");
            list.Add("Thành công");
            list.Add("Thất bại");
            return list;

        }
        public ActionResult Index()
        {
            List<HoaDon> hd = db.getListHoaDon();
            ViewBag.TinhTrang = getTinhTrang();
            return View(hd);
        }

        [HttpPost]
        public ActionResult updateTinhTrang(int id, string tinhTrang)
        {
            db.updateTinhTrang(id, tinhTrang);
            List<HoaDon> hd = db.getListHoaDon();
            ViewBag.TinhTrang = getTinhTrang();
            return View("Index", hd);
        }

        public ActionResult ChiTietHoaDon(int id)
        {
            HoaDon hoaDon = db.getHoaDonById(id);
            return View(hoaDon);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            db.DeleteHoaDon(id);
            List<HoaDon> hd = db.getListHoaDon();
            ViewBag.TinhTrang = getTinhTrang();
            return RedirectToAction("Index", "HoaDon", hd);
        }
    }
}