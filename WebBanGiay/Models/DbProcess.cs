using WebBanGiay.Controllers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Mvc;
using System.Web.WebPages.Html;
using WebBanGiay.Models.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System.Web.UI.WebControls;

namespace WebBanGiay.Models
{
    public class DbProcess
    {
        myDbQL_BanGiay db;
        AppDbConText dbUser;
        public DbProcess()
        {
            db = new myDbQL_BanGiay();
            dbUser = new AppDbConText();
        }

        // HANG
        public List<Hang> getListHang()
        {
            return db.Hang.ToList();
        }

        public Hang getHangById(int? id)
        {
            return db.Hang.FirstOrDefault(t => t.IdHang == id);
        }

        public bool addHang(Hang h)
        {
            if (h != null)
            {
                db.Hang.Add(h);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool UpdateHang(Hang h)
        {
            if (h != null)
            {
                Hang tmp = getHangById(h.IdHang);
                tmp.tenHang = h.tenHang;
                tmp.XuatXu = h.XuatXu;
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool DeleteHang(int? id)
        {
            try
            {
                Hang tmp = getHangById(id);
                db.Hang.Remove(tmp);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        //----
        public List<danhMuc> getListdanhMuc()
        {
            return db.danhMuc.ToList();
        }

        public danhMuc getDanhMucById(int? id)
        {
            return db.danhMuc.FirstOrDefault(t => t.IdDMuc == id);
        }

        public bool addDanhMuc(danhMuc m)
        {
            if (m != null)
            {
                db.danhMuc.Add(m);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool UpdateDanhMuc(danhMuc dm)
        {
            if (dm != null)
            {
                danhMuc tmp = getDanhMucById(dm.IdDMuc);
                tmp.tenDMuc = dm.tenDMuc;
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool DeleteDanhMuc(int? id)
        {
            try
            {
                danhMuc tmp = getDanhMucById(id);
                db.danhMuc.Remove(tmp);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Mau sac
        public List<Mau> getListMau()
        {
            return db.Mau.ToList();
        }
        public Mau getMauById(int? id)
        {
            return db.Mau.FirstOrDefault(t => t.IdMau == id);
        }

        public bool addMau(Mau m)
        {
            if(m != null)
            {
                db.Mau.Add(m);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool DeleteMau(int? id)
        {
            if (id != null)
            {
                Mau tmp = getMauById(id);
                db.Mau.Remove(tmp);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool UpdateMau(Mau m)
        {
            if (m != null)
            {
                Mau tmp = getMauById(m.IdMau);
                tmp.maMau = m.maMau;
                tmp.tenMau = m.tenMau;
                db.SaveChanges();
                return true;
            }
            return false;
        }
        //-----

        public List<Size> getListSize()
        {
            return db.Size.ToList();
        }

        public Size getSizeById(int id)
        {
            return db.Size.FirstOrDefault(t =>t.IdSize == id);
        }
        public bool addSize(Size s)
        {
            if (s != null)
            {
                db.Size.Add(s);
                db.SaveChanges();
                return true;
            }
            return false;
        }

        public bool DeleteSize(int id)
        {
            try
            {
                Size tmp = getSizeById(id);
                db.Size.Remove(tmp);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;

            }
        }

        public List<sanPhamBienThe> getListsanPhamBienThe()
        {
            return db.sanPhamBienThe.ToList();
        }

        public List<sanPham> getListsanPham()
        {
            return db.sanPham.ToList();
        }

        public sanPham getsanPhamById(int? id)
        {
            return db.sanPham.FirstOrDefault(t => t.IdSP == id);
        }

        public bool DeleteSanPham(int? id)
        {
            try
            {
                sanPham tmp = getsanPhamById(id);
                db.sanPham.Remove(tmp);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Anh> getListAnh()
        {
            return db.Anh.ToList();
        }
        public List<sanPham> TimKiemSanPham(string tuKhoa)
        {
            if (string.IsNullOrEmpty(tuKhoa))
            {
                return db.sanPham.ToList();
            }

            tuKhoa = tuKhoa.Trim().ToLower();

            var ketQua = db.sanPham
                .Where(sp =>
                    sp.tenSP.ToLower().Contains(tuKhoa) ||
                    sp.moTa.ToLower().Contains(tuKhoa)
                )
                .ToList();

            return ketQua;
        }

        // Hoa don
        public List<HoaDon> getListHoaDon()
        {
            return db.hoaDon.ToList();
        }

        public HoaDon getHoaDonById(int id)
        {
            return db.hoaDon.FirstOrDefault(t => t.IdHoaDon == id);
        }
        public bool updateTinhTrang(int id, string tinhTrang)
        {
            try
            {
                var hoaDon = getHoaDonById(id);
                hoaDon.TinhTrang = tinhTrang;
                db.SaveChanges();
                return true;
            }catch
            {
                return false;
            }
        }

        public bool DeleteHoaDon(int id)
        {
            try
            {
                var hoaDon = getHoaDonById(id);
                db.hoaDon.Remove(hoaDon);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        //user
        public List<AppUser> getUserByRole(string role)
        {
            string idRole = dbUser.Roles.FirstOrDefault(t => t.Name == role).Id.ToString(); 
            var users = dbUser.Users
                      .Where(u => u.Roles.Any(r => r.RoleId == idRole))
                      .ToList();
            return users;
        }

        public AppUser getUserByID(string id)
        {
            return dbUser.Users.FirstOrDefault(t => t.Id == id);
        }

        public List<IdentityRole> getListRolses()
        {
            List<IdentityRole> roles = dbUser.Roles.ToList();

            return roles;
        }

        public IdentityRole getRolseById(string id)
        { 
            return dbUser.Roles.FirstOrDefault(t => t.Id == id);
        }

        public IdentityRole getRolseByName(string name)
        {
            return dbUser.Roles.FirstOrDefault(t => t.Name == name);
        }

        public bool updateUser(AppUser user)
        {
            AppUser u = dbUser.Users.FirstOrDefault(t => t.Id == user.Id);
            u.HoTen = user.HoTen;
            u.NgaySinh = user.NgaySinh;
            u.Gioitinh = user.Gioitinh;
            u.Email = user.Email;
            u.PhoneNumber = user.PhoneNumber;
            u.DiaChi = user.DiaChi;
            u.QuanHuyen = user.QuanHuyen;
            u.PhuongXa  = user.PhuongXa;
            u.ThanhPho = user.ThanhPho;
            dbUser.SaveChanges();
            return true;
        }

        public bool UpdateNameRols(IdentityRole r)
        {
            IdentityRole role = getRolseById(r.Id);
            role.Name = r.Name;
            dbUser.SaveChanges();
            return true;
        }

        public bool DeleteAccount(string id)
        {
            AppUser user = getUserByID(id);
            dbUser.Users.Remove(user);
            dbUser.SaveChanges();
            return true;
        }

        public bool ThuQuyen(string id)
        {
            var appUs = new AppUserStore(dbUser);
            var appUm = new AppUserManager(appUs);
            AppUser user = appUm.FindById(id);
            var roles = appUm.GetRoles(user.Id);

            foreach (var r in roles)
            {
                appUm.RemoveFromRole(user.Id, r);
            }

            appUm.AddToRole(user.Id, "user");
            return true;
        }

        public bool capQuyen(string id)
        {
            var appUs = new AppUserStore(dbUser);
            var appUm = new AppUserManager(appUs);
            AppUser user = appUm.FindById(id);
            var roles = appUm.GetRoles(user.Id);

            foreach (var r in roles)
            {
                appUm.RemoveFromRole(user.Id, r);
            }

            appUm.AddToRole(user.Id, "admin");
            return true;
        }
    }
}