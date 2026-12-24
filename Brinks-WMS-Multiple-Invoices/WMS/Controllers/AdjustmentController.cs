using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;

namespace WMS.Controllers
{
    public class AdjustmentController : Controller
    {
        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();

        public AdjustmentController()
        {
            _shipmentmodel = new DataInfo();
        }
        // GET: Adjustment
        public ActionResult AdjustmentRequest()
        {
            return View();
        }
        public ActionResult Adjustment()
        {
            return View();
        }
        public ActionResult AdjustmentRequestNewRequestOpenDetail()
        {
            
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        public ActionResult AdjustmentRequestOpenDetail()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        public ActionResult AdjustmentOpenDetail()
        {

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
    }
}