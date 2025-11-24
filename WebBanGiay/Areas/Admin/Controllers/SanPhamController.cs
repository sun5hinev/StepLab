using WebBanGiay.Controllers;
using WebBanGiay.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Threading.Tasks;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [AuthenFilter]
    public class SanPhamController : Controller
    {
        myDbQL_BanGiay db = new myDbQL_BanGiay();
        DbProcess dbs = new DbProcess();
        // GET: SanPham
        public ActionResult Index()
        {
            List<sanPham> sanPhams = dbs.getListsanPham();
            return View(sanPhams);
        }

        public ActionResult Create()
        {
            ViewBag.DanhMuc = db.danhMuc.ToList();
            ViewBag.Mau = db.Mau.ToList();
            ViewBag.Hang = db.Hang.ToList();
            ViewBag.Size = db.Size.ToList();
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(sanPham s, int Mau, int[] dsSize, int[] dsSl, IEnumerable<HttpPostedFileBase> files)
        {
            s.tenSP = s.tenSP.ToUpper();
            db.sanPham.Add(s);

            int idSp = s.IdSP;
            int n = dsSize.Length;
            for (int i = 0; i < n; i++)
            {
                sanPhamBienThe spbt = new sanPhamBienThe();
                spbt.IdSP = idSp;
                spbt.IdMau = Mau;
                spbt.IdSize = dsSize[i];
                spbt.SoLuong = dsSl[i];
                db.sanPhamBienThe.Add(spbt);
            }

            if (files != null)
            {
                var dropbox = new DropboxHelper("sl.u.AGKkQtGGvV6rlWlqjv7ALdGnEmKfprxxT4r7e-fH1iX4U5xqNd6RtAA8fHf6iHdvjCEQ79f0GsbrQXqhhBukbOGthtVJTIdIH-ZXvuL5uC0HGctJ8tLp2zHAZmMRf3O7gk12XU2sWBPr-T32xU1Uhw2CcWtAGZ8sWCXzzPgnGfFVYkLAoMEkGbNQFxgv9HiWMpsnWmDSP9OK5lp62fk2zPO4_tscoqZVwGH7-UBgNnMo3_prOhOdbt_soEznbGigr3zy_6wOOugfKhyxTPrAw4gGzUWyhW2Hh9JQivUWql0ajNxdnNFoxegjq7jE4n1kzg5T6NbVDfcg7JDXeBTWQN-UYuEWHtEC9P_b0dpuSklYhftxhY_Qd1FFoYJFkI_uwBCZkQrJd_cUEdjp4k99njqWMVyYOEtGBSbtOYN8tGDBckSIOpxW90XPPhP7tFSLWqgf-hikYNsANPpja9PRgZ2gu7iXZWnnvtGpAq3hIoA84zxWtKmqpKKZyt_9zWglwQIWwC_ywhiHS28NC1vTsNnTKrz3VEpQwAEsBL6eCyAjE6umG6fDxSkj6JB6hFfGyfTNCPL2J37_pYixNL7oi4iAbadsoHSPXIw2PRrqB41GefOCOX4tvorawU8ddOe5sdFrUa3nEkqylM6BtYK2_aVPZbH9qfcuCJnddwt89en3PT0tdzMTopgD8jbuCX0U9D8isLkZ0VEtGF9IbD0U0wQsVxGSiwxFVbb61OQIgmHn5VxcG1i-gmPumAzDVsmv0zmbyPbZsetIZ8dXQU85yHqvNK_VicZNh0RpNpsgs8YntmUJF3Nq_p9irhoo2cCLkUNRjQvxrK1u5r7mz1dwRJGB0HUmsya_h9654UOLDBoj1OCn4eeN1mdv71BMhCTHZFMkgfCXHqxIPof-NlqAh2sZFM7reYikuLODMxD4iE--PQfKAB1Sqj3FSdh-63b943cL47fNGoEoSuMfRU5-kaKa9-21yESVGjQxVnkWOT1zNkfOfTq_EuPZrikIUk6CxD3x0VU7r2_pkah1eW7WurssndFMQOXzcevbxBTKGuRv6EKzPt5cMrx8gNNyNRVM9mJdhhQyiEGs5ItUStm80NChFN4zaN16D2DWiQ_-5Q-efB3W450C_13I3uxj6vbS4gWKRfpeyMoLpx_CxlqV6wy9hPqpbz_6EnOOEYMRV5Osf6uOR-sgHoSZ8QHp7TmerBbsYfoZitULCqRYYFDvv5H4geRAFmol9wUgpmQYuQIS3I-qv8kPRicQcx2oEuuy1FkE3sRPEFOsI1yhpPfeQ9dKb5gsESA-JOBzJk80VOuuZvdGlU3EJcrQ8QLioQf2KdyoPAY2mvGyP1SBpqRvJ7G_ZX_Bi8mPguYPzEpSR16Mv6Ik9UHZ79IIM9YmVURHRQWXivIJbofiSVmzx_NCK5-bCceLF77d6QqLUZik0d2nJE3GYQodgtNkOm9i2fI0Zv9mBp9lUESXqZSfT-8HImGA");
                foreach (var file in files)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        var url = await dropbox.UploadFile(file.InputStream, file.FileName);
                        var a = new Anh
                        {
                            ImageURL = url,
                            sanPham = s
                        };
                        db.Anh.Add(a);
                    }
                }
            }
            db.SaveChanges();


            return RedirectToAction("Index", "DashBoard");
        }


        public ActionResult Edit(int id)
        {
            ViewBag.DanhMuc = db.danhMuc.ToList();
            ViewBag.Mau = db.Mau.ToList();
            ViewBag.Hang = db.Hang.ToList();
            ViewBag.Size = db.Size.ToList();
            sanPham s = dbs.getsanPhamById(id);
            return View(s);
        }


        [HttpPost]
        public ActionResult Edit(sanPham s, int Mau, int[] dsSize, int[] dsSl, string[] dsAnh)
        {
            //
            sanPham sp = db.sanPham.FirstOrDefault(t => t.IdSP == s.IdSP);
            sp.tenSP = s.tenSP;
            sp.moTa = s.moTa;
            sp.Gia = s.Gia;
            sp.danhMuc.IdDMuc = s.IdDMuc;
            sp.Hang.IdHang = s.IdHang;

            // 
            foreach(var i in db.sanPhamBienThe.Where(t => t.IdSP == s.IdSP))
            {
                db.sanPhamBienThe.Remove(i);
            }
            foreach (var i in db.Anh.Where(t => t.IdSP == s.IdSP))
            {
                db.Anh.Remove(i);
            }

            int idSp = s.IdSP;
            int n = dsSize.Length;
            for (int i = 0; i < n; i++)
            {
                sanPhamBienThe spbt = new sanPhamBienThe();
                spbt.IdSP = idSp;
                spbt.IdMau = Mau;
                spbt.IdSize = dsSize[i];
                spbt.SoLuong = dsSl[i];
                db.sanPhamBienThe.Add(spbt);
            }

            foreach (var item in dsAnh)
            {
                Anh a = new Anh();
                a.ImageURL = item;
                a.sanPham = sp;
                db.Anh.Add(a);
            }

            db.SaveChanges();

            return RedirectToAction("Index", "DashBoard");
        }


        [HttpPost]
        public ActionResult Delete(int id)
        {
            if (dbs.DeleteSanPham(id))
            {
                return RedirectToAction("Index", "SanPham");
            }
            else
            {
                List<sanPham> sanPhams = dbs.getListsanPham();
                TempData["Error"] = "Lỗi do đã sản phẩm thuộc danh mục này";
                return View("Index", sanPhams);
            }
        }
    }
}