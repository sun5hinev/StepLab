using System;
using System.Linq;
using System.Web.Mvc;
using WebBanGiay.Models;
using WebBanGiay.Models.Identity;
using Microsoft.AspNet.Identity;
using System.Data.Entity;

namespace WebBanGiay.Controllers
{
    public class ShoppingController : Controller
    {
        private myDbQL_BanGiay db = new myDbQL_BanGiay();
        private AppDbConText dbUser = new AppDbConText();
        private GioHang GetUserCart()
        {
            if (!User.Identity.IsAuthenticated)
                return null;

            string userId = User.Identity.GetUserId();
            var cart = db.gioHang
                         .Where(g => g.IdUser == userId)
                         .FirstOrDefault();


            if (cart == null)
            {
                cart = new GioHang
                {
                    IdUser = userId,
                    GioHangChiTiets = new System.Collections.Generic.List<GioHangChiTiet>(),
                    NgayTao = DateTime.Now
                };
                db.gioHang.Add(cart);
                db.SaveChanges();
            }

            return cart;
        }

        public ActionResult AddToCart(int idSP, int idSize, int sl = 1)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var cart = GetUserCart();

            var bienThe = db.sanPhamBienThe
                            .FirstOrDefault(s => s.IdSP == idSP && s.IdSize == idSize);

            if (bienThe == null) return HttpNotFound();

             var item = cart.GioHangChiTiets
                            .FirstOrDefault(c => c.IdSP == idSP && c.IdGioHang == cart.IdGioHang && c.sanPhamBienThe.IdSize == idSize);
            var slcl = bienThe.SoLuong;
            if ((slcl - sl) < 0)
            {
                TempData["Error"] = "Số lượng hiện chỉ còn " + bienThe.SoLuong;
                return Redirect(Request.UrlReferrer.ToString());
            }
            if (item != null)
            {
                item.SlMua += sl;
                item.tongTien = item.SlMua * (bienThe?.sanPham.Gia ?? 0);
                bienThe.SoLuong -= sl;
            }
            else
            {
                var chiTiet = new GioHangChiTiet
                {
                    IdGioHang = cart.IdGioHang,
                    IdSP = idSP,
                    SlMua = sl,
                    tongTien = sl * (bienThe?.sanPham.Gia ?? 0),
                    sanPhamBienThe = bienThe
                };
                if (db.Entry(bienThe).State == System.Data.Entity.EntityState.Detached)
                    db.sanPhamBienThe.Attach(bienThe);
                bienThe.SoLuong -= sl;
                cart.GioHangChiTiets.Add(chiTiet);
            }

         
            db.SaveChanges();

            TempData["Success"] = "Đã thêm vào giỏ hàng!";
            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult UpdateToCart(int idSP, int idSize, int sl)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var cart = GetUserCart();

            var bienThe = db.sanPhamBienThe
                            .FirstOrDefault(s => s.IdSP == idSP && s.IdSize == idSize);

            if (bienThe == null) return HttpNotFound();

            var item = cart.GioHangChiTiets
                           .FirstOrDefault(c => c.IdSP == idSP && c.IdGioHang == cart.IdGioHang && c.sanPhamBienThe.IdSize == idSize);
            if (item != null)
            {
                    int diff = sl - item.SlMua; 
                if (bienThe.SoLuong - diff < 0)
                {
                    TempData["Error"] = "Số lượng hiện chỉ còn " + bienThe.SoLuong;
                    return Redirect(Request.UrlReferrer.ToString());
                }
                item.tongTien = item.SlMua * (bienThe?.sanPham.Gia ?? 0);
                bienThe.SoLuong -= diff ;
                item.SlMua = sl;
            }
            db.SaveChanges();

            TempData["Success"] = "Đã sửa giỏ hàng!";
            return Redirect(Request.UrlReferrer.ToString());
        }

        public ActionResult Cart()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var cart = GetUserCart();
            return View(cart);
        }

        public ActionResult Remove(int idSP, int idSize)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var cart = GetUserCart();
            var item = cart.GioHangChiTiets
                           .FirstOrDefault(c => c.IdSP == idSP && c.sanPhamBienThe.IdSize == idSize);

            if (item != null)
            {
                cart.GioHangChiTiets.Remove(item);
                var bienThe = item.sanPhamBienThe;
                bienThe.SoLuong += item.SlMua;
                db.SaveChanges();
            }

            return RedirectToAction("Cart");
        }

        public ActionResult Checkout()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            var cart = GetUserCart();
            ViewBag.Info = dbUser.Users.FirstOrDefault(t => t.Id == cart.IdUser);
           if (cart.GioHangChiTiets.Count == 0)
                return RedirectToAction("Index", "Products");

            return View(cart);
        }

        [HttpPost]
        public ActionResult Checkout(AppUser user, string diaChi, string phuongThuc)
        {
            var cart = db.gioHang
                    .Include(g => g.GioHangChiTiets.Select(c => c.sanPhamBienThe.sanPham))
                    .Include(g => g.GioHangChiTiets.Select(c => c.sanPhamBienThe.Mau))
                    .Include(g => g.GioHangChiTiets.Select(c => c.sanPhamBienThe.Size))
                    .FirstOrDefault(g => g.IdUser == user.Id);
            if (cart == null || cart.GioHangChiTiets.Count == 0)
            {
                TempData["Error"] = "Giỏ hàng trống!";
                return RedirectToAction("Cart", "Shopping", cart);
            }



            HoaDon hoaDon = new HoaDon();
            hoaDon.IdUser = user.Id;
            hoaDon.NgayDat = DateTime.Now;
            hoaDon.TinhTrang = "Chờ xử lý";
            hoaDon.DiaChiGiaoHang = diaChi;
            hoaDon.PhuongThucThanhToan = phuongThuc;
            hoaDon.hoaDonChiTiets = cart.GioHangChiTiets.Select(c => new HoaDonChiTiet
            {
                IdSP = c.IdSP,
                IdMau = c.IdMau,
                IdSize = c.IdSize,
                SoLuong = c.SlMua,
                Gia = c.tongTien / c.SlMua
            }).ToList();

            db.hoaDon.Add(hoaDon);
            db.gioHangChiTiet.RemoveRange(cart.GioHangChiTiets);
            db.gioHang.Remove(cart);
            db.SaveChanges();

             return RedirectToAction("Cart", "Shopping", cart);
        }



    }
}
