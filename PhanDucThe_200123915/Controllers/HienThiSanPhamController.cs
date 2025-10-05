using PhanDucThe_200123915.DataBase;
using PhanDucThe_200123915.ModelViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PhanDucThe_200123915.Controllers
{
    public class HienThiSanPhamController : Controller
    {
        // GET: HienThiSanPham
        public ActionResult Index()
        {
            DuLieuBase data = new DuLieuBase();
            DsSanPham result = new DsSanPham();
            result.DanhSachSanPham = data.baseListSanPham();
            return View(result);
        }
    }
}