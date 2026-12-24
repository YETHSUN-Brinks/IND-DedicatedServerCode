using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class HomeController : Controller
    {
        
        public ActionResult Index()
        {
            ViewBag.Message = "Welcome to ASP.NET MVC!";

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your app description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult AccessDenied()
        {
            ViewBag.Message = "You dont have access rights to view this menu.";

            return View();
        }
    }
}
