using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;

namespace WMS.Controllers.Admin.StandardTables
{
    public class ServiceTypeController : Controller
    {
         public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();

        public ServiceTypeController()
        {
            _shipmentmodel = new DataInfo();
        }
        // GET: ServiceType
        public ActionResult ServiceType()
        {
            return View("ServiceTypeView");
        }

        public ActionResult ServiceTypeIndex()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        public ActionResult ViewServicetypeDetails()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();

        }

    }
}