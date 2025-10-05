using PhanDucThe_200123915.DataBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PhanDucThe_200123915.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult HandleLogin(string std, string password) 
        {
            DuLieuBase duLieuBase = new DuLieuBase();
            bool result = duLieuBase.check(std, password);
            if (result)
            {
                return RedirectToAction("Index", "HienThiSanPham");
            }
            else
            {
                ViewBag.ErrorMessage = "Sai số điện thoại hoặc mật khẩu!";
                return View("Index");
            }
        }
    }
}