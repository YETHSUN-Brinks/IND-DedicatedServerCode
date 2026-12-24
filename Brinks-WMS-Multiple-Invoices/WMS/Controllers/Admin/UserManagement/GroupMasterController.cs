using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;

namespace WMS.Controllers.Admin.UserManangement
{
    public class GroupMasterController : Controller
    {
        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        public GroupMasterController()
        {
            _shipmentmodel = new DataInfo();
        }
        // GET: GroupMaster

        #region GroupMaster
        public ActionResult GroupMasterView()
        {
            return View("GroupMasterView");
        }

        public ActionResult GroupMasterIndex()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        #endregion

        #region Group Access

        public ActionResult GroupAccesView()
        {
            return View("GroupAccessView");
        }

        public ActionResult CreateGroupAccessView()
        {
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        #endregion

        #region user creator View
        public ActionResult UserCreatorView()
        {
            return View("UserCreatorView");
        }
        #endregion
    }
}