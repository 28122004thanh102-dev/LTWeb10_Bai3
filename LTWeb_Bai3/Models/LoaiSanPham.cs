using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTWeb_Bai3.Models
{
    public class LoaiSanPham
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; }
    }

}