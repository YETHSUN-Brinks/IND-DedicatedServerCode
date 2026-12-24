using System;
using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Collections.Generic;
using System.Text;
using CDPStopEntry.Content.Authorization;

namespace CDPStopEntry.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        [CustomAuthorizationAttribute]
        public ActionResult Index()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
        }
    }
}