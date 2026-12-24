using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using log4net;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using ShipmentModel.Delivery;
using ShipmentModel.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using System.Xml;
using WMS.CustomAuthentication;
namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class DeliveryController : Controller
    {
        private static ILog Log = LogManager.GetLogger("WMSMultipleInvoices");
        public DeliveryDataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();
        DataTable dt = new DataTable();

        // GET: Delivery
        public ActionResult Index()
        {
            return View();
        }
        [NoDirectAccessAttribute]
        public ActionResult ReleaseOrder(string id)
        {
            TempData["statusid"] = ShipmentModel.Enum.ROStatus.Open;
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
            return View();
        }
        //[NoDirectAccessAttribute]
        //public ActionResult TabReleaseOrder()
        //{
        //    TempData["statusid"] = ShipmentModel.Enum.ROStatus.Requested;
        //    var res = GetTableCount();
        //    ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
        //    ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
        //    ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
        //    return View("ReleaseOrder");
        //}
        //Ashish 09-04-2018 code
        //Updated on 17-05-18 for viewbag
        [NoDirectAccessAttribute]
        public ActionResult DeliveryIndex()
        {
            TempData["Deliverystatusid"] = ShipmentModel.Enum.Dostatusenum.Open;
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
            return View();
        }
        //[NoDirectAccessAttribute]
        //public ActionResult TabDeliveryIndex()
        //{
        //    TempData["Deliverystatusid"] = ShipmentModel.Enum.Dostatusenum.Requested;
        //    var res = GetTableCount();
        //    ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
        //    ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
        //    ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
        //    return View("DeliveryIndex");
        //}
        public ActionResult ReleaseOrderNewRequest(string id)
        {
       //     Session["ReleaseOrderGuid"] = Convert.ToString(id);
            ViewBag.response = id;
            return View();
        }
        //public ActionResult ReleaseOrderOpenDetail()
        //{
        //    ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //    return View();
        //}
        public ActionResult ReleaseOrder_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetReleaseOrder().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        private IEnumerable<ReleaseOrder> GetReleaseOrder()
        {
            try
            {
                ReleaseOrderSearch obj = new ReleaseOrderSearch();
                var data = _deliverymodel.getReleaseOrder(obj);
                return data;
            }
            catch (Exception ex) {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        //added by priyanka
        [HttpPost]
        public JsonResult SearchDelOutData(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(Branch))
                {
                    Branch = SessionParam.User_BranchIDs;
                }
                if (DeliveredFromDate != "" && DeliveredFromDate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredFromDate = dt.ToString("MM/dd/yyyy");
                }
                if (DeliveredTodate != "" && DeliveredTodate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredTodate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredTodate = dt.ToString("MM/dd/yyyy");
                }
                var data = _shipmentmodel.GetDeliveryOutData(statusearch, mawbno, Shipper, Consignee, Branch,DeliveredFromDate,DeliveredTodate);
                // var res = JsonConvert.SerializeObject(data);
                //return Json(res, JsonRequestBehavior.AllowGet);
                JsonResult JsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                JsonResult.MaxJsonLength = Int32.MaxValue;
                return JsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

           public JsonResult SearchReleaseOrder(ReleaseOrderSearch obj, [DataSourceRequest] DataSourceRequest request)
{
    try
    {
   //updated on 21052024 for release order
        if (string.IsNullOrEmpty(obj.Mawbno))
        {
            obj.Mawbno = "";
        }
        if (obj.ReleaseFromDate != "" && obj.ReleaseFromDate != null)
        {
            DateTime dt = Convert.ToDateTime(obj.ReleaseFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            obj.ReleaseFromDate = dt.ToString("MM/dd/yyyy");
        }
        if (obj.ReleaseToDate != "" && obj.ReleaseToDate != null)
        {
            DateTime dt = Convert.ToDateTime(obj.ReleaseToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            obj.ReleaseToDate = dt.ToString("MM/dd/yyyy");
        }

        var data = _deliverymodel.getReleaseOrder(obj);
        //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        jsonResult.MaxJsonLength = int.MaxValue;
        return jsonResult;
    }
    catch (Exception ex)
    {
        Log.Error("Error : " + ex.Message);
        return null;
    }
}

        [HttpPost]
        public JsonResult SearchDO_Mwabstatus(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate, [DataSourceRequest] DataSourceRequest request)
        {
            try
            { 
            string branchid = SessionParam.User_BranchIDs;
            if (string.IsNullOrEmpty(mawbno))
            {
                mawbno = "";
            }
                if (DeliveredFromDate != "" && DeliveredFromDate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredFromDate = dt.ToString("MM/dd/yyyy");
                }
                if (DeliveredTodate != "" && DeliveredTodate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredTodate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredTodate = dt.ToString("MM/dd/yyyy");
                }
                var data = _deliverymodel.Get_SearchDeliveryOrderList(statusearch, mawbno, Shipper, Consignee, Branch, DeliveredFromDate, DeliveredTodate);
                //var res = JsonConvert.SerializeObject(data);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public JsonResult ROCancel()
        {
            try
            {
                var dataa = Request.Form["dataa"];
                RelaseOrderCancelData obj = JsonConvert.DeserializeObject<RelaseOrderCancelData>(dataa);
                obj.Cancelheader.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                var data = _deliverymodel.ROCancel(obj.Cancelheader, obj.docs);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult ROapproved(string RO_id)
        {
            try
            { 
            string result = "";
            var data = _deliverymodel.ROapproved(RO_id, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD APPROVED SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Release Order Status is Changes. Please contact admin";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public ActionResult DeliveryCreation(string id)
        {
            ViewBag.response = id;
            if (id == null || id == "")
            {
                TempData["Delivery_ID"] = "";
            }
            else
            {
                TempData["Delivery_ID"] = id;
            }

            return View();
        }
        public ActionResult DeliveryList([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetDeliveryOrderList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        private IEnumerable<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryOrderList()
        {
            try
            {
                var deliverylist = _deliverymodel.GetDeliveryOrderList();
                return deliverylist.ToList();
            
            }
            catch (Exception ex) {
                Log.Error("Error : " + ex.Message);
                return null;
            }
}
        [HttpPost]
        public JsonResult DOcancel(string DO_Guid,string CancelRemarks)
        {
            try
            { 
            string result = "";
            var data = _deliverymodel.DOcancel(DO_Guid, CancelRemarks, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD CANCEL SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Delivery Order Status is Changed. Please contact admin";
            }
            else if (data == "-3")
            {
                result = "BIN TRANSFER IS CREATED. Please contact admin";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult DOapproved(string DO_Guid)
        {
            try
            { 
            string result = "";
            var data = _deliverymodel.DOapproved(DO_Guid, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD Approved SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Delivery Order Status is Changed. Please contact admin";
            }
            else
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        //end  09-04-2018 code

        //rupali 10-04-2018 code
        public ActionResult MyRoSearch_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetRoSearchField().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        //get shipment for release order
        public IEnumerable<ShipmentForReleaseOrder> GetRoSearchField()
        {
            try
            { 
            var branchid = SessionParam.User_BranchIDs;//get from session
            var data = _deliverymodel.getShipmentForReleaseOrder(branchid);
        //    TempData["ReleaseOrder_Guid"] = null;
            return data;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult InsertReleaseOrderHeader(InsertReleaseOrderHeader obj)
        {
            try
            {
            //get this value from session after session created
            //obj.branchid = SessionParam.User_BranchID;
            obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
            obj.isCreatedInternally = false;
            // obj.statusid = ShipmentModel.Enum.ROStatus.SaveAsDraft;
            //DateTime roOrderDate = Convert.ToDateTime(obj.releaseorderdate);
            //DateTime roOnDate = Convert.ToDateTime(obj.releaseondate);
            //obj.selectedreleaseorderdate = roOrderDate.ToString("yyyy-MM-dd HH:mm:ss");
            //obj.selectedreleaseondate = roOnDate.ToString("yyyy-MM-dd HH:mm:ss");
            //obj.releaseorderdate = Convert.ToDateTime(obj.selectedreleaseorderdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //obj.releaseondate = Convert.ToDateTime(obj.selectedreleaseondate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            foreach(InvoiceViewModel item in obj.invoiceList)
            {
                invoiceUdt.Add(new InvoiceUDT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty=item.AvailableQty,
                    shipment_available_weight=item.AvailableWeight,
                    ROQty = Convert.ToString(item.ROQty),
                    ROWeight= Convert.ToString(item.ROWeight),
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            } 

            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);
            
            var data = _deliverymodel.InsertReleaseOrderHeader(obj, invoiceList);
            TempData["ReleaseOrder_Guid"] = data;
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult UpdateReleaseOrderHeader(InsertReleaseOrderHeader obj)
        {
            try
            {
            //get this value from session after session created
            //obj.branchid = SessionParam.User_BranchID;
            obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
            obj.isCreatedInternally = false;
            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            if (obj.invoiceList != null)
            {
                foreach (InvoiceViewModel item in obj.invoiceList)
                {
                    invoiceUdt.Add(new InvoiceUDT
                    {
                        InvoiceId = item.InvoiceId,
                        shipment_available_qty = item.AvailableQty,
                        shipment_available_weight = item.AvailableWeight,
                        ROQty = Convert.ToString(item.ROQty),
                        ROWeight = Convert.ToString(item.ROWeight),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid
                    });
                }
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);
            //obj.statusid = ShipmentModel.Enum.ROStatus.SaveAsDraft;
            //DateTime roOrderDate = Convert.ToDateTime(obj.releaseorderdate);
            //DateTime roOnDate = Convert.ToDateTime(obj.releaseondate);
            //obj.selectedreleaseorderdate = roOrderDate.ToString("yyyy-MM-dd HH:mm:ss");
            //obj.selectedreleaseondate = roOnDate.ToString("yyyy-MM-dd HH:mm:ss");
            var data = _deliverymodel.UpdateReleaseOrderHeader(obj, invoiceList);
            TempData["ReleaseOrder_Guid"] =obj.releaseorder_Guid.ToString();
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        //end rupali 10-04-2018 code

        public JsonResult InsertOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)
        {
            try
            { 
            obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
            obj.isCreatedInternally = false;
            var data = _deliverymodel.InsertOutBoundReleaseOrderHeader(obj);
           //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult UpdateOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)
        {
            try
            { 
            obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);

            obj.isCreatedInternally = false;

            var data = _deliverymodel.UpdateOutBoundReleaseOrderHeader(obj);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;

            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        //Ashish code 10-04-2018
        public ActionResult DeliveryCreationlist([DataSourceRequest] DataSourceRequest request, int ShipmentCategory)
        {
            //return Json(GetDeliveryCreationlist().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            var deliverylist = GetDeliveryCreationlist(ShipmentCategory);

            var jsonResult = Json(deliverylist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            //commented 04032024
            //var jsonResult = Json(GetDeliveryCreationlist().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = int.MaxValue;
            //return jsonResult;
        }
        private IEnumerable<ShipmentModel.Delivery.DoCreation_Viewmodel> GetDeliveryCreationlist(int ShipmentCategory)
        {
            try
            { 
            string delivery_Id = "00000000-0000-0000-0000-000000000000";
            string branchid = SessionParam.User_BranchIDs;
            var deliverylist = _deliverymodel.GetDo_orderCreationList(branchid, delivery_Id,ShipmentCategory);
            return deliverylist.ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetDeliveryType()
        {
            try
            { 
            var typelist = _deliverymodel.GetDeliveryTypeList();
            return Json(typelist.Select(c => new { deliveryType_Guid = c.deliveryType_Guid, DeliveryType = c.DeliveryType }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        //end

        

        #region/* rupali 11--4-2018 code*/
        [HttpPost]
        public JsonResult MyROPackinglist(string shipmentId, string hawbid, string releaseorder_Guid,List<InvoiceViewModel> invoicelist)
        {
            try
            {
            List<string> list = new List<string>();
            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            if (invoicelist != null)
            {
                foreach (InvoiceViewModel item in invoicelist)
                {
                    invoiceUdt.Add(new InvoiceUDT
                    {
                        InvoiceId = item.InvoiceId,
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid
                    });
                }
            }

            DataTable invoice = _shipmentmodel.CreateDataTable(invoiceUdt);
            var res = _deliverymodel.getROPackingListData(shipmentId, hawbid, releaseorder_Guid, invoice);
            for (int i = 0; i < res.Tables.Count; i++)
            {
                list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
            }
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;


            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult PartialCancelROPackinglist(string shipmentId, string hawbid, string releaseorder_Guid,string Cancel_Guid, List<InvoiceViewModel> invoicelist)
        {
            try
            {
                List<string> list = new List<string>();

                List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
                if (invoicelist != null)
                {
                    foreach (InvoiceViewModel item in invoicelist)
                    {
                        invoiceUdt.Add(new InvoiceUDT
                        {
                            InvoiceId = item.InvoiceId,
                            shipmentInvocecommodityid = item.shipmentInvocecommodityid
                        });
                    }
                }
                DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);

                var res = _deliverymodel.getPCROPackingListData(shipmentId, hawbid, releaseorder_Guid, Cancel_Guid, invoiceList);
                for (int i = 0; i < res.Tables.Count; i++)
                {
                    list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
                }
                var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult PartialCancelROInvoicelist(string shipmentId, string hawbid, string releaseorder_Guid, string Cancel_Guid)
        {
            try
            {
                List<string> list = new List<string>();
                var res = _deliverymodel.getPCROInvoiceListData(shipmentId, hawbid, releaseorder_Guid, Cancel_Guid);
                for (int i = 0; i < res.Tables.Count; i++)
                {
                    list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
                }
                var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult MyROPackinglist_Read([DataSourceRequest] DataSourceRequest request, string shipmentId, string hawbid, string releaseorder_Guid, List<InvoiceViewModel> invoiceViewModel)
        {
            return Json(MyROPackinglist(shipmentId, hawbid, releaseorder_Guid, invoiceViewModel), JsonRequestBehavior.AllowGet);
        }
        public JsonResult InsertReleaseOrderPackingList()
        {
            try
            {
            var dataa = Request.Form["data"];
            List<ReleaseOrderPackingList> obj = JsonConvert.DeserializeObject<List<ReleaseOrderPackingList>>(dataa);
            Guid shipmentid_Guid = new Guid(Request.Form["shipmentid_Guid"]);
            Guid hawbid_Guid = new Guid(Request.Form["hawbid_Guid"]);
            Guid releaseorder_Guid = new Guid(Request.Form["releaseorder_Guid"]);
            int userid = Convert.ToInt32(SessionParam.UserID);
            var dt = _shipmentmodel.CreateDataTable(obj);
            var data = _deliverymodel.InsertReleaseOrderPackingList(dt, userid, shipmentid_Guid, hawbid_Guid, releaseorder_Guid);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        [HttpPost]
        public JsonResult Dopackinglist_read(string shipmentid_Guid, string hawbid_Guid, string shipmentcontrollercode, List<ShipmentModel.Delivery.RO_DOChild> ro_guid, string delivery_Id, string bar_type_Guid)
        {
            try
            {
            List<string> list = new List<string>();
            var objromap = _shipmentmodel.CreateDataTable(ro_guid);
            var res = _deliverymodel.Dopackinglist_Shipmet(shipmentid_Guid, hawbid_Guid, shipmentcontrollercode, objromap, delivery_Id, bar_type_Guid);
            if (res != null)
            {
                for (int i = 0; i < res.Tables.Count; i++)
                {
                    list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
                }
            }
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DoRHSpackinglist_read(string shipmentid_Guid, string delivery_Id)
        {
            try
            {
            List<string> list = new List<string>();
            var res = _deliverymodel.DoRHSpackinglist_Shipmet(shipmentid_Guid, delivery_Id);
            list.Add(DataTableToJSONWithJSONNet(res.Tables[0]));
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_DoPackinglist()
        {
            try
            {
            var dopackingData = Request.Form["dopacking"];
            List<Insert_Dopackinglist> dopacking = JsonConvert.DeserializeObject<List<Insert_Dopackinglist>>(dopackingData);

            DataTable dt_dopacking = new DataTable();

            dt_dopacking = _shipmentmodel.CreateDataTable(dopacking);
            var res = _deliverymodel.Insert_DoPackinglist(dt_dopacking);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult UploadROFiles(ReleaseOrderDocument obj, HttpPostedFileBase file1)
        {
            try
            {
            List<ReleaseOrderDocument> lstDocs = new List<ReleaseOrderDocument>();
            string FileName = "";
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
            HttpFileCollectionBase files = Request.Files;
            for (int i = 0; i < files.Count; i++)
            {
                //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";    
                //string filename = Path.GetFileName(Request.Files[i].FileName);    
                HttpPostedFileBase file = files[i];
                string fname;
                // Checking for Internet Explorer    
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    //fname = DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName;
                    fname = file.FileName;
                    FileName = file.FileName;
                }

                string name = fname;
                name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                fname = name;
                FileName = name;

                // string path = Server.MapPath("~/Uploads/");
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                // Get the complete folder path and store the file inside it.    
                fname = Path.Combine(path, fname);
                file.SaveAs(fname);
                obj.path = fname;
                obj.filename = FileName;
                obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                //obj.document_type = (i == 0 ? "RO" : "MISC");
                obj.document_type = dtdoc.Rows[i].Field<string>(0);
                var data = _deliverymodel.uploadRODocument(obj);
                lstDocs.Add(new ReleaseOrderDocument
                {
                    document_type = obj.document_type,
                    filename = obj.filename,
                    remarks = obj.remarks,
                    path=fname
                });
            }
            var res = JsonConvert.SerializeObject(lstDocs);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            //return 0;
        }
        public JsonResult GetReleaseOrderEdit(string RO_Guid)
        {

            try
            {
            List<string> res = new List<string>();
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _deliverymodel.GetRODetailForEDIT(RO_Guid);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDODocuments(string DO_Guid)
        {
            try
            {
            List<string> res = new List<string>();
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _deliverymodel.GetDODocuments(DO_Guid);
            if (obj != null)
            {
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        public FileResult RODownload(string filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];
            string fname = Path.Combine(path, filename);
            byte[] fileBytes = System.IO.File.ReadAllBytes(fname);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
        [HttpPost]
        public JsonResult GetDelivery_ShipmentID(string DO_Guid)
        {
            try
            {
            List<string> list = new List<string>();
            var res = _deliverymodel.GetDelivery_ShipmentID(DO_Guid);
            for (int i = 0; i < res.Tables.Count; i++)
            {
                list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
            }
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public FileResult Do_Download(string Filename)
        {
            try
            { 
            string path = ConfigurationManager.AppSettings["UploadFilePath"];
            return File(new FileStream(path + "\\" + Filename, FileMode.Open), "multipart/form-data", Filename);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult saveReleaseOrderCommonData()
        {
            try
            {
            var dataa = Request.Form["data"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;
            ReleaseOrderCommonData obj = JsonConvert.DeserializeObject<ReleaseOrderCommonData>(dataa);            
                List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            foreach (InvoiceViewModel item in obj.header.invoiceList)
            {
                invoiceUdt.Add(new InvoiceUDT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty = item.AvailableQty,
                    shipment_available_weight = item.AvailableWeight,
                    ROQty = Convert.ToString(item.ROQty),
                    ROWeight = Convert.ToString(item.ROWeight),
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);
            obj.header.CreatedBy = Convert.ToInt16(SessionParam.UserID);
            //obj.header.branchid = SessionParam.User_BranchID;
            var pcklist = _shipmentmodel.CreateDataTable(obj.pckList);
            var data = _deliverymodel.saveReleaseOrderCommonData(obj.header, pcklist, invoiceList, weightdifference, weightdifferenceremark);
            if (data.Count > 0)
            {
                var dataList = data.Select(key => key.Value).ToList();
                TempData["ReleaseOrder_Guid"] = dataList[1];
            }
            var res = JsonConvert.SerializeObject(data);
       
       //     TempData["ReleaseOrder_Guid"] =
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        #region--------DO Common Button-------------
        #endregion
        public JsonResult GetBrinkscustodian(string routeid)
        {
            try
            { 
            //string branchid = SessionParam.User_BranchIDs;
            //var custodian = _deliverymodel.GetBrinksCutodian(branchid);
            //return Json(custodian.Select(c => new { employeeid = c.employeeid, employeename = c.employeename }), JsonRequestBehavior.AllowGet);

            string urlParameters = "?dailyRunId=" + routeid;
            HttpClient client = new HttpClient();
            client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIURL"].ToString() + "eRouting/GetRouteDetailWMS");

            client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

            HttpResponseMessage response = client.GetAsync(urlParameters).Result;
            if (response.IsSuccessStatusCode)
            {
                var dataObjects = response.Content.ReadAsStringAsync().Result;
                List<DeliveryOutModel> businessunits = JsonConvert.DeserializeObject<List<DeliveryOutModel>>(dataObjects);
                client.Dispose();

                return Json(businessunits, JsonRequestBehavior.AllowGet);

                //return Json(dataObjects, JsonRequestBehavior.AllowGet);
            }
            return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetRoutelist(int branchId, string delDate)
        {
            try
            {
                //DateTime dt = DateTime.ParseExact(delDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);

                if (delDate != "Invalid Date")
                {
                    //DateTime dt = DateTime.ParseExact(delDate, @"d/M/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    //delDate = dt.ToString("MM'/'dd'/'yyyy");
                }
                else
                {

                    delDate = DateTime.Now.ToString("MM'/'dd'/'yyyy");
                }
                //string branchid = SessionParam.User_BranchIDs;
                //var route = _deliverymodel.GetRouteList(branchid);
                //return Json(route.Select(c => new { routeid = c.routeid, routeno = c.routeno }), JsonRequestBehavior.AllowGet);
                string urlParameters = "?branchId=" + branchId + "&runDate=" + delDate;
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIURL"].ToString() + "eRouting/GetRouteWMS");

                client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = client.GetAsync(urlParameters).Result;
                if (response.IsSuccessStatusCode)
                {
                    var dataObjects = response.Content.ReadAsStringAsync().Result;
                    List<RouteList> businessunits = JsonConvert.DeserializeObject<List<RouteList>>(dataObjects);
                    client.Dispose();
                    RouteList a = new RouteList()
                    {
                        routeid = "00000000-0000-0000-0000-000000000000",
                        routeno = "0"
                    };
                    businessunits.Add(a);

                    return Json(businessunits.Select(c => new { routeid = c.routeid, routeno = c.routeno }).OrderBy(c => Convert.ToInt32(c.routeno)), JsonRequestBehavior.AllowGet);
                    //return Json(dataObjects, JsonRequestBehavior.AllowGet);
                }
                return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        //    public ActionResult GetCustomerList(string CustomerName, string CountryGuid, string Customer_Group_Guid)
        //    {
        //        //DateTime dt = DateTime.ParseExact(delDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);


        ////        DateTime dt = DateTime.ParseExact(delDate, @"d/M/yyyy",
        ////System.Globalization.CultureInfo.InvariantCulture);
        ////        delDate = dt.ToString("MM'/'dd'/'yyyy");

        //        //string branchid = SessionParam.User_BranchIDs;
        //        //var route = _deliverymodel.GetRouteList(branchid);
        //        //return Json(route.Select(c => new { routeid = c.routeid, routeno = c.routeno }), JsonRequestBehavior.AllowGet);
        //        string urlParameters = "?CustomerName=" + CustomerName + "&CountryGuid=" + CountryGuid + "&Customer_Group_Guid=" + Customer_Group_Guid;
        //        HttpClient client = new HttpClient();
        //        client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["WMSAPIURL"].ToString() + "Shipment/GetCustomerList");

        //        client.DefaultRequestHeaders.Accept.Add(
        //        new MediaTypeWithQualityHeaderValue("application/json"));

        //        HttpResponseMessage response = client.GetAsync(urlParameters).Result;
        //        if (response.IsSuccessStatusCode)
        //        {
        //            var dataObjects = response.Content.ReadAsStringAsync().Result;
        //            List<RouteList> businessunits = JsonConvert.DeserializeObject<List<RouteList>>(dataObjects);
        //            client.Dispose();
        //            RouteList a = new RouteList()
        //            {
        //                routeid = "00000000-0000-0000-0000-000000000000",
        //                routeno = "0"
        //            };
        //            businessunits.Add(a);

        //            return Json(businessunits.Select(c => new { routeid = c.routeid, routeno = c.routeno }).OrderBy(c => Convert.ToInt32(c.routeno)), JsonRequestBehavior.AllowGet);
        //            //return Json(dataObjects, JsonRequestBehavior.AllowGet);
        //        }
        //        return Json("", JsonRequestBehavior.AllowGet);
        //    }

        public ActionResult GetCustomerList(string CustomerName, string CountryGuid, string Customer_Group_Guid)
        {
            try
            { 
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(CountryGuid))
            {
                CountryGuid = "00000000-0000-0000-0000-000000000000";
            }
            if (string.IsNullOrEmpty(Customer_Group_Guid))
            {
                Customer_Group_Guid = "00000000-0000-0000-0000-000000000000";
            }
            var data = _shipmentmodel.GetCustomerList(CustomerName, Guid.Parse(CountryGuid), Guid.Parse(Customer_Group_Guid));
            for (int i = 0; i < data.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult EODProcessMandatory(string branchid,string EODDate)
        {
            try
            {
                int branchidForSP = Int32.Parse(branchid);
                //int branchidForSP = 14;
                var data = _deliverymodel.EODProcessMandatory(branchidForSP, EODDate);
                
                var res = JsonConvert.SerializeObject(data);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult InsertDelivery_Order(ShipmentModel.Delivery.DoInsert_Viewmodel delivery_order)
        {
            try
            {
            ShipmentModel.Delivery.DoInsert_Viewmodel objdo = new ShipmentModel.Delivery.DoInsert_Viewmodel();
            List<ShipmentModel.Delivery.TBL_RODOMapping> objromap = new List<ShipmentModel.Delivery.TBL_RODOMapping>();
            List<ShipmentModel.Delivery.TBL_RODOMapping> roDoMapList = new List<ShipmentModel.Delivery.TBL_RODOMapping>();
            List<ShipmentModel.Delivery.TBL_RODOMapping> forUniquInvoice = new List<ShipmentModel.Delivery.TBL_RODOMapping>();
            List<ShipmentModel.Delivery.InvoiceViewModelForDO> InvoiceForDO = new List<InvoiceViewModelForDO>();
            List<InvoiceUDTForDO> invoiceUDT = new List<InvoiceUDTForDO>();
            var rodolist = delivery_order.Typerodo;
            var uniqueInvList = delivery_order.uniqueInvoiceList;
            DataTable dt = new DataTable();
            DataTable invoices = new DataTable();
            DataTable Uniqueinvoices = new DataTable();
            var dorolist = dt;
            if (rodolist != null && rodolist.Count != 0)
            {
                foreach (var item in rodolist)
                {
                    objromap.Add(new TBL_RODOMapping()
                    {
                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        hawbid_Guid = (System.Guid)(item.hawbid_Guid),
                        RO_Guid = (System.Guid)(item.RO_Guid),
                        DO_Guid = (System.Guid)(item.DO_Guid),
                        RO_Avbl_Qty = item.RO_Avbl_Qty,
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = item.RO_Selected_Qty,
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),
                        //shipmentInvoiceid=(System.Guid)(item.InvoiceId),
                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        delivaryorderid = item.delivaryorderid,
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight
                  });
                }
                dt = _shipmentmodel.CreateDataTable(objromap);
            }
            DataTable dtROList = new DataTable();
            var query = from e in rodolist

                        group e by new { e.RO_Guid } into eg
                        select new
                        {
                            shipmentid_Guid = eg.Select(r => r.shipmentid_Guid).FirstOrDefault(),
                            hawbid_Guid = eg.Select(r => r.hawbid_Guid).FirstOrDefault(),
                            RO_Guid = eg.Key.RO_Guid,
                            DO_Guid = eg.Select(r => r.DO_Guid).FirstOrDefault(),
                            RO_Avbl_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Avbl_Qty != null ? rl.RO_Avbl_Qty.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Qty).FirstOrDefault(),
                            RO_Avbl_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Avbl_Weight != null ? rl.RO_Avbl_Weight.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Weight).FirstOrDefault(),
                            RO_Selected_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Selected_Qty != null ? rl.RO_Selected_Qty.ToString() : "0")),//eg.Select(r => r.RO_Selected_Qty).FirstOrDefault(),
                            RO_Selected_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Selected_Weight != null ? rl.RO_Selected_Weight.ToString() : "0")),


                            ChildFlag = eg.Select(r => r.ChildFlag).FirstOrDefault(),
                            InvoiceId = eg.Select(r => r.InvoiceId).FirstOrDefault(),

                            shipmentInvocecommodityid = eg.Select(r => r.shipmentInvocecommodityid).FirstOrDefault(),
                            delivaryorderid = eg.Select(r => r.delivaryorderid).FirstOrDefault(),
                            selectedQtyForDO = eg.Sum(rl => Convert.ToInt32(rl.selectedQtyForDO != null ? rl.selectedQtyForDO.ToString() : "0")),
                            selectedWeightForDO = eg.Sum(rl => Convert.ToDecimal(rl.selectedWeightForDO != null ? rl.selectedWeightForDO.ToString() : "0")),

                            AvailableQty = eg.Select(r => r.RO_Avbl_Qty.ToString()).FirstOrDefault(),//item.AvailableQty,
                            AvailableWeight = eg.Select(r => r.RO_Avbl_Weight.ToString()).FirstOrDefault()//item.AvailableWeight


                            // selectedQtyForDO = eg.Select(r => r.RO_Selected_Qty.ToString()),
                            //selectedWeightForDO = item.RO_Selected_Weight.ToString(),


                            //eg.Select(r => r.shipmentid_Guid)

                        };



            if (query != null)
            {
                foreach (var item in query.ToList())
                {
                    roDoMapList.Add(new TBL_RODOMapping()
                    {

                        shipmentid_Guid = new Guid(item.shipmentid_Guid.ToString()),
                        hawbid_Guid = new Guid(item.hawbid_Guid.ToString()),
                        RO_Guid = new Guid(item.RO_Guid.ToString()),
                        DO_Guid = new Guid(item.DO_Guid.ToString()),
                        RO_Avbl_Qty = Convert.ToInt32(item.RO_Avbl_Qty),
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = Convert.ToInt32(item.RO_Selected_Qty),
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),
                        //shipmentInvoiceid=(System.Guid)(item.InvoiceId),
                        InvoiceId = new Guid(item.InvoiceId.ToString()),
                        shipmentInvocecommodityid = new Guid(item.shipmentInvocecommodityid.ToString()),
                        delivaryorderid = new Guid(item.delivaryorderid.ToString()),
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight


                    });
                }
                dtROList = _shipmentmodel.CreateDataTable(roDoMapList);
            }



            if (uniqueInvList != null && uniqueInvList.Count != 0)
            {
                foreach (var item in uniqueInvList)
                {
                    invoiceUDT.Add(new InvoiceUDTForDO()
                    {
                        
                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        available_qty = item.available_qty,
                        available_weight = item.available_weight,
                        DOQty = item.DOQty,
                        DOWeight = item.DOWeight



                    });
                }
                Uniqueinvoices = _shipmentmodel.CreateDataTable(invoiceUDT);
            }




            if (delivery_order.shipmentid_Guid != null)
            {
                objdo.shipmentid_Guid = (System.Guid)(delivery_order.shipmentid_Guid);
            }
            else
            {
                objdo.shipmentid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (delivery_order.hawbid_Guid != null)
            {
                objdo.hawbid_Guid = (System.Guid)(delivery_order.hawbid_Guid);
            }
            else
            {
                objdo.hawbid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (delivery_order.authorizedperson_Guid != null)
            {
                objdo.authorizedperson_Guid = (System.Guid)(delivery_order.authorizedperson_Guid);
            }
            else
            {
                objdo.authorizedperson_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
                //Start: IsInterCityDelivery: May2023 - AnithaByval
                objdo.isInterCityDelivery = delivery_order.isInterCityDelivery;
                if (delivery_order.InterCityDelivery_CityID != null)
                {
                    objdo.InterCityDelivery_CityID = (System.Guid)(delivery_order.InterCityDelivery_CityID);
                }
                else
                {
                    objdo.InterCityDelivery_CityID = new Guid("00000000-0000-0000-0000-000000000000");
                }
                //end
                // objdo.authorizedperson_Guid = new Guid("5DA63E49-DB95-46D5-A122-D44D2C1E9567");
                objdo.ShipmentControllerCode = delivery_order.ShipmentControllerCode;
            objdo.brinkscustodian1id = delivery_order.brinkscustodian1id;
            objdo.deliveryorderqty = delivery_order.deliveryorderqty;
            objdo.deliveryorderweight = delivery_order.deliveryorderweight;
            if (delivery_order.deliveryto_Guid != null)
            {
                objdo.deliveryto_Guid = (System.Guid)(delivery_order.deliveryto_Guid);
            }
            else
            {
                objdo.deliveryto_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.deliverytype_Guid != null)
            {
                objdo.deliverytype_Guid = (System.Guid)(delivery_order.deliverytype_Guid);
            }
            else
            {
                objdo.deliverytype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            objdo.doreferenceno = delivery_order.doreferenceno;
            objdo.remarks = delivery_order.remarks;
            objdo.routeid = delivery_order.routeid;
                objdo.HSNNo = delivery_order.HSNNo;
                objdo.InvoiceValue = delivery_order.InvoiceValue;
                objdo.ExportShipment = delivery_order.ExportShipment;
                objdo.CountryName = delivery_order.CountryName;
                objdo.Bankrefno = delivery_order.Bankrefno;
                objdo._deliverydate = delivery_order._deliverydate;
            //objdo.statusid = delivery_order.statusid;
            //DateTime deliverydatess = Convert.ToDateTime(delivery_order.deliverydate);
            //objdo._deliverydate = deliverydatess.ToString("yyyy-MM-dd HH:mm:ss");
            objdo.CreatedBy = Convert.ToInt32(SessionParam.UserID);
            objdo.statusid = Dostatusenum.SaveASDraft;
            objdo.mawbno = delivery_order.mawbno;
            objdo.branchid = Convert.ToInt32(delivery_order.branchid);
                //added by priyanka 25082023
                objdo.deliverydateEmail = delivery_order.deliverydateEmail;
                objdo.deliverytime = delivery_order.deliverytime;
                objdo.refereanceno = delivery_order.refereanceno;
                //Newly added sagar
                //objdo.InvoiceId = delivery_order.InvoiceId;
                //objdo.shipmentInvocecommodityid = delivery_order.shipmentInvocecommodityid;

                //end sagar

                if (dt.Rows.Count == 0)
            {
                var res = _deliverymodel.Insert_DeliveryOrder(objdo, null, null,null);
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var res = _deliverymodel.Insert_DeliveryOrder(objdo, dt, Uniqueinvoices, dtROList);
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult UpdateDelivery_Order(ShipmentModel.Delivery.DoInsert_Viewmodel delivery_order, string did)
        {
            try
            {
            ShipmentModel.Delivery.DoInsert_Viewmodel objdo = new ShipmentModel.Delivery.DoInsert_Viewmodel();
            // Guid trguid = new Guid(did);
            List<ShipmentModel.Delivery.TBL_RODOMapping> objromap = new List<ShipmentModel.Delivery.TBL_RODOMapping>();

            List<ShipmentModel.Delivery.TBL_RODOMapping> roDoMapList = new List<ShipmentModel.Delivery.TBL_RODOMapping>();

            List<InvoiceUDTForDO> invoiceUDT = new List<InvoiceUDTForDO>();



            var rodolist = delivery_order.Typerodo;
            var uniqueInvList = delivery_order.uniqueInvoiceList;
            DataTable Uniqueinvoices = new DataTable();
            DataTable dt = new DataTable();
            //var dorolist = dt;
            if (rodolist != null && rodolist.Count != 0)
            {
                foreach (var item in rodolist)
                {
                    objromap.Add(new TBL_RODOMapping()
                    {
                        //shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        //hawbid_Guid = (System.Guid)(item.hawbid_Guid),
                        //RO_Guid = (System.Guid)(item.RO_Guid),
                        //DO_Guid = (System.Guid)(item.DO_Guid),
                        //RO_Avbl_Qty = item.RO_Avbl_Qty,
                        //RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        //RO_Selected_Qty = item.RO_Selected_Qty,
                        //RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        //ChildFlag = Convert.ToInt32(item.ChildFlag),
                        ////shipmentInvoiceid= (System.Guid)(item.InvoiceId),
                        //shipmentInvocecommodityid = (System.Guid)(item.shipmentInvocecommodityid)

                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        hawbid_Guid = (System.Guid)(item.hawbid_Guid),
                        RO_Guid = (System.Guid)(item.RO_Guid),
                        DO_Guid = (System.Guid)(item.DO_Guid),
                        RO_Avbl_Qty = item.RO_Avbl_Qty,
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = item.RO_Selected_Qty,
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),
                        //shipmentInvoiceid=(System.Guid)(item.InvoiceId),
                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        delivaryorderid = item.delivaryorderid,
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight


                    });
                }
                dt = _shipmentmodel.CreateDataTable(objromap);
            }

            DataTable dtROList = new DataTable();




            var query = from e in rodolist

                        group e by new { e.RO_Guid } into eg
                        select new
                        {
                            shipmentid_Guid = eg.Select(r => r.shipmentid_Guid).FirstOrDefault(),
                            hawbid_Guid = eg.Select(r => r.hawbid_Guid).FirstOrDefault(),
                            RO_Guid = eg.Key.RO_Guid,
                            DO_Guid = eg.Select(r => r.DO_Guid).FirstOrDefault(),
                            RO_Avbl_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Avbl_Qty != null ? rl.RO_Avbl_Qty.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Qty).FirstOrDefault(),
                            RO_Avbl_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Avbl_Weight != null ? rl.RO_Avbl_Weight.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Weight).FirstOrDefault(),
                            RO_Selected_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Selected_Qty != null ? rl.RO_Selected_Qty.ToString() : "0")),//eg.Select(r => r.RO_Selected_Qty).FirstOrDefault(),
                            RO_Selected_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Selected_Weight != null ? rl.RO_Selected_Weight.ToString() : "0")),


                            ChildFlag = eg.Select(r => r.ChildFlag).FirstOrDefault(),
                            InvoiceId = eg.Select(r => r.InvoiceId).FirstOrDefault(),

                            shipmentInvocecommodityid = eg.Select(r => r.shipmentInvocecommodityid).FirstOrDefault(),
                            delivaryorderid = eg.Select(r => r.delivaryorderid).FirstOrDefault(),
                            selectedQtyForDO = eg.Sum(rl => Convert.ToInt32(rl.selectedQtyForDO != null ? rl.selectedQtyForDO.ToString() : "0")),
                            selectedWeightForDO = eg.Sum(rl => Convert.ToDecimal(rl.selectedWeightForDO != null ? rl.selectedWeightForDO.ToString() : "0")),

                            AvailableQty = eg.Select(r => r.RO_Avbl_Qty.ToString()).FirstOrDefault(),//item.AvailableQty,
                            AvailableWeight = eg.Select(r => r.RO_Avbl_Weight.ToString()).FirstOrDefault()//item.AvailableWeight


                            // selectedQtyForDO = eg.Select(r => r.RO_Selected_Qty.ToString()),
                            //selectedWeightForDO = item.RO_Selected_Weight.ToString(),


                            //eg.Select(r => r.shipmentid_Guid)

                        };



            if (query != null)
            {
                foreach (var item in query.ToList())
                {
                    roDoMapList.Add(new TBL_RODOMapping()
                    {

                        shipmentid_Guid = new Guid(item.shipmentid_Guid.ToString()),
                        hawbid_Guid = new Guid(item.hawbid_Guid.ToString()),
                        RO_Guid = new Guid(item.RO_Guid.ToString()),
                        DO_Guid = new Guid(item.DO_Guid.ToString()),
                        RO_Avbl_Qty = Convert.ToInt32(item.RO_Avbl_Qty),
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = Convert.ToInt32(item.RO_Selected_Qty),
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),
                        //shipmentInvoiceid=(System.Guid)(item.InvoiceId),
                        InvoiceId = new Guid(item.InvoiceId.ToString()),
                        shipmentInvocecommodityid = new Guid(item.shipmentInvocecommodityid.ToString()),
                        delivaryorderid = new Guid(item.delivaryorderid.ToString()),
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight


                    });
                }
                dtROList = _shipmentmodel.CreateDataTable(roDoMapList);
            }




            //dtROList = dt.AsEnumerable().

            //   GroupBy(r => r["ro_guid"])
            //       .Select(g =>
            //       {
            //           var row = dt.NewRow();

            //           row["ro_guid"] = g.Key;

            //           row["selectedQtyForDO"] = g.Sum(r => Convert.ToInt32(r["selectedQtyForDO"].ToString()));
            //           row["selectedWeightForDO"] = g.Sum(r => Convert.ToDouble(r["selectedWeightForDO"].ToString()));
            //           row["1"] = g.Sum(r => Convert.ToDouble(r["selectedWeightForDO"].ToString()));



            //           return row;
            //       }).CopyToDataTable();


            //for (int rlist = 0; rlist < dtROList.Rows.Count; rlist++)
            //{
            //    // dtROList.Rows[rlist][""] =
            //}







            if (uniqueInvList != null && uniqueInvList.Count != 0)
            {
                foreach (var item in uniqueInvList)
                {
                    invoiceUDT.Add(new InvoiceUDTForDO()
                    {

                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        available_qty = item.available_qty,
                        available_weight = item.available_weight,
                        DOQty = item.DOQty,
                        DOWeight = item.DOWeight



                    });
                }
                Uniqueinvoices = _shipmentmodel.CreateDataTable(invoiceUDT);
            }
            if (delivery_order.deliveryorder_guid != null)
            {
                objdo.deliveryorder_guid = (System.Guid)(delivery_order.deliveryorder_guid);
            }
            else
            {
                objdo.shipmentid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.shipmentid_Guid != null)
            {
                objdo.shipmentid_Guid = (System.Guid)(delivery_order.shipmentid_Guid);
            }
            else
            {
                objdo.shipmentid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (delivery_order.hawbid_Guid != null)
            {
                objdo.hawbid_Guid = (System.Guid)(delivery_order.hawbid_Guid);
            }
            else
            {
                objdo.hawbid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            if (delivery_order.authorizedperson_Guid != null)
            {
                objdo.authorizedperson_Guid = (System.Guid)(delivery_order.authorizedperson_Guid);
            }
            else
            {
                objdo.authorizedperson_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
                //objdo.authorizedperson_Guid = new Guid("5DA63E49-DB95-46D5-A122-D44D2C1E9567");
                //Start: IsInterCityDelivery: May2023 - AnithaByval
                objdo.isInterCityDelivery = delivery_order.isInterCityDelivery;
                if (delivery_order.InterCityDelivery_CityID != null)
                {
                    objdo.InterCityDelivery_CityID = (System.Guid)(delivery_order.InterCityDelivery_CityID);
                }
                else
                {
                    objdo.InterCityDelivery_CityID = new Guid("00000000-0000-0000-0000-000000000000");
                }
                //end
                objdo.ShipmentControllerCode = delivery_order.ShipmentControllerCode;
            objdo.brinkscustodian1id = delivery_order.brinkscustodian1id;
            objdo.deliveryorderqty = delivery_order.deliveryorderqty;
            objdo.deliveryorderweight = delivery_order.deliveryorderweight;
            if (delivery_order.deliveryto_Guid != null)
            {
                objdo.deliveryto_Guid = (System.Guid)(delivery_order.deliveryto_Guid);
            }
            else
            {
                objdo.deliveryto_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.deliverytype_Guid != null)
            {
                objdo.deliverytype_Guid = (System.Guid)(delivery_order.deliverytype_Guid);
            }
            else
            {
                objdo.deliverytype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            objdo.doreferenceno = delivery_order.doreferenceno;
            objdo.remarks = delivery_order.remarks;
                objdo.ExportShipment = delivery_order.ExportShipment;
                objdo.CountryName = delivery_order.CountryName;

                objdo.InvoiceValue = delivery_order.InvoiceValue;
                objdo.HSNNo = delivery_order.HSNNo;
                objdo.Bankrefno = delivery_order.Bankrefno;

                objdo.routeid = delivery_order.routeid;
            objdo._deliverydate = delivery_order._deliverydate;
            //objdo.statusid = delivery_order.statusid;
            //DateTime deliverydatess = Convert.ToDateTime(delivery_order.deliverydate);
            //objdo._deliverydate = deliverydatess.ToString("yyyy-MM-dd HH:mm:ss");
            objdo.CreatedBy = Convert.ToInt32(SessionParam.UserID);
            objdo.statusid = Dostatusenum.SaveASDraft;
            objdo.mawbno = delivery_order.mawbno;
            objdo.branchid = Convert.ToInt32(delivery_order.branchid);
            objdo.deliveryorder_guid = new Guid(did);
            if (dt.Rows.Count == 0)
            {
                var res = _deliverymodel.Update_DeliveryOrder(objdo, null,null,null);
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var res = _deliverymodel.Update_DeliveryOrder(objdo, dt, Uniqueinvoices, dtROList);
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }


            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Do_Upload(DO_DocumentUpload obj)
        {
            try
            {
            ShipmentModel.Delivery.DO_DocumentUpload filelist = new DO_DocumentUpload();
            List<ShipmentModel.Delivery.DO_DocumentUpload> flist = new List<ShipmentModel.Delivery.DO_DocumentUpload>();
            string FileName = "";
            string fileextension = "";
            string fname;
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
            if (Request.Files != null)
            {

                HttpFileCollectionBase files = Request.Files;
                for (int i = 0; i < files.Count; i++)
                {
                    //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";    
                    //string filename = Path.GetFileName(Request.Files[i].FileName);    
                    HttpPostedFileBase file = files[i];

                    // Checking for Internet Explorer    
                    if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                    {
                        string[] testfiles = file.FileName.Split(new char[] { '\\' });
                        fname = testfiles[testfiles.Length - 1];
                    }
                    else
                    {
                        fileextension = file.FileName;
                        //fname = DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName;
                        fname = file.FileName;
                        FileName = file.FileName;
                    }
                    string name = fname;
                    name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                    fname = name;
                    FileName = name;
                    //string path = Server.MapPath("~/App_Data/");
                    string path = ConfigurationManager.AppSettings["UploadFilePath"];
                    // Get the complete folder path and store the file inside it.    
                    fname = Path.Combine(path, fname);
                    filelist.filename = FileName;
                    filelist.path = fname;
                    if (!string.IsNullOrEmpty(obj.remarks))
                    {
                        filelist.remarks = obj.remarks;
                    }
                    else
                    {
                        filelist.remarks = "";
                    }
                    //if (i == 0)
                    //{
                    //    filelist.document_type = "DELIVERY ORDER";
                    //}
                    //else
                    //{
                    //    filelist.document_type = "MISC";
                    //}
                    filelist.document_type = dtdoc.Rows[i].Field<string>(0);
                    filelist.DeliveryOrder_Guid = (System.Guid)(obj.DeliveryOrder_Guid);
                    filelist.Userid = Convert.ToInt32(SessionParam.UserID);
                    var res = _deliverymodel.Insert_DoUpload(filelist);
                    file.SaveAs(fname);
                    flist.Add(new DO_DocumentUpload
                    {
                        document_type = filelist.document_type,
                        filename = filelist.filename,
                        remarks = filelist.remarks
                    });
                }
            }
            var ress = JsonConvert.SerializeObject(flist);
            //return Json(ress, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            //return 0;
        }
        public JsonResult GetAuthorization_DeliveryCustomer(string deliveryGuid)
        {
            try
            { 
            if (!string.IsNullOrEmpty(deliveryGuid))
            {
                var res = _deliverymodel.GetAuthorization_DeliveryCustomer(deliveryGuid);
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var coGroup = _deliverymodel.GetAuthorizelist();
                return Json(coGroup.Select(c => new { Guid = c.authorizperson_Guid, name = c.personname }), JsonRequestBehavior.AllowGet);
            }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        #region--------DO Common Button-------------
        [HttpPost]
         public JsonResult InsertUpdateCommon_DeliveryData()
       // public JsonResult InsertUpdateCommon_DeliveryData(ShipmentModel.Delivery.DoInsert_Viewmodel delivery_order, List<Insert_Dopackinglist> dopacking, string delivery_ID)
        {
            try
            {
            var dopackingData = Request.Form["dopacking"];
            List<Insert_Dopackinglist> dopacking = JsonConvert.DeserializeObject<List<Insert_Dopackinglist>>(dopackingData);
            var delivery_orderData = Request.Form["delivery_order"];
            DoInsert_Viewmodel delivery_order = JsonConvert.DeserializeObject<DoInsert_Viewmodel>(delivery_orderData);
            string delivery_ID = Request.Form["delivery_ID"];
            var weightdifference1 = Request.Form["weightdifference"];
            weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
            decimal weightdifference = Convert.ToDecimal(weightdifference1);
            var weightdifferenceremark = Request.Form["weightdifferenceremark"];
            weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

            ShipmentModel.Delivery.DoInsert_Viewmodel objdo = new ShipmentModel.Delivery.DoInsert_Viewmodel();
            List<ShipmentModel.Delivery.TBL_RODOMapping> objromap = new List<ShipmentModel.Delivery.TBL_RODOMapping>();
            List<ShipmentModel.Delivery.TBL_RODOMapping> roDoMapList = new List<ShipmentModel.Delivery.TBL_RODOMapping>();

            List<InvoiceUDTForDO> invoiceUDT = new List<InvoiceUDTForDO>();

            var rodolist = delivery_order.Typerodo;
            var uniqueInvList = delivery_order.uniqueInvoiceList;
           
            DataTable dt = new DataTable();
            DataTable Uniqueinvoices = new DataTable();
            // var dorolist = dt;
            if (rodolist != null && rodolist.Count!=0)
            {
                foreach (var item in rodolist)
                {
                    objromap.Add(new TBL_RODOMapping()
                    {
                        //shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        //hawbid_Guid = (System.Guid)(item.hawbid_Guid),
                        //RO_Guid = (System.Guid)(item.RO_Guid),
                        //DO_Guid = (System.Guid)(item.DO_Guid),
                        //RO_Avbl_Qty = item.RO_Avbl_Qty,
                        //RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        //RO_Selected_Qty = item.RO_Selected_Qty,
                        //RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        //ChildFlag = Convert.ToInt32(item.ChildFlag)
                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        hawbid_Guid = (System.Guid)(item.hawbid_Guid),
                        RO_Guid = (System.Guid)(item.RO_Guid),
                        DO_Guid = (System.Guid)(item.DO_Guid),
                        RO_Avbl_Qty = item.RO_Avbl_Qty,
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = item.RO_Selected_Qty,
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),

                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        delivaryorderid = item.delivaryorderid,
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight
                    });
                }
                dt = _shipmentmodel.CreateDataTable(objromap);
            }


            DataTable dtROList = new DataTable();

            var query = from e in rodolist

                        group e by new { e.RO_Guid } into eg
                        select new
                        {
                            shipmentid_Guid = eg.Select(r => r.shipmentid_Guid).FirstOrDefault(),
                            hawbid_Guid = eg.Select(r => r.hawbid_Guid).FirstOrDefault(),
                            RO_Guid = eg.Key.RO_Guid,
                            DO_Guid = eg.Select(r => r.DO_Guid).FirstOrDefault(),
                            RO_Avbl_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Avbl_Qty != null ? rl.RO_Avbl_Qty.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Qty).FirstOrDefault(),
                            RO_Avbl_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Avbl_Weight != null ? rl.RO_Avbl_Weight.ToString() : "0")),//eg.Select(r => r.RO_Avbl_Weight).FirstOrDefault(),
                            RO_Selected_Qty = eg.Sum(rl => Convert.ToInt32(rl.RO_Selected_Qty != null ? rl.RO_Selected_Qty.ToString() : "0")),//eg.Select(r => r.RO_Selected_Qty).FirstOrDefault(),
                            RO_Selected_Weight = eg.Sum(rl => Convert.ToDecimal(rl.RO_Selected_Weight != null ? rl.RO_Selected_Weight.ToString() : "0")),


                            ChildFlag = eg.Select(r => r.ChildFlag).FirstOrDefault(),
                            InvoiceId = eg.Select(r => r.InvoiceId).FirstOrDefault(),

                            shipmentInvocecommodityid = eg.Select(r => r.shipmentInvocecommodityid).FirstOrDefault(),
                            delivaryorderid = eg.Select(r => r.delivaryorderid).FirstOrDefault(),
                            selectedQtyForDO = eg.Sum(rl => Convert.ToInt32(rl.selectedQtyForDO != null ? rl.selectedQtyForDO.ToString() : "0")),
                            selectedWeightForDO = eg.Sum(rl => Convert.ToDecimal(rl.selectedWeightForDO != null ? rl.selectedWeightForDO.ToString() : "0")),

                            AvailableQty = eg.Select(r => r.RO_Avbl_Qty.ToString()).FirstOrDefault(),//item.AvailableQty,
                            AvailableWeight = eg.Select(r => r.RO_Avbl_Weight.ToString()).FirstOrDefault()//item.AvailableWeight


                            // selectedQtyForDO = eg.Select(r => r.RO_Selected_Qty.ToString()),
                            //selectedWeightForDO = item.RO_Selected_Weight.ToString(),


                            //eg.Select(r => r.shipmentid_Guid)

                        };



            if (query != null)
            {
                foreach (var item in query.ToList())
                {
                    roDoMapList.Add(new TBL_RODOMapping()
                    {

                        shipmentid_Guid = new Guid(item.shipmentid_Guid.ToString()),
                        hawbid_Guid = new Guid(item.hawbid_Guid.ToString()),
                        RO_Guid = new Guid(item.RO_Guid.ToString()),
                        DO_Guid = new Guid(item.DO_Guid.ToString()),
                        RO_Avbl_Qty = Convert.ToInt32(item.RO_Avbl_Qty),
                        RO_Avbl_Weight = Convert.ToDecimal(item.RO_Avbl_Weight),
                        RO_Selected_Qty = Convert.ToInt32(item.RO_Selected_Qty),
                        RO_Selected_Weight = Convert.ToDecimal(item.RO_Selected_Weight),
                        ChildFlag = Convert.ToInt32(item.ChildFlag),
                        //shipmentInvoiceid=(System.Guid)(item.InvoiceId),
                        InvoiceId = new Guid(item.InvoiceId.ToString()),
                        shipmentInvocecommodityid = new Guid(item.shipmentInvocecommodityid.ToString()),
                        delivaryorderid = new Guid(item.delivaryorderid.ToString()),
                        selectedQtyForDO = item.RO_Selected_Qty.ToString(),
                        selectedWeightForDO = item.RO_Selected_Weight.ToString(),
                        AvailableQty = item.RO_Avbl_Qty.ToString(),//item.AvailableQty,
                        AvailableWeight = item.RO_Avbl_Weight.ToString()//item.AvailableWeight


                    });
                }
                dtROList = _shipmentmodel.CreateDataTable(roDoMapList);
            }



            if (uniqueInvList != null && uniqueInvList.Count != 0)
            {
                foreach (var item in uniqueInvList)
                {
                    invoiceUDT.Add(new InvoiceUDTForDO()
                    {

                        InvoiceId = (System.Guid)(item.InvoiceId),
                        shipmentid_Guid = (System.Guid)(item.shipmentid_Guid),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid,
                        available_qty = item.available_qty,
                        available_weight = item.available_weight,
                        DOQty = item.DOQty,
                        DOWeight = item.DOWeight



                    });
                }
                Uniqueinvoices = _shipmentmodel.CreateDataTable(invoiceUDT);
            }

            DataTable dt_dopacking = new DataTable();

            dt_dopacking = _shipmentmodel.CreateDataTable(dopacking);

           

            if (delivery_order.deliverytype_Guid != null)
            {
                objdo.deliverytype_Guid = (System.Guid)(delivery_order.deliverytype_Guid);
            }
            else
            {
                objdo.deliverytype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.shipmentid_Guid != null)
            {
                objdo.shipmentid_Guid = (System.Guid)(delivery_order.shipmentid_Guid);
            }
            else
            {
                objdo.shipmentid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.hawbid_Guid != null)
            {
                objdo.hawbid_Guid = (System.Guid)(delivery_order.hawbid_Guid);
            }
            else
            {
                objdo.hawbid_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.deliveryorder_guid != null)
            {
                objdo.deliveryorder_guid = (System.Guid)(delivery_order.deliveryorder_guid);
            }
            else
            {
                objdo.deliveryorder_guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (delivery_order.authorizedperson_Guid != null)
            {
                objdo.authorizedperson_Guid = (System.Guid)(delivery_order.authorizedperson_Guid);
            }
            else
            {
                objdo.authorizedperson_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
                //Start: IsInterCityDelivery: May2023 - AnithaByval
                objdo.isInterCityDelivery = delivery_order.isInterCityDelivery;
                if (delivery_order.InterCityDelivery_CityID != null)
                {
                    objdo.InterCityDelivery_CityID = (System.Guid)(delivery_order.InterCityDelivery_CityID);
                }
                else
                {
                    objdo.InterCityDelivery_CityID = new Guid("00000000-0000-0000-0000-000000000000");
                }
                //end
                objdo.brinkscustodian1id = delivery_order.brinkscustodian1id;
            objdo.deliveryorderqty = delivery_order.deliveryorderqty;
            objdo.deliveryorderweight = delivery_order.deliveryorderweight;
            if (delivery_order.deliveryto_Guid != null)
            {
                objdo.deliveryto_Guid = (System.Guid)(delivery_order.deliveryto_Guid);
            }
            else
            {
                objdo.deliveryto_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            if (!string.IsNullOrEmpty(delivery_ID))
            {
                objdo.deliveryorder_guid_edit = new Guid(delivery_ID);
            }
            else
            {
                objdo.deliveryorder_guid_edit = new Guid("00000000-0000-0000-0000-000000000000");
            }
            objdo.ShipmentControllerCode = delivery_order.ShipmentControllerCode;
            objdo.doreferenceno = delivery_order.doreferenceno;
            objdo.remarks = delivery_order.remarks;
           objdo.ExportShipment = delivery_order.ExportShipment;
                objdo.InvoiceValue = delivery_order.InvoiceValue;
                objdo.HSNNo = delivery_order.HSNNo;
                objdo.Bankrefno = delivery_order.Bankrefno;
                objdo.CountryName = delivery_order.CountryName;
                objdo.routeid = delivery_order.routeid;
            objdo._deliverydate = delivery_order._deliverydate;
            objdo.CreatedBy = Convert.ToInt32(SessionParam.UserID);
            objdo.ApprovedBy = delivery_order.ApprovedBy;
            objdo.statusid = delivery_order.statusid;
            objdo.mawbno = delivery_order.mawbno;
            objdo.branchid = Convert.ToInt32(delivery_order.branchid);
                //added by priyanka 25082023
                objdo.deliverydateEmail = delivery_order.deliverydateEmail;
                objdo.deliverytime = delivery_order.deliverytime;
                objdo.refereanceno = delivery_order.refereanceno;

                if (dt.Rows.Count == 0)
            {
                var res = _deliverymodel.InsertUpdateCommon_DeliveryData(objdo, dt_dopacking, null,null, null, weightdifference, weightdifferenceremark);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var res = _deliverymodel.InsertUpdateCommon_DeliveryData(objdo, dt_dopacking, dt, Uniqueinvoices, dtROList, weightdifference, weightdifferenceremark);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }


            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        public FileResult Do_ExcelDownload()
        {
            try
            { 
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/DeliveryOrderPackingList.xlsx"));
            string fileName = "DeliveryOrderPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult import_DeleiveryOrderExcelData()
        {
            var SelectData = Request.Form["pckList"];
            List<UploadDeliveryOrder> list = JsonConvert.DeserializeObject<List<UploadDeliveryOrder>>(SelectData);
            DataTable dtpackinglist = _shipmentmodel.CreateDataTable(list);
            ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert model = new ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert();
            if (Request.Form["DeliveryOrder_Guid"] != "undefined")
            {
                model.DeliveryOrder_Guid = new Guid(Request.Form["DeliveryOrder_Guid"]);
            }
            if (Request.Form["shipmentid_Guid"] != "undefined")
            {
                model.shipmentid_Guid = new Guid(Request.Form["shipmentid_Guid"]);
            }
            if (Request.Form["hawbid_Guid"] != "undefined")
            {
                model.hawbid_Guid = new Guid(Request.Form["hawbid_Guid"]);
            }

            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];
            bool IsColoumValid = true;
            bool isEmpty = true;
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            DataTable dummy = new DataTable();
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";
                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }
                            query = "SELECT * FROM[Sheet1$A:J]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);
                            
                            conn = new OleDbConnection(connString);
                            if (conn.State == ConnectionState.Closed) conn.Open();
                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            //Changes invoice column datatype to string
                            ds.Tables[0].Columns[0].DataType = typeof(String);
                            ds.Tables[0].Columns[1].DataType = typeof(String);
                            ds.Tables[0].Columns[2].DataType = typeof(String);
                            ds.Tables[0].Columns[3].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            DataTable dt = ds.Tables[0];
                            for (int i = dt.Rows.Count - 1; i >= 0; i--)
                            {
                                if (dt.Rows[i][1] == DBNull.Value)
                                {
                                    dt.Rows[i].Delete();
                                }
                            }
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "No rows in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                var deliveryid = (System.Guid)(model.DeliveryOrder_Guid);
                                var relaseid = (System.Guid)(model.releaseorder_Guid);
                                var id = (System.Guid)(model.shipmentid_Guid);
                                var hawbid = (System.Guid)(model.hawbid_Guid);
                                dt.Columns.Add("deliveryorder_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("releaseorder_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(2);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(3);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["DeliveryOrder_Guid"] = deliveryid;
                                    dr["releaseorder_Guid"] = relaseid;
                                    dr["shipmentid_Guid"] = id;
                                    dr["hawbid_Guid"] = hawbid;
                                }
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";                                        
                                    }
                                    if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICENUMBER")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'INVOICE NUMBER'.";
                                    }
                                    if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "COMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'COMMODITY TYPE'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 12 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 13 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Bartype'.";
                                    }
                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    return Json("Uploaded Excel File is not correct", JsonRequestBehavior.AllowGet);
                                }

                            }
                            if (dt.Columns.Count < 13)
                            {
                                IsColoumValid = false;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                return Json("Uploaded Excel File is not in proper format.", JsonRequestBehavior.AllowGet);
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));

                            var errorMsg = "";
                            decimal weightt = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                if (row["mawbno"].ToString() != "" || row["invoicenumber"].ToString() != "" || row["commoditytype"].ToString() != "" || row["barno"].ToString() != "" || row["weight"].ToString() != "" || row["weighttype"].ToString() != "" || row["brand"].ToString() != "" || row["boxmark"].ToString() != "" || row["fineness"].ToString() != "" || row["bartype"].ToString() != "")
                                {
                                    foreach (DataColumn col in dt.Columns)
                                    {
                                        var x = row[col.ColumnName].ToString();
                                        if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                        {
                                            if (x != "")
                                            {
                                                if (!OBIsDecimal(x))
                                                {
                                                    var colName = col.ColumnName.ToString();
                                                    errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                                }
                                                else
                                                {
                                                    weightt = decimal.Parse(x);
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC")
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is required";
                                        }
                                        row["problem"] = errorMsg;
                                        if (errorMsg != "")
                                        {
                                            row["isproblematic"] = true;
                                        }
                                    }
                                    errorMsg = "";
                                }
                                else
                                {
                                    //Delete empty rows
                                    row.Delete();
                                }
                            }
                            dt.AcceptChanges();

                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            List<string> resop = new List<string>();
                            if (numberOfRecords == 0)
                            {
                                dt.Columns.Remove("problem");
                                dt.Columns.Remove("isproblematic");
                                var result = _deliverymodel.importExcelData_DeliveryOrder(model,dt, dtpackinglist, filepath, strFileName, 1);

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = "" };
                            }
                            else
                            {
                                dt.Columns.Add("packinglistid_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns[6].ColumnName = "invoiceno";
                                dt.Columns[7].ColumnName = "CommodityName";
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["packinglistid_Guid"] = default(Guid);
                                }

                                DataTable dtProblematic = dt.AsEnumerable().Where(w => w["isproblematic"].ToString() == "True")
                                                       .Select(s => s).CopyToDataTable(); //1 result

                                resop.Add(DataTableToJSONWithJSONNet(dtProblematic));
                                res = new { Result = resop, Error = errorMsg };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public FileResult ROPckDownload()
        {
            try
            { 
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/ReleaseOrderPackingList.xlsx"));
            string fileName = "ROPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public JsonResult importROExcelData()
        {
            try
            { 
            var SelectData = Request.Form["pckList"];
            List<UploadReleaseOrder> list = JsonConvert.DeserializeObject<List<UploadReleaseOrder>>(SelectData);
            DataTable dtpackinglist = _shipmentmodel.CreateDataTable(list);
            ReleaseOrder model = new ReleaseOrder();
            if (Request.Form["RO_Guid"] != "undefined")
            {
                model.RO_Guid = new Guid(Request.Form["RO_Guid"]);
            }
            if (Request.Form["shipmentid_Guid"] != "undefined")
            {
                model.shipmentid_Guid = new Guid(Request.Form["shipmentid_Guid"]);
            }
            if (Request.Form["hawbid_Guid"] != "undefined")
            {
                model.hawbid_Guid = new Guid(Request.Form["hawbid_Guid"]);
            }
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];
            bool IsColoumValid = true;
            bool isEmpty = true;
            decimal netweight = 0;
            decimal gridweight = 0;
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            DataTable dummy = new DataTable();
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";
                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }

                            query = "SELECT * FROM[Sheet1$A:J]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);
                            conn = new OleDbConnection(connString);
                            if (conn.State == ConnectionState.Closed) conn.Open();
                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            //Changes mawb column datatype to string
                            ds.Tables[0].Columns[0].DataType = typeof(String);
                            ds.Tables[0].Columns[1].DataType = typeof(String);
                            ds.Tables[0].Columns[2].DataType = typeof(String);
                            ds.Tables[0].Columns[3].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "Please insert data in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                dt.Columns.Add("releaseorder_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(2);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["releaseorder_Guid"] = model.RO_Guid;
                                    dr["shipmentid_Guid"] = model.shipmentid_Guid;
                                    dr["hawbid_Guid"] = model.hawbid_Guid;
                                }
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";
                                    }
                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICENUMBER")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'INVOICE NUMBER'.";
                                    }
                                    if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "COMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'COMMODITY TYPE'.";
                                    }
                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 12 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                    }
                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    var result = new { Result = "Uploaded Excel File is not correct", Error = "Uploaded Excel File is not correct. " + ViewBag.LblErrormsg };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                }
                            }
                            if (dt.Columns.Count < 12)
                            {
                                IsColoumValid = false;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                var result = new { Result = "Uploaded Excel File is not in proper format.", Error = ViewBag.LblErrormsg };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));
                            var errorMsg = "";
                            foreach (DataRow row in dt.Rows)
                            {
                                foreach (DataColumn col in dt.Columns)
                                {
                                    var x = row[col.ColumnName].ToString();
                                    if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                    {
                                        if (!IsDecimal(x))
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                        }
                                    }
                                    if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC")
                                    {
                                        var colName = col.ColumnName.ToString();
                                        errorMsg = errorMsg + "\n" + colName + " is required";
                                    }
                                    row["problem"] = errorMsg;
                                    if (errorMsg != "")
                                    {
                                        row["isproblematic"] = true;
                                    }
                                }
                                errorMsg = "";
                            }
                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            List<string> resop = new List<string>();
                            if (numberOfRecords == 0)
                            {
                                dt.Columns.Remove("problem");
                                dt.Columns.Remove("isproblematic");
                                List<ImportROPackingListExcelData> listflight = new List<ImportROPackingListExcelData>();
                                var result = _deliverymodel.importROExcelData(model, dt, dtpackinglist, filepath, strFileName, 1);
                                //DataTable dtList = result.Tables[0];
                                //foreach (DataRow dr in dtList.Rows)
                                //{
                                //    listflight.Add(new ImportROPackingListExcelData
                                //    {
                                //        packinglistid_Guid = Convert.ToString(dr["packinglistid"]),
                                //        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                                //        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                                //        barno = Convert.ToString(dr["barno"]),
                                //        weight = Convert.ToDecimal(dr["weight"]),
                                //        weighttype = Convert.ToString(dr["Code"]),
                                //        //weighttype_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                                //        brand = Convert.ToString(dr["brand"]),
                                //        boxmark = Convert.ToString(dr["boxmark"]),
                                //        fineness = Convert.ToString(dr["fineness"]),
                                //        problem = Convert.ToString(dr["problem"]),
                                //        isproblematic = Convert.ToBoolean(dr["isproblematic"]),
                                //    });
                                //}

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = "" };
                                //ViewBag.ProblemeticData = listflight.Select(c => c.isproblematic == true);
                                //ViewBag.NonProblemeticData = listflight.Select(c => c.isproblematic == false);
                            }
                            else
                            {
                                resop.Add(DataTableToJSONWithJSONNet(dt));
                                res = new { Result = resop, Error = "" };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult importOBExcelData()
        {
            var SelectData = Request.Form["pckList"];
            List<UploadOutBound> list = JsonConvert.DeserializeObject<List<UploadOutBound>>(SelectData);
            DataTable dtpackinglist = _shipmentmodel.CreateDataTable(list);

            if(dtpackinglist == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("OBshipmentid_Guid");
                dt.Columns.Add("shipmentid_Guid");
                dt.Columns.Add("hawbid_Guid");
                dt.Columns.Add("packinglistid");
                dt.Columns.Add("barno");
                dt.Columns.Add("boxmark");
                dtpackinglist = dt;
            }
            OutBound model = new OutBound();

            if (Request.Form["OBshipmentid_Guid"] != "undefined")
            {
                model.OBshipmentid_Guid = new Guid(Request.Form["OBshipmentid_Guid"]);
            }
            if (Request.Form["shipmentid_Guid"] != "undefined")
            {
                model.shipmentid_Guid = new Guid(Request.Form["shipmentid_Guid"]);
            }
            if (Request.Form["hawbid_Guid"] != "undefined")
            {
                model.hawbid_Guid = new Guid(Request.Form["hawbid_Guid"]);
            }

            List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList> SelectedMawbNoList = new List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList>();
            if (Request.Form["SelectedMAWBList"] != "undefined")
            {
                SelectedMawbNoList = JsonConvert.DeserializeObject <List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList>>(Request.Form["SelectedMAWBList"]);
            }
            
            var TblSelectedMawbNoList = _shipmentmodel.CreateDataTable(SelectedMawbNoList);
            TblSelectedMawbNoList.PrimaryKey = new DataColumn[] {
                             TblSelectedMawbNoList.Columns["MawbNo"]
        };

        HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];
            bool IsColoumValid = true;
            bool isEmpty = true;
            decimal netweight = 0;
            decimal gridweight = 0;
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            DataTable dummy = new DataTable();
            var itemArray = "";
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";
                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }

                            query = "SELECT * FROM[Sheet1$A:J]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);
                            conn = new OleDbConnection(connString);
                            if (conn.State == ConnectionState.Closed) conn.Open();
                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            //Changes invoice column datatype to string
                            ds.Tables[0].Columns[0].DataType = typeof(String);
                            ds.Tables[0].Columns[1].DataType = typeof(String);
                            ds.Tables[0].Columns[3].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "Please insert data in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                //dt.Columns.Add("OBshipmentid_Guid", typeof(Guid)).SetOrdinal(0);
                               
                                //foreach (DataRow dr in dt.Rows)
                                //{

                                //    dr["shipmentid_Guid"] = model.shipmentid_Guid;
                                //    dr["hawbid_Guid"] = model.hawbid_Guid;
                                //    dr["OBshipmentid_Guid"] = model.OBshipmentid_Guid;

                                //}
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (i == 0 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDMAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Inbound MAWB NO'.";
                                    }
                                    else if (i == 1 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDINVOICENUMBER")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Inbound Invoice Number'.";
                                    }
                                    else if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDCOMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be Inbound Commodity Type'.";
                                    }
                                    else if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Bar No'.";
                                    }
                                    else if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                    }
                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    var result = new { Result = "Uploaded Excel File is not correct", Error = "Uploaded Excel File is not correct. " + ViewBag.LblErrormsg };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                }
                            }
                            if (dt.Columns.Count < 10)
                            {
                                IsColoumValid = false;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                var result = new { Result = "Uploaded Excel File is not in proper format.", Error = ViewBag.LblErrormsg };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));
                            var errorMsg = "";
                            decimal weightt = 0;
                            
                            foreach (DataRow row in dt.Rows)
                            {
                                
                                itemArray = string.Join(", ", row.ItemArray);
                                foreach (DataColumn col in dt.Columns)
                                {
                                    var x = row[col.ColumnName].ToString();
                                    if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                    {
                                        
                                        if (!OBIsDecimal(x))
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                        }else
                                        {
                                            weightt = decimal.Parse(x);
                                        }
                                    }
                                    if (col.ColumnName.ToString().ToLower() == "inboundmawbno")
                                    {
                                        var mawbcontain = TblSelectedMawbNoList.Rows.Find(x);

                                        if (mawbcontain == null)
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + "MAWB Number not exists.";
                                        }
                                    }
                                    if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC")
                                    {
                                        var colName = col.ColumnName.ToString();
                                        errorMsg = errorMsg + "\n" + colName + " is required";
                                    }
                                    row["problem"] = errorMsg;
                                    if (errorMsg != "")
                                    {
                                        row["isproblematic"] = true;
                                    }
                                }
                                errorMsg = "";
                            }
                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            List<string> resop = new List<string>();
                            if (numberOfRecords == 0)
                            {
                                dt.Columns.Remove("problem");
                                dt.Columns.Remove("isproblematic");
                                List<ImportOBPackingListExcelData> listflight = new List<ImportOBPackingListExcelData>();
                                var result = _deliverymodel.importOBExcelData(model, dt, dtpackinglist, filepath, strFileName, 1);

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = errorMsg };
                            }
                            else
                            {
                                dt.Columns.Add("packinglistid_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(1);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["packinglistid_Guid"] = default(Guid);
                                    dr["shipmentid_Guid"] = default(Guid);
                                    dr["hawbid_Guid"] = default(Guid);
                                }

                                DataTable dtProblematic = dt.AsEnumerable().Where(w => w["isproblematic"].ToString() == "True")
                                                       .Select(s => s).CopyToDataTable(); //1 result

                                resop.Add(DataTableToJSONWithJSONNet(dtProblematic));
                                res = new { Result = resop, Error = errorMsg };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message + itemArray, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult ExportPackingListData()
        {
            var MawbNo = Request.Form["MawbNo"];
            
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            try
            {
                List<string> resop = new List<string>();

                var result = _deliverymodel.ExportPackingListData(MawbNo);

                for (int i = 0; i < result.Tables.Count; i++)
                {
                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                }
                res = new { Result = resop, Error = "" };

            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult importVTExcelData()
        {
            var SelectData = Request.Form["pckList"];
            List<UploadOutBound> list = JsonConvert.DeserializeObject<List<UploadOutBound>>(SelectData);
            DataTable dtpackinglist = _shipmentmodel.CreateDataTable(list);

            if (dtpackinglist == null)
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("OBshipmentid_Guid");
                dt.Columns.Add("shipmentid_Guid");
                dt.Columns.Add("hawbid_Guid");
                dt.Columns.Add("packinglistid");
                dt.Columns.Add("barno");
                dt.Columns.Add("boxmark");
                dtpackinglist = dt;
            }
            OutBound model = new OutBound();

            if (Request.Form["VTshipmentid_Guid"] != "undefined")
            {
                model.VTshipmentid_Guid = new Guid(Request.Form["VTshipmentid_Guid"]);
            }           
            if (Request.Form["shipmentid_Guid"] != "undefined")
            {
                model.shipmentid_Guid = new Guid(Request.Form["shipmentid_Guid"]);
            }
            if (Request.Form["hawbid_Guid"] != "undefined")
            {
                model.hawbid_Guid = new Guid(Request.Form["hawbid_Guid"]);
            }

            List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList> SelectedMawbNoList = new List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList>();
            if (Request.Form["SelectedMAWBList"] != "undefined")
            {
                SelectedMawbNoList = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.OBSelectedMAWBList>>(Request.Form["SelectedMAWBList"]);
            }

            var TblSelectedMawbNoList = _shipmentmodel.CreateDataTable(SelectedMawbNoList);
            TblSelectedMawbNoList.PrimaryKey = new DataColumn[] {
                             TblSelectedMawbNoList.Columns["MawbNo"]
        };

            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];
            bool IsColoumValid = true;
            bool isEmpty = true;
            decimal netweight = 0;
            decimal gridweight = 0;
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            DataTable dummy = new DataTable();
            try
            {
                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    if ((fileUpload != null))
                    {
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";
                        string actualfilename = fileUpload.FileName.Split('.')[0] + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }

                            query = "SELECT * FROM[Sheet1$A:J]";
                            DataTable exDT = new DataTable();
                            OleDbDataAdapter exDA = new OleDbDataAdapter(query, connString);
                            exDA.Fill(exDT);
                            conn = new OleDbConnection(connString);
                            if (conn.State == ConnectionState.Closed) conn.Open();
                            cmd = new OleDbCommand(query, conn);
                            da = new OleDbDataAdapter(cmd);
                            ds = new DataSet();

                            da.FillSchema(ds, SchemaType.Source);
                            //Changes invoice column datatype to string
                            ds.Tables[0].Columns[0].DataType = typeof(String);
                            ds.Tables[0].Columns[1].DataType = typeof(String);
                            ds.Tables[0].Columns[3].DataType = typeof(String);

                            da.Fill(ds);
                            conn.Close();
                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "Please insert data in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                //dt.Columns.Add("OBshipmentid_Guid", typeof(Guid)).SetOrdinal(0);

                                //foreach (DataRow dr in dt.Rows)
                                //{

                                //    dr["shipmentid_Guid"] = model.shipmentid_Guid;
                                //    dr["hawbid_Guid"] = model.hawbid_Guid;
                                //    dr["OBshipmentid_Guid"] = model.OBshipmentid_Guid;

                                //}
                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {
                                    if (i == 0 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDMAWBNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Inbound MAWB NO'.";
                                    }
                                    else if (i == 1 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDINVOICENUMBER")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Inbound Invoice Number'.";
                                    }
                                    else if (i == 2 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INBOUNDCOMMODITYTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be Inbound Commodity Type'.";
                                    }
                                    else if (i == 3 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Bar No'.";
                                    }
                                    else if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        IsColoumValid = false;
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                    }
                                }
                                if (ViewBag.LblErrormsg != null)
                                {
                                    var result = new { Result = "Uploaded Excel File is not correct", Error = "Uploaded Excel File is not correct. " + ViewBag.LblErrormsg };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                }
                            }
                            if (dt.Columns.Count < 10)
                            {
                                IsColoumValid = false;
                                ViewBag.LblErrormsg = "Uploaded Excel File is not in proper format.";
                                var result = new { Result = "Uploaded Excel File is not in proper format.", Error = ViewBag.LblErrormsg };
                                return Json(result, JsonRequestBehavior.AllowGet);
                            }
                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));
                            var errorMsg = "";
                            decimal weightt = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                foreach (DataColumn col in dt.Columns)
                                {
                                    var x = row[col.ColumnName].ToString();
                                    if (col.ColumnName.ToString().ToUpper() == "WEIGHT")
                                    {

                                        if (!OBIsDecimal(x))
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + colName + " is numeric only";
                                        }
                                        else
                                        {
                                            weightt = decimal.Parse(x);
                                        }
                                    }
                                    if (col.ColumnName.ToString().ToLower() == "inboundmawbno")
                                    {
                                        var mawbcontain = TblSelectedMawbNoList.Rows.Find(x);

                                        if (mawbcontain == null)
                                        {
                                            var colName = col.ColumnName.ToString();
                                            errorMsg = errorMsg + "\n" + "MAWB Number not exists.";
                                        }
                                    }
                                    if (string.IsNullOrEmpty(x) && col.ColumnName.ToString().ToUpper() != "PROBLEM" && col.ColumnName.ToString().ToUpper() != "ISPROBLEMATIC")
                                    {
                                        var colName = col.ColumnName.ToString();
                                        errorMsg = errorMsg + "\n" + colName + " is required";
                                    }
                                    row["problem"] = errorMsg;
                                    if (errorMsg != "")
                                    {
                                        row["isproblematic"] = true;
                                    }
                                }
                                errorMsg = "";
                            }
                            int numberOfRecords = dt.Select("isproblematic = 'True'").Length;
                            List<string> resop = new List<string>();
                            if (numberOfRecords == 0)
                            {
                                dt.Columns.Remove("problem");
                                dt.Columns.Remove("isproblematic");
                                List<ImportOBPackingListExcelData> listflight = new List<ImportOBPackingListExcelData>();
                                var result = _deliverymodel.importVTExcelData(model, dt, dtpackinglist, filepath, strFileName, 1);

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = errorMsg };
                            }
                            else
                            {
                                dt.Columns.Add("packinglistid_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("shipmentid_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("hawbid_Guid", typeof(Guid)).SetOrdinal(1);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["packinglistid_Guid"] = default(Guid);
                                    dr["shipmentid_Guid"] = default(Guid);
                                    dr["hawbid_Guid"] = default(Guid);
                                }

                                DataTable dtProblematic = dt.AsEnumerable().Where(w => w["isproblematic"].ToString() == "True")
                                                       .Select(s => s).CopyToDataTable(); //1 result

                                resop.Add(DataTableToJSONWithJSONNet(dtProblematic));
                                res = new { Result = resop, Error = errorMsg };
                            }
                        }
                    }
                }
                else
                {
                    var result = new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" };
                    return Json(result, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public static bool IsInteger(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]{1,6}$");
        }
        public static bool IsDecimal(string input)
        {
            //return Regex.IsMatch(input, @"^[0-9]\d{0,6}(\.\d{1,4})?%?$");
            return Regex.IsMatch(input, @"^[0-9]*(?:\.[0-9]*)?$");
        }
        public static bool OBIsDecimal(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]*(?:\.[0-9]*)?$");
        }

        #region DeliveryOut vishal
        [NoDirectAccessAttribute]
        public ActionResult DeliveryOut()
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
            return View("DeliveryOut");
        }
        public JsonResult GetStatuslist()
        {
            try
            { 
            var coGroup = _deliverymodel.GetStatusListDeliveryOutBAL();
            return Json(coGroup.Select(c => new { statusid = c.statusid, statusname = c.statusname }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        private IEnumerable<DeliveryOutModel> GetDeliveryOutData(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string deliveryfromdate, string deliverytodate)
        {
            try
            { 
            if (string.IsNullOrEmpty(Branch))
            {
                Branch = SessionParam.User_BranchIDs;
            }
            var result = _deliverymodel.GetDeliveryOutDataBAL(statusearch, mawbno, Shipper, Consignee, Branch, deliveryfromdate, deliverytodate);
            return result;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult GetDeliveryOut([DataSourceRequest] DataSourceRequest request)
        {
            string statusSearch = "34";
            string branchId = SessionParam.User_BranchIDs;
            return Json(GetDeliveryOutData(statusSearch, null, null, null, branchId,null, null).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SearchDeliveryOutData(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string deliveryfromdate, string deliverytodate, [DataSourceRequest] DataSourceRequest request)
        {
            try
            { 
            if (string.IsNullOrEmpty(Branch))
            {
                Branch = SessionParam.User_BranchIDs;
            }
            var data = GetDeliveryOutData(statusearch, mawbno, Shipper, Consignee, Branch, deliveryfromdate,deliverytodate);
            var res = JsonConvert.SerializeObject(data);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public ActionResult getDeliveryOutDetails(string deliveryorder_Guid)
        {
            try
            {
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _deliverymodel.getDeliveryOutDetailsBAL(deliveryorder_Guid);
            TempData["ReportId"] = deliveryorder_Guid;
            //return Json(obj, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(obj, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult Report(string deliveryorder_Guid)
        {
            try
            { 
            ReportViewer rptViewer = new ReportViewer();
            // ProcessingMode will be Either Remote or Local  
            rptViewer.ProcessingMode = ProcessingMode.Remote;
            rptViewer.SizeToReportContent = true;
            rptViewer.ZoomMode = ZoomMode.PageWidth;
            rptViewer.Width = Unit.Percentage(100);
            rptViewer.Height = Unit.Percentage(100);
            rptViewer.AsyncRendering = false;
            rptViewer.ShowPrintButton = true;
            rptViewer.ShowParameterPrompts = false;
            string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
            string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
            string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
            IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);
            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
            rptViewer.ServerReport.ReportPath = "/deliveryChallannew";
            // rptViewer.ServerReport.ReportPath = "/Untitled";
            //string ReportId = TempData.Peek("ReportId").ToString();
            string ReportId = deliveryorder_Guid;
            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("deliveryorder_Guid", ReportId);
            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult ViewDeliveryChallan(string deliveryorder_Guid)
        {
            try
            { 
            ReportViewer rptViewer = new ReportViewer();
            // ProcessingMode will be Either Remote or Local  
            rptViewer.ProcessingMode = ProcessingMode.Remote;
            rptViewer.SizeToReportContent = true;
            rptViewer.ZoomMode = ZoomMode.PageWidth;
            rptViewer.Width = Unit.Percentage(100);
            rptViewer.Height = Unit.Percentage(100);
            rptViewer.AsyncRendering = false;
            rptViewer.ShowPrintButton = true;
            rptViewer.ShowParameterPrompts = false;
            string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
            string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
            string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
            IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);
            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
            rptViewer.ServerReport.ReportPath = "/deliveryChallannew";
            // rptViewer.ServerReport.ReportPath = "/Untitled";
            TempData["ReportId"] = deliveryorder_Guid;
            string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "15419203-3E97-4A7C-B4C0-8FEA5311DF90";
            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("deliveryorder_Guid", ReportId);
            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public class CustomReportCredentials : IReportServerCredentials
        {
            private string _UserName;
            private string _PassWord;
            private string _DomainName;
            public CustomReportCredentials(string UserName, string PassWord, string DomainName)
            {
                _UserName = UserName;
                _PassWord = PassWord;
                _DomainName = DomainName;
            }
            public System.Security.Principal.WindowsIdentity ImpersonationUser
            {
                get { return null; }
            }
            public ICredentials NetworkCredentials
            {
                get { return new NetworkCredential(_UserName, _PassWord, _DomainName); }
            }
            public bool GetFormsCredentials(out Cookie authCookie, out string userName, out string password, out string authority)
            {
                authCookie = null;
                userName = password = authority = null;
                return false;
            }
        }
        public ActionResult DeliveryOutWindow(string id, string Outstation)
        {
            ViewBag.response = id;
            ViewBag.outstationvalue = Outstation;
            return View();
        }
       
        public JsonResult GetVehicles()
        {
            var typelist = _deliverymodel.GetVehiclesBAL();
            return Json(typelist.Select(c => new { VehicleId = c.VehicleId, vehicleno = c.vehicleno }), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UpdateDeliveryOutData(ShipmentModel.Delivery.DeliveryOutModel delivery)
        {
            try
            {
            var result = _deliverymodel.SaveDeliveryOutDataBAL(delivery);
            return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult UploadPODFiles(DeliveryOutDocument obj, HttpPostedFileBase file1)
        {
            try
            { 
            List<DeliveryOutDocument> lstDocs = new List<DeliveryOutDocument>();
            string FileName = "";
            HttpFileCollectionBase files = Request.Files;
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
            for (int i = 0; i < files.Count; i++)
            {
                //string path = AppDomain.CurrentDomain.BaseDirectory + "Uploads/";    
                //string filename = Path.GetFileName(Request.Files[i].FileName);    
                HttpPostedFileBase file = files[i];
                string fname;
                // Checking for Internet Explorer    
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    fname =  DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName;
                    FileName = file.FileName;
                }

                string name = fname;
                name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                fname = name;
                FileName = name;

                // string path = Server.MapPath("~/Uploads/");
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                // Get the complete folder path and store the file inside it.    
                fname = Path.Combine(path, fname);

                file.SaveAs(fname);
                obj.path = fname;
                obj.filename = FileName;
                obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                //obj.document_type = (i == 0 ? "POD" : "MISC");
                obj.document_type = dtdoc.Rows[i].Field<string>(0);
                var data = _deliverymodel.uploadPODDocumentBAL(obj);
                lstDocs.Add(new DeliveryOutDocument
                {
                    document_type = obj.document_type,
                    filename = obj.filename,
                    remarks = obj.remarks
                });
            }
            var res = JsonConvert.SerializeObject(lstDocs);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
                //return 0;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult GetDeliveryOutDocument(string deliveryOutId)
        {
            try
            { 
            //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
            var obj = _deliverymodel.GetDeliveryOutDocumentBAL(deliveryOutId);
            //return Json(obj, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(obj, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult GetDeliveredDODocument(string deliveryOutId)
        {
            try
            {
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _deliverymodel.GetDeliveredDODocumentBAL(deliveryOutId);
                //return Json(obj, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(obj, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public FileResult PODDownload(string filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];
            string fname = Path.Combine(path, filename);
            byte[] fileBytes = System.IO.File.ReadAllBytes(fname);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }

        public FileResult PODDownloadForDeliveryOut(string filename,string path)
        {
            // string path = ConfigurationManager.AppSettings["UploadFilePath"];
            //string fname = Path.Combine(path, filename);
            byte[] fileBytes = System.IO.File.ReadAllBytes(path);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
        //get selected shipment of release order for update
        public ActionResult selectedShipmentOfRO(Guid shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
            var branchid = SessionParam.User_BranchIDs;//get from session
            var data = _deliverymodel.getShipmentForReleaseOrder(branchid).Where(c => c.shipmentid_Guid == shipmentId);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
    
        
        //public ActionResult openDOformRelaseOrderpage(Guid shipmentId, [DataSourceRequest] DataSourceRequest request)
        //{
        //    try
        //    { 
        //    string delivery_Id = "00000000-0000-0000-0000-000000000000";
        //    var branchid = SessionParam.User_BranchIDs;//get from session
        //    var deliverylist = _deliverymodel.GetDo_orderCreationList(branchid, delivery_Id).Where(c => c.shipmentid_Guid == shipmentId);
        //    return Json(deliverylist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("Error : " + ex.Message);
        //        return null;
        //    }
        //}
        //public ActionResult Delivery_Selectlist([DataSourceRequest] DataSourceRequest request, Guid shipmentId, string delivery_Id)
        //{
        //    try
        //    { 
        //    if (delivery_Id == "" || delivery_Id == null)
        //    {
        //        delivery_Id = "00000000-0000-0000-0000-000000000000";
        //    }
        //    string branchid = SessionParam.User_BranchIDs; ;
        //    var deliverylist = _deliverymodel.GetDo_orderCreationList(branchid, delivery_Id).Where(p => p.shipmentid_Guid == shipmentId);
        //    // return deliverylist.ToList();
        //    return Json(deliverylist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        Log.Error("Error : " + ex.Message);
        //        return null;
        //    }
        //}
        public ActionResult Status_DeliveryOrder()
        {
            return View();
        }

        public ActionResult Status_DeliveryOrderSearch()
        {
            return View();
        }
        #endregion
        [HttpGet]
        public DataSet GetTableCount()
        {
            var res = _deliverymodel.GetTableCount();
            return res;
        }

        //public ActionResult GetDeliveryOrder_Count()
        //{
        //    string statusearch = "20"; string mawbno = "";
        //    string brachid = "";

        //    var data = _deliverymodel.Get_SearchDeliveryOrderList(statusearch, mawbno, brachid);
        //    var res = JsonConvert.SerializeObject(data);
        //    RedirectToAction("DeliveryIndex","Delivery");
        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult GetRelaseOrder_Count(string mawbno, string statusid)
        //{
        //    int status = statusid != "" ? Convert.ToInt32(statusid) : 0;
        //    var data = _deliverymodel.getReleaseOrder(mawbno, "43", 14);
        //    var res = JsonConvert.SerializeObject(data);
        //    RedirectToAction("ReleaseOrder", "Delivery");
        //    return Json(res, JsonRequestBehavior.AllowGet);
        //}
        #region ------------Resionmodel
        public JsonResult GetResion_List()
        {
            var res = _deliverymodel.GetResion_List();
            return Json(res.Select(c => new { reasonid = c.reasonid, reason = c.reason }).OrderBy(c => c.reason), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult RORejected(string RO_id, int RejectionId, string Reject_Remarks)
        {
            try
            { 
            string result = "";
            var data = _deliverymodel.RORejected(RO_id, Convert.ToInt16(SessionParam.UserID), Reject_Remarks, RejectionId);
            if (data == "0")
            {
                result = "Record Rejected SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Release Order Status is Changes. Please contact admin";
            }
            else if (data == "-3")
            {
                result = "DELIVERY ORDER IS CREATED.";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        #endregion
        public JsonResult GetBagtype()
        {
            var coGroup = _deliverymodel.GetBagtype();
            return Json(coGroup.Select(c => new { Guid = c.Guid, Name = c.Name }), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GetRO_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid,string outboundshipment_Guid, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
            var data = _deliverymodel.GetRO_PackingGrid_Bagtype(bar_type_Guid, shipmentid_Guid, hawbid_Guid, outboundshipment_Guid);
            var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            //  return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult GetVT_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid, string outboundshipment_Guid, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var data = _deliverymodel.GetVT_PackingGrid_Bagtype(bar_type_Guid, shipmentid_Guid, hawbid_Guid, outboundshipment_Guid);
            var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
            //  return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult _Rejection()
        {
            return View();
        }

        public ActionResult ChildDeliveryRead(string shipmentid_Guid, string DeliveryID, [DataSourceRequest] DataSourceRequest request)
            {
            try
            { 
           
            string DeliveryGuid = "00000000-0000-0000-0000-000000000000";
            if (!string.IsNullOrEmpty(TempData["Delivery_ID"].ToString()))
            {
                DeliveryGuid = TempData["Delivery_ID"].ToString();
                TempData.Keep("Delivery_ID");
            }
            else
            {
                TempData.Keep("Delivery_ID");
                DeliveryGuid = "00000000-0000-0000-0000-000000000000";
            }
            return Json(GetDochild(shipmentid_Guid, DeliveryGuid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        private IEnumerable<ShipmentModel.Delivery.Ro_Do_Childmaster> GetDochild(string shipmentid_Guid, string DeliveryGuid)
        {
            try
            { 
            string branchid = SessionParam.User_BranchIDs;
            var deliverylist = _deliverymodel.GetDochild(branchid, shipmentid_Guid, DeliveryGuid);
            return deliverylist.ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        //[AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInline_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.Delivery.Ro_Do_Childmaster product)
        {
            return Json(new[] { product }.ToDataSourceResult(request, ModelState));

        }

        //[AcceptVerbs(HttpVerbs.Post)]
        //public ActionResult EditingInline_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.InvoiceViewModelForDO product)
        //{
        //    return Json(new[] { product }.ToDataSourceResult(request, ModelState));

        //}

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInline_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.Delivery.Ro_Do_Childmaster product)
        {
            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }



        //Rahul

        //public ActionResult EditingInlineRelease_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.Delivery.InvoiceViewModelForDO invoice)
        //{
        //    List<InvoiceViewModelForDO> listInvoice = new List<InvoiceViewModelForDO>();
        //    listInvoice.Add(invoice);

        //    return Json(new[] { invoice }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);

        //}

        public ActionResult EditingInlineRelease_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.InvoiceViewModel invoice)
        {
            List<InvoiceViewModel> listInvoice = new List<InvoiceViewModel>();
            listInvoice.Add(invoice);

            return Json(new[] { invoice }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInlineRelease_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.InvoiceViewModel invoice)
        {
            return Json(new[] { invoice }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }



        public JsonResult ChildReleaseRead(string shipmentid_Guid, string releaseid_Guid,string RO_Guid,  [DataSourceRequest] DataSourceRequest request)
         {
            try
            { 
            if (releaseid_Guid == null)
            {
                releaseid_Guid = (string)TempData["ReleaseOrder_Guid"];
            }
            if (string.IsNullOrEmpty(releaseid_Guid)){
                releaseid_Guid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
            }
            var jsonResult= Json(GetInvoiceDetails(shipmentid_Guid, releaseid_Guid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        //packing list invoice details page

        public JsonResult ROPackingListInvoiceWithWtAndQtyData(string shipmentid_Guid, string releaseid_Guid)
        {
            var res = GetInvoiceDetails(shipmentid_Guid, releaseid_Guid);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
    
        private IEnumerable<ShipmentModel.InvoiceViewModel> GetInvoiceDetails(string shipmentid_Guid, string releaseid_Guid)
        {
            try
            {
            string branchid = SessionParam.User_BranchIDs;
            var invoiceList = _deliverymodel.GetInvoiceDetails(shipmentid_Guid, releaseid_Guid);
            return invoiceList.ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }




        public JsonResult InsertTrackingStatus(List<ShipmentModel.Delivery.TblShipTrackStatus> status, string deliveryorder, string deliveryout, int statusid)
        {
            try
            { 
            List<ShipmentModel.Delivery.TblShipTrackStatus> lststat = new List<ShipmentModel.Delivery.TblShipTrackStatus>();
            var res = "-1";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid deliveryorder_Guid = new Guid(deliveryorder);
            Guid deliveryout_Guid = new Guid(deliveryout);
            foreach (var j in status)
            {
                lststat.Add(new ShipmentModel.Delivery.TblShipTrackStatus()
                {
                    DeliveryorderId = new Guid(deliveryorder),
                    DeliveryoutId = new Guid(deliveryout),
                    status = j.status,
                    StatusDate = DateTime.ParseExact(j.StatusDatenew, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                    AddedBy = userId
                });
            }
            if (status != null)
            {
                var dt = _shipmentmodel.CreateDataTable(lststat);
                dt.Columns.Remove("StatusDatenew");
                res = _deliverymodel.InsertTrackingStatus(dt, deliveryorder_Guid, deliveryout_Guid, statusid);
            }
            return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult OutStatus(string deliveryorder, string deliveryout)
        {
            var data = _deliverymodel.OutStatus(deliveryorder, deliveryout);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult RollBackTrackingStatus(string deliveryorder, string deliveryout, int statusid)
        {
            try
            { 
            string result = "";
            var data = "";
            Guid deliveryorder_Guid = new Guid(deliveryorder);
            Guid deliveryout_Guid = new Guid(deliveryout);
            if (deliveryorder != "")
            {
                data = _deliverymodel.RollBackTrackingStatus(deliveryorder_Guid, deliveryout_Guid, statusid);
            }
            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult DeliveryOrderPackingListCheck()
        {

            var SelectData = Request.Form["SelectedpckList"];
            List<DO_packinglist> SelectedpckList = JsonConvert.DeserializeObject<List<DO_packinglist>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<DO_packinglist> pckListRIGHT = JsonConvert.DeserializeObject<List<DO_packinglist>>(RightData);
            var LefttData = Request.Form["pckListLEFT"];
            List<DO_packinglist> pckListLEFT = JsonConvert.DeserializeObject<List<DO_packinglist>>(LefttData);
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListLEFTDT = _shipmentmodel.CreateDataTable(pckListLEFT);
            DataTable pckListLEFTOutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            List<string> res = new List<string>();
            try
            {
                if (pckListRIGHTDT != null)
                {
                    duplicateDataDT = pckListRIGHTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            if (duplicateDataDT == null)
            {
                if (pckListRIGHTDT == null)
                {
                    pckListRIGHTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListRIGHTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListLEFTOutDT = pckListLEFTDT.AsEnumerable().Where(ra => !pckListRIGHTDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                }
                res.Add(DataTableToJSONWithJSONNet(pckListLEFTOutDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public JsonResult DOReversePackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];
            List<DO_packinglist> SelectedpckList = JsonConvert.DeserializeObject<List<DO_packinglist>>(SelectData);
            var LefttData = Request.Form["pckListLEFT"];
            List<DO_packinglist> pckListLEFT = JsonConvert.DeserializeObject<List<DO_packinglist>>(LefttData);
            var RightData = Request.Form["pckListRIGHT"];
            List<DO_packinglist> pckListRIGHT = JsonConvert.DeserializeObject<List<DO_packinglist>>(RightData);

            List<DO_packinglist> OOut = new List<DO_packinglist>();
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListLEFTDT = _shipmentmodel.CreateDataTable(pckListLEFT);
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);
            List<string> res = new List<string>();
            try
            {
                if (pckListLEFTDT != null)
                {
                    duplicateDataDT = pckListLEFTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            if (duplicateDataDT == null)
            {
                if (pckListLEFTDT == null)
                {
                    pckListLEFTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListLEFTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListRIGHTOutDT = pckListRIGHTDT.AsEnumerable().Where(ra => !SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                    Log.Error("Error : " + ex.Message);
                }                
                res.Add(DataTableToJSONWithJSONNet(pckListLEFTDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTOutDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public JsonResult DOReversePackingListCheck2(List<DO_packinglist> SelectedpckList, List<DO_packinglist> pckListRIGHT)
        {
            List<DO_packinglist> OOut = new List<DO_packinglist>();
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);

            List<string> res = new List<string>();
            try
            {
                pckListRIGHTOutDT = pckListRIGHTDT.AsEnumerable().Where(ra => !SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            res.Add(DataTableToJSONWithJSONNet(pckListRIGHTOutDT));
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult ROPackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];

            List<Pakcingviewmodel> SelectedpckList = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<Pakcingviewmodel> pckListRIGHT = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(RightData);
            string shipmentId = Request.Form["shipmentId"];
            string hawbid = Request.Form["hawbid"];
            string releaseorder_Guid = Request.Form["releaseorder_Guid"];
            var invoice = Request.Form["invoiceList"];

            List<InvoiceViewModel> SelectedinvoiceList = JsonConvert.DeserializeObject<List<InvoiceViewModel>>(invoice);
            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            foreach (InvoiceViewModel item in SelectedinvoiceList)
            {
                invoiceUdt.Add(new InvoiceUDT
                {
                    InvoiceId = item.InvoiceId,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);

            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _deliverymodel.getROPackingListData(shipmentId, hawbid, releaseorder_Guid, invoiceList);
            DataTable pckListLEFTDT = res1.Tables[0];
            DataTable pckListLEFTOutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            List<string> res = new List<string>();
            try
            {
                if (pckListRIGHTDT != null)
                {
                    duplicateDataDT = pckListRIGHTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            if (duplicateDataDT == null)
            {
                if (pckListRIGHTDT == null)
                {
                    pckListRIGHTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListRIGHTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListLEFTOutDT = pckListLEFTDT.AsEnumerable().Where(ra => !pckListRIGHTDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                    Log.Error("Error : " + ex.Message);
                }
                res.Add(DataTableToJSONWithJSONNet(pckListLEFTOutDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public JsonResult ROReversePackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];
            List<Pakcingviewmodel> SelectedpckList = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(SelectData);
            var LefttData = Request.Form["pckListLEFT"];
            List<Pakcingviewmodel> pckListLEFT = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(LefttData);
            var RightData = Request.Form["pckListRIGHT"];
            List<Pakcingviewmodel> pckListRIGHT = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(RightData);
            List<Pakcingviewmodel> OOut = new List<Pakcingviewmodel>();
            // List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListLEFTDT = _shipmentmodel.CreateDataTable(pckListLEFT);
            DataTable duplicateDataDT = new DataTable();
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);
            duplicateDataDT = null;
            List<string> res = new List<string>();
            List<string> res1 = new List<string>();
            try
            {
                if (pckListLEFTDT != null)
                {
                    duplicateDataDT = pckListLEFTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            if (duplicateDataDT == null)
            {
                if (pckListLEFTDT == null)
                {
                    pckListLEFTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListLEFTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListRIGHTOutDT = pckListRIGHTDT.AsEnumerable().Where(ra => !SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                    Log.Error("Error : " + ex.Message);
                }
                res.Add(DataTableToJSONWithJSONNet(pckListLEFTDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTOutDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public JsonResult ROReversePackingListCheck2(List<Pakcingviewmodel> SelectedpckList, List<Pakcingviewmodel> pckListRIGHT)
        {
            List<Pakcingviewmodel> OOut = new List<Pakcingviewmodel>();
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);
            // pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);

            List<string> res = new List<string>();
            try
            {
                pckListRIGHTOutDT = pckListRIGHTDT.AsEnumerable().Where(ra => !SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
            }
            res.Add(DataTableToJSONWithJSONNet(pckListRIGHTOutDT));
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult ReleaseOrderPartialCancel(string pagetype)
        {
            ViewBag.PageType = pagetype;
            return View();
        }
        public ActionResult DeliveryDocuments(string DO_Guid)
        {
            ViewBag.DO_Guid = DO_Guid;
            return View();
        }
        public JsonResult ROPackingListCancelCheck()
        {
            try
            {
            var SelectData = Request.Form["SelectedpckList"];
            List<Pakcingviewmodel> SelectedpckList = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<Pakcingviewmodel> pckListRIGHT = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(RightData);
            string shipmentId = Request.Form["shipmentId"];
            string hawbid = Request.Form["hawbid"];
            string releaseorder_Guid = Request.Form["releaseorder_Guid"];
            var invoice = Request.Form["invoiceList"];

            List<InvoiceViewModel> SelectedinvoiceList = JsonConvert.DeserializeObject<List<InvoiceViewModel>>(invoice);
            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            foreach (InvoiceViewModel item in SelectedinvoiceList)
            {
                invoiceUdt.Add(new InvoiceUDT
                {
                    InvoiceId = item.InvoiceId,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);

            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _deliverymodel.getPCROPackingListData(shipmentId, hawbid, releaseorder_Guid, null, invoiceList);
            DataTable pckListLEFTDT = res1.Tables[0];
            DataTable pckListLEFTOutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            List<string> res = new List<string>();
            try
            {
                if (pckListRIGHTDT != null)
                {
                    duplicateDataDT = pckListRIGHTDT.AsEnumerable().Where(ra => SelectedpckListDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }
            }catch(Exception ex) {
                    Log.Error("Error : " + ex.Message);
                }
            if (duplicateDataDT == null)
            {
                if (pckListRIGHTDT == null)
                {
                    pckListRIGHTDT = SelectedpckListDT.Copy();
                }
                else
                {
                    pckListRIGHTDT.Merge(SelectedpckListDT);
                }
                try
                {
                    pckListLEFTOutDT = pckListLEFTDT.AsEnumerable().Where(ra => !pckListRIGHTDT.AsEnumerable().Any(rb => rb.Field<string>("barno") == ra.Field<string>("barno") && rb.Field<string>("boxmark") == ra.Field<string>("boxmark"))).CopyToDataTable();
                }catch(Exception ex) {
                        Log.Error("Error : " + ex.Message);
                    }

                res.Add(DataTableToJSONWithJSONNet(pckListLEFTOutDT));
                res.Add(DataTableToJSONWithJSONNet(pckListRIGHTDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }


            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult UploadRO_PC_Files()
        {
            try
            { 
            List<ReleaseOrderDocument> lstDocs = new List<ReleaseOrderDocument>();
            string FileName = "";
            string strFileType = "";
            HttpFileCollectionBase files = Request.Files;
            ReleaseOrderDocument obj = new ReleaseOrderDocument();
            for (int i = 0; i < files.Count; i++)
            {    
                HttpPostedFileBase file = files[i];
                string fname;
                if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                {
                    string[] testfiles = file.FileName.Split(new char[] { '\\' });
                    fname = testfiles[testfiles.Length - 1];
                }
                else
                {
                    //fname = DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName; //file.FileName; 
                    fname = file.FileName;
                    FileName = file.FileName;
                    strFileType = System.IO.Path.GetExtension(file.FileName).ToString().ToLower();
                }
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                fname = Path.Combine(path, (fname + strFileType));
                file.SaveAs(fname);
                obj.path = fname;
                obj.filename = FileName;
                obj.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                obj.document_type = (i == 0 ? "RO_Cancel" : "MISC");
                lstDocs.Add(new ReleaseOrderDocument
                {
                    filename = obj.filename,
                    path = obj.path,
                    document_type = obj.document_type
                });
            }
            var res = JsonConvert.SerializeObject(lstDocs);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult RO_Partial_Cancel()
        {
            try
            { 
            var dataa = Request.Form["dataa"];
            RelaseOrderCancelData obj = JsonConvert.DeserializeObject<RelaseOrderCancelData>(dataa);

            List<InvoiceUDT> invoiceUdt = new List<InvoiceUDT>();
            if (obj.invoiceList != null)
            {
                foreach (InvoiceViewModel item in obj.invoiceList)
                {
                    invoiceUdt.Add(new InvoiceUDT
                    {
                        InvoiceId = item.InvoiceId,
                        shipment_available_qty = item.AvailableQty,
                        shipment_available_weight = item.AvailableWeight,
                        ROQty = Convert.ToString(item.ROQty),
                        ROWeight = Convert.ToString(item.ROWeight),
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid
                    });
                }
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUdt);

            obj.Cancelheader.CreatedBy = Convert.ToInt16(SessionParam.UserID);
            var pcklist = _shipmentmodel.CreateDataTable(obj.pckList);
            if(pcklist != null)
            {
                pcklist.Columns.Remove("cancel_Guid");
            }
            
            var data = _deliverymodel.CancelPartialReleaseOrder(obj.Cancelheader, pcklist, obj.docs, invoiceList);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetPartialCancelRoData(string shipmentId, string hawbid, string releaseorder_Guid)
        {
            try
            {
            List<string> res = new List<string>();
            var obj = _deliverymodel.GetPartialCancelRoData( shipmentId,  hawbid,  releaseorder_Guid);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult PartialCancelRODoc(string document_type, string releaseorder_Guid)
        {
            try
            {
            List<string> res = new List<string>();
            var obj = _deliverymodel.PartialCancelRODoc(document_type, releaseorder_Guid);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult ROPackingListExcelUpload()
        {
            return PartialView("_ROPackingListExcelUpload");
        }
        public ActionResult DOPackingListExcelUpload()
        {
            return PartialView("_DoPackingExport");
        }

        //New Modal
        public ActionResult DeliveryCreationROInvoice(string ShipmentId)
        {
            ViewBag.ShipmentId = ShipmentId;
            return View();
        }
        public ActionResult DeliveryCreationShipmentInvoice(string ShipmentId)
        {
            ViewBag.ShipmentId = ShipmentId;
            return View();
        }
        //public ActionResult ChildReleaseReadForDO(string shipmentid_Guid, string releaseid_Guid, [DataSourceRequest] DataSourceRequest request)
        //{
        //    if (string.IsNullOrEmpty(releaseid_Guid))
        //    {
        //        releaseid_Guid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
        //    }
        //    return Json(GetInvoiceDetailsForDO(shipmentid_Guid, releaseid_Guid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}

        //private IEnumerable<ShipmentModel.Delivery.InvoiceViewModelForDO> GetInvoiceDetailsForDO(string shipmentid_Guid, string releaseid_Guid)
        //{
        //    //string branchid = SessionParam.User_BranchIDs;
        //    var invoiceList = _deliverymodel.GetInvoiceDetailsForDO(shipmentid_Guid, releaseid_Guid);
        //    return invoiceList.ToList();
        //}


        public JsonResult ChildReleaseReadForDO(string shipmentid_Guid, string releaseid_Guid)
        {
            try { 
            if (string.IsNullOrEmpty(releaseid_Guid))
            {
                releaseid_Guid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
            }
            string DO_Guid = "";
            if(!string.IsNullOrEmpty(TempData["Delivery_ID"].ToString()))
            {
                DO_Guid = TempData["Delivery_ID"].ToString();
                TempData.Keep("Delivery_ID");
            }
            else
            {
                TempData.Keep("Delivery_ID");
                DO_Guid = "00000000-0000-0000-0000-000000000000";
            }


            var invoiceList = _deliverymodel.GetInvoiceDetailsForDO(shipmentid_Guid, releaseid_Guid, DO_Guid);
            var jsonResult = Json(invoiceList, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult DOInvoiceChildDeliveryRead(string shipmentid_Guid, [DataSourceRequest] DataSourceRequest request)
        {
            try
            { 
            string DO_Guid = "";
            if (!string.IsNullOrEmpty(TempData["Delivery_ID"].ToString()))
            {
                DO_Guid = TempData["Delivery_ID"].ToString();
                TempData.Keep("Delivery_ID");
            }
            else
            {
                TempData.Keep("Delivery_ID");
                DO_Guid = "00000000-0000-0000-0000-000000000000";
            }

            return Json(GetDOInvoiceChildDeliveryRead(shipmentid_Guid, DO_Guid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        private IEnumerable<ShipmentModel.Delivery.InvoiceViewModelForDO> GetDOInvoiceChildDeliveryRead(string shipmentid_Guid, string DO_Guid)
        {
            var invoiceList = _deliverymodel.GetInvoiceDetailsForDOCCShipment(shipmentid_Guid, DO_Guid);
            return invoiceList.ToList();
        }

        public JsonResult GetEmployeesDetails(int branchId)
        {
            try
            {
                //int branchId = Convert.ToInt32(SessionParam.User_BranchIDs);
                List<string> res = new List<string>();
                string urlParameters = "?branchId=" + branchId;
                HttpClient client = new HttpClient();
                client.BaseAddress = new Uri(WebConfigurationManager.AppSettings["APIURL"].ToString() + "eRouting/GetEmployeesDetails");

                client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage response = client.GetAsync(urlParameters).Result;
                if (response.IsSuccessStatusCode)
                {
                    var dataObjects = response.Content.ReadAsStringAsync().Result;
                    //List<EmployeeModel> businessunits = JsonConvert.DeserializeObject<List<EmployeeModel>>(dataObjects);
                    //client.Dispose();
                    //EmployeeModel a = new EmployeeModel()
                    //{
                    //    employeeid = 0,
                    //    employeecode = 0,
                    //    employeename = ""
                    //};
                    //businessunits.Add(a);

                    //return Json(businessunits.Select(c => new { employeeid = c.employeeid, employeecode = c.employeecode, employeename = c.employeename }), JsonRequestBehavior.AllowGet);
                    //var res = JsonConvert.SerializeObject(dataObjects);
                    //DataSet data = JsonConvert.DeserializeObject<DataSet>(dataObjects);
                    //var data = ReadDataFromJson(dataObjects, XmlReadMode.InferTypedSchema);
                    List<EmployeeModel> data1 = JsonConvert.DeserializeObject<List<EmployeeModel>>(dataObjects);

                    DataTable dt = ConvertToDataTable(data1);
                    DataSet data = new DataSet();
                    data.Tables.Add(dt);
                    for (int i = 0; i < data.Tables.Count; i++)
                    {
                        res.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
                    }
                    return Json(res, JsonRequestBehavior.AllowGet);
                    //var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                    //jsonResult.MaxJsonLength = int.MaxValue;
                    //return jsonResult;
                }
                return Json("", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public DataTable ConvertToDataTable<T>(IList<T> data)
        {
            PropertyDescriptorCollection properties =
               TypeDescriptor.GetProperties(typeof(T));
            DataTable table = new DataTable();
            foreach (PropertyDescriptor prop in properties)
                table.Columns.Add(prop.Name, Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType);
            foreach (T item in data)
            {
                DataRow row = table.NewRow();
                foreach (PropertyDescriptor prop in properties)
                    row[prop.Name] = prop.GetValue(item) ?? DBNull.Value;
                table.Rows.Add(row);
            }
            return table;

        }

        [HttpPost]
        public JsonResult RORollBack(string ro_id, string status, string remark)
        {
            try
            { 
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid roid_Guid = new Guid(ro_id);

            if (status == "Save As Draft" || status == "Close" || status == "Cancel" || status == "Rejected" || status == "Open")
            {
                result = "RO STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (ro_id != "")
            {
                data = _deliverymodel.RORollBack(roid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "RO STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult ROCompleteRollBack(string ro_id, string status, string remark)
        {
            try
            { 
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid roid_Guid = new Guid(ro_id);

            if (status == "Save As Draft" || status == "Close" || status == "Cancel" || status == "Rejected")
            {
                result = "RO STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (ro_id != "")
            {
                data = _deliverymodel.CompleteRORollBack(roid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "RO STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public JsonResult DORollBack(string do_id, string status, string remark)
        {
            try
            { 
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid doid_Guid = new Guid(do_id);

            if (status == "Save As Draft" || status == "Close" || status == "Cancel" || status == "Rejected" || status == "Open")
            {
                result = "DO STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (do_id != "")
            {
                data = _deliverymodel.DORollBack(doid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "DO STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "BIN TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult DOCompleteRollBack(string do_id, string status, string remark)
        {
            try
            { 
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid doid_Guid = new Guid(do_id);

            if (status == "Save As Draft" || status == "Close" || status == "Cancel" || status == "Rejected")
            {
                result = "DO STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (do_id != "")
            {
                data = _deliverymodel.CompleteDORollBack(doid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "DO STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "BIN TRANSFER IS CREATED";
            }
            else if (data == "-1")
            {
                result = "CONTACT ADMIN";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult DeliveryCustomerCreation(string deliveryorder_Guid)
        {
            return View();
        }

        public ActionResult DeliveryOrdersByRO(string pagetype)
        {
            ViewBag.PageType = pagetype;
            return View();
        }

        //[HttpPost]
        //public JsonResult GetDeliveryOrdersByRO(string deliveryorder_Guid, [DataSourceRequest] DataSourceRequest request)
        //{
        //    string branchid = SessionParam.User_BranchIDs;
           
        //    var data = _deliverymodel.GetDeliveryOrdersByRO(deliveryorder_Guid);
        //    //var res = JsonConvert.SerializeObject(data);
        //    return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}
        public JsonResult GetDeliveryOrdersByRO(string releaseorder_Guid)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = _deliverymodel.GetDeliveryOrdersByRO(releaseorder_Guid);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetInterCityList()
        {
            try
            {
                var typelist = _deliverymodel.GetInterCityDataList();
                return Json(typelist.Select(c => new { CityId = c.CityId, CityName = c.CityName }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        //AnithaByval - Bring view button that should open RO packing list details - Dec2023
        public ActionResult ROPackingList(string ShipmentId, string ReleaseOrderId)
        {
            ViewBag.ShipmentId = ShipmentId;
            ViewBag.ReleaseOrderId = ReleaseOrderId;
            return View();
        }

        public ActionResult GetROPackingListDetailsInDO(string shipmentid_Guid, string ro_Guid)
        {
            try
            {
                DataSet data = _deliverymodel.GetROPackingListDetailsInDO(shipmentid_Guid, ro_Guid);

                var result = DataTableToJSONWithJSONNet(data.Tables[0]);
                //return Json(result, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        // DO Richemont
        public ActionResult DeliveryIndexRichemont()
        {
            TempData["Deliverystatusid"] = ShipmentModel.Enum.Dostatusenum.Open;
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
            return View();
        }

        public JsonResult GetBilltoCustomerList()
        {
            var coGroup = _deliverymodel.GetBillToCustomerCodeList();

            return Json(coGroup
                .Select(c => new
                {
                    guid = c.guid,
                    Customer_Group_Code = c.Customer_Group_Code
                })
                .OrderBy(c => c.Customer_Group_Code),
                JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeliveryCreationRechemont(string id)
        {
            ViewBag.response = id;
            if (id == null || id == "")
            {
                TempData["Delivery_ID"] = "";
            }
            else
            {
                TempData["Delivery_ID"] = id;
            }

            return View();
        }
        [HttpPost]
        public JsonResult GetDummyDOData(int ShipmentCategory)
        {
            var dummyData = Enumerable.Range(1, 10).Select(i => new ShipmentModel.Delivery.DoCreation_Viewmodel
            {
                mawbno = "MAWB-" + i,
                ConsigneeName = "Consignee " + i,
                NetWeight = 100 + i,
                NetQty = 10 + i,
                Commodity = "Commodity " + i,
                branchname = "Branch " + i
            }).ToList();

            return Json(new { Data = dummyData }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Status_DeliveryOrderRichemont()
        {
            return View();
        }
        public ActionResult DeliveryCreationlistRechemont([DataSourceRequest] DataSourceRequest request, string Billtocustomer, string branch, string fromdate, string todate)
        {
            var deliverylist = GetDeliveryCreationlistRichemont(Billtocustomer, branch, fromdate, todate);
            var jsonResult = Json(deliverylist.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        private IEnumerable<ShipmentModel.Delivery.DoCreation_Viewmodel> GetDeliveryCreationlistRichemont(string Billtocustomer, string branch, string fromdate, string todate)
        {
            try
            {
                string delivery_Id = "00000000-0000-0000-0000-000000000000";
                string branchid = SessionParam.User_BranchIDs;
                var deliverylist = _deliverymodel.GetDo_orderCreationListRichemont(branchid, delivery_Id, Billtocustomer, branch, fromdate, todate);
                return deliverylist.ToList();
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult SearchDO_Richemont(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                string branchid = SessionParam.User_BranchIDs;
                if (string.IsNullOrEmpty(mawbno))
                {
                    mawbno = "";
                }
                if (DeliveredFromDate != "" && DeliveredFromDate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredFromDate = dt.ToString("MM/dd/yyyy");
                }
                if (DeliveredTodate != "" && DeliveredTodate != null)
                {
                    DateTime dt = Convert.ToDateTime(DeliveredTodate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    DeliveredTodate = dt.ToString("MM/dd/yyyy");
                }
                var data = _deliverymodel.Get_SearchDeliveryOrderListRichemont(statusearch, mawbno, Shipper, Consignee, Branch, DeliveredFromDate, DeliveredTodate);
                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }


        [HttpPost]
        public JsonResult InsertDeliveryOrderRichemont(DeliveryOrderRichemont model, List<DeliveryUDTModel> gridData)
        {
            try
            {
                DeliveryOrderRichemont objdo = new DeliveryOrderRichemont();

                objdo.DeliveryGuid = model.DeliveryGuid;
                objdo.deliveryto_Guid = model.deliveryto_Guid;
                objdo.deliveryDate = model.deliveryDate;
                objdo.deliverytype_Guid = model.deliverytype_Guid;
                objdo.authPerson = model.authPerson;
                objdo.deliveryOrderQty = model.deliveryOrderQty;
                objdo.doNumber = model.doNumber;
                objdo.isInterCityDelivery = model.isInterCityDelivery;
                objdo.interCity = model.interCity;
                objdo.doInvoiceValue = model.doInvoiceValue;
                objdo.remarks = model.remarks;
                objdo.statusid = model.statusid;
                objdo.billtocustomerid = model.billtocustomerid;
                objdo.branchid = model.branchid;
                objdo.deliveryorderweight = model.deliveryorderweight;

                DataTable dt = new DataTable();

                dt.Columns.Add("shipmentid", typeof(Guid));
                dt.Columns.Add("shipmentinvoiceid", typeof(Guid));
                dt.Columns.Add("DocketNo", typeof(string));
                dt.Columns.Add("Invoiceno", typeof(string));
                dt.Columns.Add("invoicedate", typeof(DateTime));
                dt.Columns.Add("consignee_customer_Guid", typeof(Guid));
                dt.Columns.Add("noofboxes", typeof(int));
                dt.Columns.Add("commodity_Guid", typeof(Guid));
                dt.Columns.Add("netweight", typeof(decimal));
                dt.Columns.Add("branchid", typeof(int));
                // dt.Columns.Add("commodity", typeof(int));

                foreach (var item in gridData)
                {
                    dt.Rows.Add(
                        item.shipmentid,
                        item.shipmentinvoiceid,
                        item.DocketNo,
                        item.Invoiceno,
                        item.Invoicedate,
                        item.consignee_customer_Guid,
                        item.noofboxes,
                        item.commodity_Guid,
                        item.netweight,
                        item.branchid
                    );
                }

                var res = _deliverymodel.InsertDeliveryOrderRichemont(objdo, dt);

                return Json(new
                {
                    Status = res["Status"],
                    Message = res["Message"],
                    DeliveryGuid = res["DeliveryGuid"]
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);

                return Json(new
                {
                    Status = "Failed",
                    Message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDelivery_Richemont(string DO_Guid)
        {
            try
            {
                List<string> list = new List<string>();
                var res = _deliverymodel.GetDelivery_Richemont(DO_Guid);
                for (int i = 0; i < res.Tables.Count; i++)
                {
                    list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
                }
                //return Json(list, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult DeliveryChallan(string DeliveryOrderGuid)
        {
            try
            {
                ReportViewer rptViewer = new ReportViewer();
                // ProcessingMode will be Either Remote or Local  
                rptViewer.ProcessingMode = ProcessingMode.Remote;
                rptViewer.SizeToReportContent = true;
                rptViewer.ZoomMode = ZoomMode.PageWidth;
                rptViewer.Width = Unit.Percentage(100);
                rptViewer.Height = Unit.Percentage(100);
                rptViewer.AsyncRendering = false;
                rptViewer.ShowPrintButton = true;
                rptViewer.ShowParameterPrompts = false;
                string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
                string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
                string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
                IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);
                rptViewer.ServerReport.ReportServerCredentials = irsc;
                rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
                rptViewer.ServerReport.ReportPath = "/DeliveryChallanForDO_Richemont";
                TempData["DeliveryOrderGuid"] = DeliveryOrderGuid;
                string ParentId = TempData.Peek("DeliveryOrderGuid").ToString();
                ReportParameter[] Param = new ReportParameter[1];
                Param[0] = new ReportParameter("DeliveryOrderGuid", ParentId);
                rptViewer.ServerReport.SetParameters(Param);
                ViewBag.ReportViewer = rptViewer;
                return View();
            }
            catch (Exception ex)
            {
                //Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        //public ActionResult DeliveryChallan(string Combine_Tracking_No, string parentShipmentGuid)
        //{
        //    try
        //    {
        //        ReportViewer rptViewer = new ReportViewer();
        //        // ProcessingMode will be Either Remote or Local  
        //        rptViewer.ProcessingMode = ProcessingMode.Remote;
        //        rptViewer.SizeToReportContent = true;
        //        rptViewer.ZoomMode = ZoomMode.PageWidth;
        //        rptViewer.Width = Unit.Percentage(100);
        //        rptViewer.Height = Unit.Percentage(100);
        //        rptViewer.AsyncRendering = false;
        //        rptViewer.ShowPrintButton = true;
        //        rptViewer.ShowParameterPrompts = false;
        //        string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
        //        string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
        //        string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
        //        IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);
        //        rptViewer.ServerReport.ReportServerCredentials = irsc;
        //        rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
        //        rptViewer.ServerReport.ReportPath = "/deliveryChallanForRichemont";
        //        // rptViewer.ServerReport.ReportPath = "/Untitled";
        //        TempData["Combine_Tracking_No"] = Combine_Tracking_No;
        //        TempData["ParentShipmentId"] = parentShipmentGuid;
        //        string TrackingNo = TempData.Peek("Combine_Tracking_No").ToString();
        //        string ParentId = TempData.Peek("ParentShipmentId").ToString();
        //        //string ReportId = "15419203-3E97-4A7C-B4C0-8FEA5311DF90";
        //        ReportParameter[] Param = new ReportParameter[2];
        //        Param[0] = new ReportParameter("Combine_Tracking_No", TrackingNo);
        //        Param[1] = new ReportParameter("parent_shipment_guid", ParentId);
        //        rptViewer.ServerReport.SetParameters(Param);
        //        //rptViewer.ServerReport.Refresh();
        //        ViewBag.ReportViewer = rptViewer;
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log.Error("Error : " + ex.Message);
        //        return null;
        //    }
        //}

        [HttpPost]
        public JsonResult InsertTrackingStatusRichemont(DeliveryTrackingModel model)
        {
            try
            {
                model.AddedBy = SessionParam.UserID.ToString();

                var result = _deliverymodel.InsertTrackingStatusRichemont(model);

                if (result == "Success")
                {
                    return Json(new { success = true, message = "Saved successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Save failed" });
                }
            }
            catch (Exception ex)
            {
                return Json("Error");
            }
        }

        [HttpPost]
        public JsonResult OutStatusRichemont(string deliveryorder)
        {
            var data = _deliverymodel.OutStatusRichemont(deliveryorder);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult GetDeliveryOutDocumentRichemont(string deliveryId)
        {
            try
            {
                var obj = _deliverymodel.GetDeliveryDocRichemontBAL(deliveryId);
                var jsonResult = Json(obj, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult RollBackTrackingStatusRichemont(string deliveryorder, int statusid)
        {
            try
            {
                string result = "";
                var data = "";
                Guid deliveryorder_Guid = new Guid(deliveryorder);
                if (deliveryorder != "")
                {
                    data = _deliverymodel.RollBackTrackingRichemont(deliveryorder_Guid, statusid);
                }
                if (data == "0")
                {
                    result = "SUCCESSFULLY ROLLBACKED";
                }
                //return Json(result, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public JsonResult GetAuthorization_Richemont()
        {
            try
            {

                var res = _deliverymodel.GetAuthorization_Richemont();
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
    }
}