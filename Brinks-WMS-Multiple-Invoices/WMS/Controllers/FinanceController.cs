using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class FinanceController : Controller
    {        
        FinanceDataInfo _financemodel = new FinanceDataInfo();

        // GET: Finance    

        #region REVENUE
        [NoDirectAccessAttribute]
        public ActionResult Revenue()
        {
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            return View();
        }
        public ActionResult RevenueCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }
        [HttpPost]
        public JsonResult GetRevenueDetails(Guid ShipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid ShipmentGuid =  (System.Guid)(ShipmentId);
            var data = _financemodel.GetRevenueDetails(ShipmentGuid);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion REVENUE
        

        #region BATCH
        [NoDirectAccessAttribute]
        public ActionResult Batch()
        {
            return View();
        }
        public ActionResult BatchCreation()
        {           
            return View();
        }
        public ActionResult BatchEdit()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetBatchDetails(string BatchId, [DataSourceRequest] DataSourceRequest request)
        {
            Guid BatchGuid = new Guid();// (System.Guid)(BatchId);
            var data = _financemodel.GetBatchDetails(BatchGuid);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GrdBatchEdit1_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            return Json(_financemodel.getGrdBatchEdit1_Read(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GrdBatchEdit2_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            return Json(_financemodel.getGrdBatchEdit2_Read(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion BATCH


        #region INVOICE
        [NoDirectAccessAttribute]
        public ActionResult Invoice()
        {
            return View();
        }
        public ActionResult InvoiceDetails()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetInvoices( [DataSourceRequest] DataSourceRequest request)
        {            
            var data = _financemodel.GetInvoices();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetInvoiceDetails([DataSourceRequest] DataSourceRequest request)
        {
            var data = _financemodel.GetInvoiceDetails();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion INVOICE


        #region AREXTRACT
        [NoDirectAccessAttribute]
        public ActionResult ARExtract()
        {
            return View();
        }
        #endregion AREXTRACT


        #region ACCOUNTINGPERIOD
        public ActionResult AccountingPeriod()
        {
            return View();
        }
        #endregion ACCOUNTINGPERIOD


        #region RULES
        [NoDirectAccessAttribute]
        public ActionResult Rules()
        {
            ViewBag.NetWeightType = "";
            ViewBag.BarType = "";
            return View();
        }
        public ActionResult RulesCreation()
        {
            ViewBag.NetWeightType = "";
            ViewBag.BarType = "";
            return View();
        }
        public ActionResult GrdRulesCreation_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            return Json(_financemodel.getGrdRulesCreation_Read(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GrdRulesCreationNEW_Read([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            return Json(_financemodel.getGrdRulesCreation_Read(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        
        #endregion RULES
    }
}