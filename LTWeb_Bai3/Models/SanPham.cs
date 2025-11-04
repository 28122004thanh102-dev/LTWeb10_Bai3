using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Bai3.Models
{
    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public decimal Gia { get; set; }
        public string Hinh { get; set; }
        public int MaLoai { get; set; }

        public virtual LoaiSanPham LoaiSanPham { get; set; }
    }
}