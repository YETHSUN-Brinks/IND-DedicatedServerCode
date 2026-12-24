using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;

namespace WMS.Controllers
{
    public class UserController : Controller
    {
        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        // GET: User
        public ActionResult Index()
        {
            return View();
        }

        #region User Master
        public ActionResult UserMasterView()
        {
            return View("UserMasterView");
        }

        public ActionResult NewUserReq()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }

        public ActionResult ViewUserDetails()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }


        #endregion
    }
}