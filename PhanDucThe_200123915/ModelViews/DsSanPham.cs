using PhanDucThe_200123915.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PhanDucThe_200123915.ModelViews
{
    public class DsSanPham
    {
        public List<SanPham> _danhSachSanPham = new List<SanPham>();
        public List<SanPham> DanhSachSanPham
        {
            get { return _danhSachSanPham; }
            set { _danhSachSanPham =  value; }
        }
    }
}