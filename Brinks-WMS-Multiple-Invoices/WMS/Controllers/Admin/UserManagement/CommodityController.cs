using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers.Admin.UserManangement
{
    public class CommodityController : Controller
    {
        // GET: Commodity
        public ActionResult CommodityWeightType()
        {
            return View();
        }

        public ActionResult CommodityWeightTypeAdd()
        {

            return PartialView("_CommodityUOM");
        }

        public ActionResult CommodityWeightTypeOpenDetails()
        {


            return PartialView("_CommodityUOM");
        }
    }
}