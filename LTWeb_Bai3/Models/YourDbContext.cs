using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace LTWeb_Bai3.Models
{
    public class YourDbContext : DbContext
    {
        // Tên "YourDbContext" này sẽ được dùng trong Controller
        public YourDbContext() : base("YourConnectionStringName") { }

        // Khai báo các bảng
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<LoaiSanPham> LoaiSanPhams { get; set; }
    }
}