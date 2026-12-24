using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers
{
    public class EODController : Controller
    {

        //TransferDataInfo _transfermodel = new TransferDataInfo();
        //EODDatInfo _eodmodel EODDataInfo();

        // GET: EOD
        public ActionResult Index()
        {
            

            return View();
        }


        public ActionResult EODProcess()
        {

            return View();
        }

        //public JsonResult GetBranch()
        //{
        //    string BranchId = SessionParam.User_BranchIDs;
        //    var coGroup = _eodmodel.GetBranch(BranchId);

        //    return Json(coGroup.Select(c => new { branchid = c.branchid, branchname = c.branchname }), JsonRequestBehavior.AllowGet);
        //}


    }
}