using System;
using System.Web.Mvc;
using ShipmentBAL;
using System.Data;
using Kendo.Mvc.UI;
using ShipmentModel;
using System.Collections.Generic;
using Newtonsoft.Json;
using WMS.CustomAuthentication;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class ReleaseManagementController : Controller
    {
        public DataInfo _dataBal;
        DataInfo _DataInfo = new DataInfo();
        // GET: ReleaseManagement
        [NoDirectAccessAttribute]
        public ActionResult ReleaseManagementIndex()
        {
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            var lst = _DataInfo.getServiceType();
            ViewBag.ServiceType = _DataInfo.getServiceType();
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            TempData["statusid"] = ShipmentModel.Enum.ROStatus.Open;
            TempData["Deliverystatusid"] = ShipmentModel.Enum.Dostatusenum.Open; ;
            TempData["VTOpenstatusid"] = ShipmentModel.Enum.VaultTransferStatus.Open;
            return View();

        }

        [HttpGet]
        public DataSet GetTableCount()
        {
            DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();            
            var res = _deliverymodel.GetTableCount();
            return res;
        }
        [HttpPost]
        public ActionResult GetReleaseManagementSearchData(ShipmentModel.ReleaseManagementSearch obj)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(obj.Mawbno))
            {
                obj.Mawbno = "";
            }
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

            var data = _DataInfo.GetReleaseManagementSearchData(obj);
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        public ActionResult ShipmentSearch()
        {
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            return View();
        }

        public ActionResult ROSearch()
        {
            TempData["statusid"] = ShipmentModel.Enum.ROStatus.Open;
            return View();
        }

        public ActionResult DOSearch()
        {
            TempData["Deliverystatusid"] = ShipmentModel.Enum.Dostatusenum.Open; ;
            return View();
        }

        public ActionResult VaultSearch()
        {
            return View();
        }
    }

}