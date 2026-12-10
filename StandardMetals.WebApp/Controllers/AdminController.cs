using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StandardMetals.MODEL;


namespace StandardMetals.WebApp.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult LoginUserMaster()
        {
            return View();
        }

        [HttpPost]
        public ActionResult LoginUserMaster(LoginUserMasterModel logindtl)
        {
            return View();
        }

        public ActionResult MenuMaster()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult MenuMaster()
        //{
        //    return View();
        //}

        public ActionResult SubMenuMaster()
        {
            return View();
        }
        //[HttpPost]
        //public ActionResult SubMenuMaster()
        //{
        //    return View();
        //}

        public ActionResult RoleMaster()
        {
            return View();
        }

        //public ActionResult RoleMaster()
        //{
        //    return View();
        //}

    }
}