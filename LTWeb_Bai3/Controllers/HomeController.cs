using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTWeb_Bai3.Models;

namespace LTWeb_Bai3.Controllers
{
    public class HomeController : Controller
    {
        private YourDbContext db = new YourDbContext();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult DanhMuc()
        {
            var loai = db.LoaiSanPhams.ToList();
            return PartialView(loai);
        }

        // Hiển thị sản phẩm theo loại
        public ActionResult HienThiTheoLoai(int id)
    {
        var sanpham = db.SanPhams.Where(s => s.MaLoai == id).ToList();
        var loai = db.LoaiSanPhams.Find(id);
        ViewBag.TenLoai = loai.TenLoai;
        return View(sanpham);
    }
    }
}
