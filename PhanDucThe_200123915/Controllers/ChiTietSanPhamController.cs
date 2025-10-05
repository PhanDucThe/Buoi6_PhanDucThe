using PhanDucThe_200123915.DataBase;
using PhanDucThe_200123915.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PhanDucThe_200123915.Controllers
{
    public class ChiTietSanPhamController : Controller
    {
        // GET: ChiTietSanPham
        [HttpGet]
        public ActionResult Index(string id)
        {
            DuLieuBase duLieuBase = new DuLieuBase();
            SanPham sanPham = duLieuBase.getSanPhamById(id);
            return View(sanPham);
        }
    }
}