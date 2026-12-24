using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers.Admin.StandardTables
{
    public class CountryController : Controller
    {

        public ActionResult ShowData()
        {
            return View();
        }
        // GET: Country
        public ActionResult Add()
        {
            return View();
        }
        public ActionResult ViewDetail()
        {
            return View("Add");
        }

        public ActionResult State()
        {
            return View();
        }
        public ActionResult AddState()
        {
            return View();
        }
        public ActionResult ViewState()
        {
            return View();
        }


        public ActionResult City()
        {
            return View();
        }
        public ActionResult AddCity()
        {
            return View();
        }
             public ActionResult ViewCity()
        {
            return View();
        }
    }
}