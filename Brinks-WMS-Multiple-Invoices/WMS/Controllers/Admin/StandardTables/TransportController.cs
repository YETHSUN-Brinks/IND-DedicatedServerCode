using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers.Admin.StandardTables
{
    public class TransportController : Controller
    {
        // GET: Transport
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AddTransport()
        {
            return View();
        }

        public ActionResult ViewTransportDetail()
        {
            return View();
        }
    }
}