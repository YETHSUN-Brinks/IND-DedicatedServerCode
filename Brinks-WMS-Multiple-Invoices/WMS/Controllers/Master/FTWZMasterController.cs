using ShipmentBAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers.Master
{
    public class FTWZMasterController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        // GET: FTWZ
       
        public JsonResult BindFTWZMasterListDropDown()
        {
            var list = masterModel.GetFTWZMasterList();
            return Json(list.Select(c => new { Guid = c.GUID, Name = c.name }), JsonRequestBehavior.AllowGet);
        }
    }
}