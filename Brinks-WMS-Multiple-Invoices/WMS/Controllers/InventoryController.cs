using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using WMS.CustomAuthentication;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class InventoryController : Controller
    {
        InventoryDataInfo _data = new InventoryDataInfo();

        // GET: Inventory
        public ActionResult InventorySearch()
        {
            return View();
        }

        public JsonResult GetNEWCommodityGroup()
        {
            var coGroup = _data.GetCommodityGroup();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetNEWCascadCommodityGroup(string commoditygroup_Guid)
        {            
            var coGroup = _data.GetNewCommodityType(commoditygroup_Guid).ToList();
            return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);
            
        }

        public JsonResult GetBranch()
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = _data.GetBranch(BranchId);

            return Json(coGroup.Select(c => new { branchid = c.branchid, branchname = c.branchname }), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult GetInventorySearchData(ShipmentModel.InventorySearch obj, [DataSourceRequest] DataSourceRequest request)
        {
            List<string> res = new List<string>();
            //if (string.IsNullOrEmpty(obj.Mawbno))
            //{
            //    obj.Mawbno = "";
            //}
            if (string.IsNullOrEmpty(obj.Branchid))
            {
                obj.Branchid = SessionParam.User_BranchIDs;
            }
            if (!string.IsNullOrEmpty(obj.TransactionFromDate))
            {
                DateTime dtTransactionFromDate = DateTime.ParseExact(obj.TransactionFromDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                obj.TransactionFromDate = dtTransactionFromDate.ToString("MM'/'dd'/'yyyy");
            }
            if (!string.IsNullOrEmpty(obj.TransactionToDate))
            {
                DateTime dtTransactionToDate = DateTime.ParseExact(obj.TransactionToDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                obj.TransactionToDate = dtTransactionToDate.ToString("MM'/'dd'/'yyyy");
            }

            var data = _data.GetInventorySearchData(obj);
            //for (int i = 0; i < data.Tables.Count; i++)
            //{
            //    res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            //}
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        public ActionResult GetEODSearchData(ShipmentModel.EODSearch obj, [DataSourceRequest] DataSourceRequest request)
        {
            List<string> res = new List<string>();
            //if (string.IsNullOrEmpty(obj.Mawbno))
            //{
            //    obj.Mawbno = "";
            //}
            if (string.IsNullOrEmpty(obj.branchids))
            {
                obj.branchids = SessionParam.User_BranchIDs;
            }
            if (!string.IsNullOrEmpty(obj.eoddate))
            {
                DateTime dtTransactionFromDate = DateTime.ParseExact(obj.eoddate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                obj.eoddate = dtTransactionFromDate.ToString("dd-MM-yyyy");
            }
            ////if (!string.IsNullOrEmpty(obj.eoddate))
            //{
            //    DateTime dtTransactionToDate = DateTime.ParseExact(obj.eoddate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            //    obj.eoddate = dtTransactionToDate.ToString("MM'/'dd'/'yyyy");
            //}

            var data = _data.GetEODSearchData(obj);
            //for (int i = 0; i < data.Tables.Count; i++)
            //{
            //    res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            //}
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        
    }
}