using PhanDucThe_200123915.ModelViews;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PhanDucThe_200123915.DataBase;

namespace PhanDucThe_200123915.Controllers
{
    public class SearchProductController : Controller
    {
        // GET: SearchProduct

        [HttpGet]
        public ActionResult Index(string loaiSanPham, double fromPrice, double toPrice)
        {
            DuLieuBase data = new DuLieuBase();
            DsSanPham dsSanPham = new DsSanPham();
            dsSanPham.DanhSachSanPham = data.fillterProduct(loaiSanPham, fromPrice, toPrice);
            return View(dsSanPham);
        }
    }
}