using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using ShipmentModel.Delivery;
using ShipmentModel.Enum;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.VaultTransfer;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using WMS.CustomAuthentication;
using WMS.Models;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class TransferController : Controller
    {

        public TransferDataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        TransferDataInfo _transfermodel = new TransferDataInfo();

        public TransferController()
        {
            _transfermodel = new TransferDataInfo();
        }

        [NoDirectAccessAttribute]
        public ActionResult VaultOut()
        {
            TempData["VTOpenstatusid"] = ShipmentModel.Enum.VaultTransferStatus.Open;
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
        //public ActionResult VaultOutNewRequest(string id)
        //{
        //    ReportViewer reportViewer = getTransferChallan();
        //    ViewBag.response = id;
        //    ViewBag.ReportViewer = reportViewer;
        //    Dynamicdropdown obj = new Dynamicdropdown();
        //    obj.ModeTransfers = obj.ModeTransferss.ToList();
        //    VaultTransferShipmentHeader v = new VaultTransferShipmentHeader();
        //    v.ModeTransfers = obj.ModeTransfers;
        //    return View(v);
        //}
        public ActionResult VaultOutNewRequest(string id)
        {
            ReportViewer reportViewer = getTransferChallan();
            ViewBag.response = id;
            ViewBag.ReportViewer = reportViewer;
            Dynamicdropdown obj = new Dynamicdropdown();
            obj.ModeTransfers = obj.ModeTransferss.ToList();
            VaultTransferShipmentHeader v = new VaultTransferShipmentHeader();
            v.ModeTransfers = obj.ModeTransfers;
            return View(v);
        }
        public ActionResult OpenVTChidModal(Guid ShipmentId, Guid transtoshipmentid)
        {
            ViewData["ShipmentId"] = (System.Guid)(ShipmentId);
            ViewData["TransferId"] = (System.Guid)(transtoshipmentid);
            return View();
        }

        private ReportViewer getTransferChallan()
        {
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.SizeToReportContent = true;
            reportViewer.ShowPrintButton = true;
            reportViewer.ZoomMode = ZoomMode.PageWidth;
            reportViewer.Width = Unit.Percentage(99);
            reportViewer.Height = Unit.Pixel(1000);
            DataSet ds = new DataSet();

            var connectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

            SqlConnection conx = new SqlConnection(connectionString);
            SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM TblCommodity", conx);

            adp.Fill(ds);
            reportViewer.LocalReport.ReportPath = Request.MapPath(Request.ApplicationPath) + @"\DeliveryChallan\Transfer.rdl";
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", ds.Tables[0]));
            return reportViewer;
        }

        //rupali 30-04-2018 code
        public ActionResult MyVaultShipment([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetVaultShipment().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        //get shipment for Vault Transfer
        public IEnumerable<ShipmentForVaultTransfer> GetVaultShipment()
        {
            var branchid = SessionParam.User_BranchIDs;
            var data = _transfermodel.getShipmentForVaultTransfer(branchid);
            return data;
        }
        public ActionResult VaultOutOpenDetail()
        {
            ReportViewer reportViewer = getTransferChallan();
            ViewBag.ReportViewer = reportViewer;
            return View();
        }
        public JsonResult GetVehicleNo()
        {
            var coGroup = _transfermodel.GetVehicleNo();

            return Json(coGroup.Select(c => new { vehicleid = c.vehicleid, vehicleno = c.vehicleno }), JsonRequestBehavior.AllowGet);
        }

        public ActionResult InsertVaultTransferHeader(VaultTransferShipmentHeader obj, List<VaultTransferROData> rodata)
        {

            DataTable RoTable = _shipmentmodel.CreateDataTable(rodata);
            obj.createdby = Convert.ToInt16(SessionParam.UserID);
            var res = _transfermodel.InsertVaultTransferHeader(obj, RoTable);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult UpdateVaultTransferHeader(VaultTransferShipmentHeader obj, List<VaultTransferROData> rodata)
        {
            DataTable RoTable = _shipmentmodel.CreateDataTable(rodata);
            obj.createdby = Convert.ToInt16(SessionParam.UserID);
            var res = _transfermodel.UpdateVaultTransferHeader(obj, RoTable);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult GetTransferFromVault(int shipmentbranchid)
        {
            try
            {
                string userbranchids = SessionParam.User_BranchIDs;
                string vaultcheck = "IN";
                var coGroup = _transfermodel.GetTransferVault(userbranchids, shipmentbranchid, vaultcheck);
                return Json(coGroup.Select(c => new { Vault_Guid = c.Vault_Guid, Name = c.Name }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetTransferTOVault(int shipmentbranchid)
        {
            try
            {
                string userbranchids = SessionParam.User_BranchIDs;
                string vaultcheck = "NOT IN";
                var coGroup = _transfermodel.GetTransferVault(userbranchids, shipmentbranchid, vaultcheck);
                return Json(coGroup.Select(c => new { Vault_Guid = c.Vault_Guid, Name = c.Name }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return null;
            }
        }
        [HttpPost]
        public JsonResult MyVaultPackinglist(string transfromshipmentid, string transfromhawbid, string bartype, string transtoshipmentid, string transtohawbid)
        {
            List<string> list = new List<string>();
            var res = _transfermodel.getVaultPackingListData(transfromshipmentid, transfromhawbid, bartype, transtoshipmentid, transtohawbid);
            for (int i = 0; i < res.Tables.Count; i++)
            {
                list.Add(DataTableToJSONWithJSONNet(res.Tables[i]));
            }
            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult MyVaultPackinglist_Read([DataSourceRequest] DataSourceRequest request, string transfromshipmentid, string transfromhawbid, string bartype, string transtoshipmentid, string transtohawbid)
        {
            return Json(MyVaultPackinglist(transfromshipmentid, transfromhawbid, bartype, transtoshipmentid, transtohawbid), JsonRequestBehavior.AllowGet);
        }

        public ActionResult InsertVaultTransferPackingList()
        {
            var dataa = Request.Form["obj"];
            List<VaultTransferPackingList> obj = JsonConvert.DeserializeObject<List<VaultTransferPackingList>>(dataa);

            var dataaro = Request.Form["objro"];
            List<ReleaseOrderPackingList> objro = JsonConvert.DeserializeObject<List<ReleaseOrderPackingList>>(dataaro);

            string transferfromshipmentid = Request.Form["transferfromshipmentid"]; ;
            string transferfromHawbid = Request.Form["transferfromHawbid"];

            string transferToshipmentid = Request.Form["transferToshipmentid"]; ;
            string transferToHawbid = Request.Form["transferToHawbid"];

            int userid = Convert.ToInt16(SessionParam.UserID);//session userid
            var dt = _shipmentmodel.CreateDataTable(obj);
            dt.Columns.Remove("dbStatus");
            dt.Columns.Remove("shipmentid_Guid");
            dt.Columns.Remove("vaulttransfer_Guid");
            dt.Columns.Remove("hawbid_Guid");
            dt.Columns.Remove("Barname");
            dt.Columns.Remove("Code");
            dt.Columns.Remove("statusid");
            dt.Columns.Remove("RO_NO");

            var dtro = _shipmentmodel.CreateDataTable(objro);

            foreach (DataRow row in dt.Rows)
            {
                foreach (DataColumn column in dt.Columns)
                {
                    if (column.ColumnName == "Transfer_From_Shipment_Guid")
                    {
                        row.SetField(column, new Guid(transferfromshipmentid));
                    }
                    if (column.ColumnName == "Transfer_To_Shipment_Guid")
                    {
                        row.SetField(column, new Guid(transferToshipmentid));
                    }
                    if (column.ColumnName == "Transfer_From_HAWB_Guid")
                    {
                        row.SetField(column, new Guid(transferfromHawbid));
                    }
                    if (column.ColumnName == "Transfer_To_HAWB_Guid")
                    {
                        row.SetField(column, new Guid(transferToHawbid));
                    }
                }
            }
            var data = _transfermodel.InsertVaultTransferPackingList(new Guid(transferfromshipmentid), new Guid(transferfromHawbid), new Guid(transferToshipmentid), new Guid(transferToHawbid), dt, dtro, userid);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

            //List<VaultTransferPackingList> lst = new List<VaultTransferPackingList>();
            //if (data == 0)
            //{
            //    foreach (var i in obj)
            //    {
            //        lst.Add(new VaultTransferPackingList()
            //        {
            //            barno = i.barno,
            //            boxmark = i.boxmark,
            //            Transfer_To_PackingList_Guid = i.Transfer_To_PackingList_Guid,
            //            brand = i.brand,
            //            dbStatus = "inserted",
            //            fineness = i.fineness,
            //            hawbid_Guid = i.hawbid_Guid,
            //            Transfer_From_PackingList_Guid = i.Transfer_From_PackingList_Guid,
            //            shipmentid_Guid = i.shipmentid_Guid,
            //            statusid = 2,
            //            weight = i.weight,
            //            weight_UOM_Guid = i.weight_UOM_Guid,
            //            action = "UPDATE"
            //        });
            //    }
            //    return Json(lst, JsonRequestBehavior.AllowGet);
            //}
            //foreach (var i in obj)
            //{
            //    lst.Add(new VaultTransferPackingList()
            //    {
            //        barno = i.barno,
            //        boxmark = i.boxmark,
            //        Transfer_To_PackingList_Guid = i.Transfer_To_PackingList_Guid,
            //        brand = i.brand,
            //        dbStatus = "",
            //        fineness = i.fineness,
            //        hawbid_Guid = i.hawbid_Guid,
            //        Transfer_From_PackingList_Guid = i.Transfer_From_PackingList_Guid,
            //        shipmentid_Guid = i.shipmentid_Guid,
            //        statusid = 2,
            //        weight = i.weight,
            //        weight_UOM_Guid = i.weight_UOM_Guid,
            //        action = "NEW"
            //    });
            //}
            //return Json(lst, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SearchVault_Status(VaultTransferSearch obj)
        {
            if (string.IsNullOrEmpty(obj.Mawbno))
            {
                obj.Mawbno = "";
            }
            if (string.IsNullOrEmpty(obj.Branchid))
            {
                obj.Branchid = SessionParam.User_BranchIDs;
            }
            var data = _transfermodel.Search_VaultStatus(obj);
            var res = JsonConvert.SerializeObject(data);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        //public JsonResult SearchVault_Status(VaultTransferSearch obj)
        //{
        //    if (string.IsNullOrEmpty(obj.Mawbno))
        //    {
        //        obj.Mawbno = "";
        //    }
        //    if (string.IsNullOrEmpty(obj.Branchid))
        //    {
        //        obj.Branchid = SessionParam.User_BranchIDs;
        //    }
        //    if (obj.VaultFromDate != "" && obj.VaultFromDate != null)
        //    {
        //        DateTime dt = Convert.ToDateTime(obj.VaultFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        obj.VaultFromDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    if (obj.VaultToDate != "" && obj.VaultToDate != null)
        //    {
        //        DateTime dt = Convert.ToDateTime(obj.VaultToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        obj.VaultToDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    var data = _transfermodel.Search_VaultStatus(obj);
        //    var res = JsonConvert.SerializeObject(data);
        //    //return Json(res, JsonRequestBehavior.AllowGet);
        //    var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
        //    jsonResult.MaxJsonLength = int.MaxValue;
        //    return jsonResult;
        //}

        private IEnumerable<VaultTransferListModel> GetVaultList(string statusId)
        {
            try
            {
                var branchid = SessionParam.User_BranchIDs;
                var data = _transfermodel.GetVaultList(branchid, statusId);
                var res = JsonConvert.SerializeObject(data);
                return data;
            }
            catch (Exception)
            {
                return null;
            }
        }
         public JsonResult GetBranch_DOM()
        {
            var coGroup = _transfermodel.GetBranch_DOM();

            return Json(coGroup.Select(c => new { branchid = c.branchid, branchname = c.branchname }), JsonRequestBehavior.AllowGet);
        }
        public ActionResult VaultOut_Read(string statusId, [DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetVaultList(statusId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        /*----Careted By: Snehal Pawar  Date: 28 March 2022  ----*/
        public JsonResult GetCurrentVaultList(CurrentVaultTransferListModel obj)
        {

            //if (string.IsNullOrEmpty(obj.Branchid))
            //{
            //    obj.Branchid = SessionParam.User_BranchIDs;


            //}
            var data = _transfermodel.GetCurrentVaultList(obj);
            var res = JsonConvert.SerializeObject(data);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //Added By Priyanka

        public JsonResult InsertblankCurrentVaultList()
        {
            try
            {
                var dataa = Request.Form["data"];
                List<CompleteEOD_UDT> obj = JsonConvert.DeserializeObject<List<CompleteEOD_UDT>>(dataa);
                int branchId = Convert.ToInt32(Request.Form["BranchId"]);
                string branchName = Request.Form["BranchName"];
                string edoDate = Request.Form["EodDate"];

                int userid = Convert.ToInt32(SessionParam.UserID);
                var dt = _shipmentmodel.CreateDataTable(obj);
                var data = _transfermodel.InsertblankCurrentVaultList(dt, branchId, branchName, edoDate, userid);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                // Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }

        }


        /*----Careted By: Snehal Pawar  Date: 5 April 2022  ----*/
        public ActionResult Excel_Export_Save(string contentType, string base64, string fileName)
        {
            var fileContents = Convert.FromBase64String(base64);

            return File(fileContents, contentType, fileName);
        }
        public JsonResult InsertCurrentVaultList()
        {
            try
            {
                var dataa = Request.Form["data"];
                List<CompleteEOD_UDT> obj = JsonConvert.DeserializeObject<List<CompleteEOD_UDT>>(dataa);
                int branchId = Convert.ToInt32(Request.Form["BranchId"]);
                string branchName = Request.Form["BranchName"];
                string edoDate = Request.Form["EodDate"];

                int userid = Convert.ToInt32(SessionParam.UserID);
                var dt = _shipmentmodel.CreateDataTable(obj);
                var data = _transfermodel.InsertCurrentVaultList(dt, branchId, branchName, edoDate, userid);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                // Log.Error("Error : " + ex.Message);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }

        }

        /*----Careted By: Snehal Pawar  Date: 28 March 2022  ----*/
        public ActionResult CurrentVaultOutView()
        {
            TempData["VTOpenstatusid"] = ShipmentModel.Enum.VaultTransferStatus.Open;
            var res = GetTableCount();
            ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
            ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
            ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
            ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
            ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
            ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            return View();
        }
        public JsonResult InsertVaultDocument(TblShipmentDocument obj)
        {
            ShipmentModel.ShipDetailModel.TblShipmentDocument filelist = new TblShipmentDocument();
            List<ShipmentModel.ShipDetailModel.TblShipmentDocument> shipfilelist = new List<TblShipmentDocument>();
            string FileName = "";
            string fileextension = "";
            string fname;
            HttpFileCollectionBase files = Request.Files;
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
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
                // string path = Server.MapPath("~/App_Data/");
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                // Get the complete folder path and store the file inside it.    
                fname = Path.Combine(path, fname);
                filelist.document_type = dtdoc.Rows[i].Field<string>(0); //obj.document_type;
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

                filelist.shipmentid_Guid = (System.Guid)(obj.shipmentid_Guid);
                filelist.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                var res = _transfermodel.InsertVaulDocument(filelist);
                file.SaveAs(fname);
                shipfilelist.Add(new TblShipmentDocument
                {
                    document_type = filelist.document_type,
                    filename = filelist.filename,
                    remarks = filelist.remarks
                });
            }
            var ress = JsonConvert.SerializeObject(shipfilelist);
            //return Json(ress, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

            //return 0;
        }

        public FileResult Vault_DcoDownload(string Filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];

            return File(new FileStream(path + "\\" + Filename, FileMode.Open), "multipart/form-data", Filename);
        }

        [HttpPost]
        public ActionResult getVaultTransferDetails(string shipmentID)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _transfermodel.GetVaultDetailForEDIT(shipmentID);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public ActionResult GetVaultTransferDocument(string shipmentId)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = _transfermodel.GetVaultTransferDocumentBAL(shipmentId);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception)
            {

                return null;
            }
        }
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        public JsonResult saveVaultCommonData()
        {
            var dataa = Request.Form["data"];
            VaultCommonData obj = JsonConvert.DeserializeObject<VaultCommonData>(dataa);
            obj.header.createdby = Convert.ToInt16(SessionParam.UserID);
            obj.header.branchid = SessionParam.User_BranchIDs;
            DataTable RoTable = _shipmentmodel.CreateDataTable(obj.rodata);
            var pcklist = _shipmentmodel.CreateDataTable(obj.pckList);
            var pcklist1 = _shipmentmodel.CreateDataTable(obj.pckList1);
            if (pcklist != null)
            {
                pcklist.Columns.Remove("dbStatus");
                pcklist.Columns.Remove("shipmentid_Guid");
                pcklist.Columns.Remove("vaulttransfer_Guid");
                pcklist.Columns.Remove("hawbid_Guid");
                pcklist.Columns.Remove("Barname");
                pcklist.Columns.Remove("Code");
                pcklist.Columns.Remove("statusid");
                pcklist.Columns.Remove("RO_NO");
            }
            var data = _transfermodel.saveVaultCommonData(obj.header, pcklist, pcklist1, RoTable);
            //var res = JsonConvert.SerializeObject(data);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        [HttpPost]
        public JsonResult VaultTransferCancel(string shipmentId)
        {
            string result = "";
            var data = _transfermodel.VaultTransferCancel(shipmentId, 1);
            if (data == "0")
            {
                result = "RECORD CANCEL SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT ALREADY CLOSED";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult ShipmentVaultTransferCancel(string shipmentId, string CancelRemark)
        {
            string result = "";
            var data = _transfermodel.ShipmentVaultTransferCancel(shipmentId, CancelRemark, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "SUCCESSFULLY REJECTED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT ALREADY CLOSED";
            }
            else if (data == "-3")
            {
                result = "Release Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-4")
            {
                result = "Delivery Order Is Created, Cannot Cancel Shipment";
            }
            else if (data == "-5")
            {
                result = "Vault Transfer Is Created, Cannot Cancel Shipment";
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
        [HttpPost]
        public JsonResult VaultTransferapproved(string shipmentId)
        {
            string result = "";
            var data = _transfermodel.VaultTransferapproved(shipmentId, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD APPROVED SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Please contact admin";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult VaultTransferRollBack(string shipment_id, int fromstatusid, string remark)
        {
            string result = "";
            int tostatusid = 0;
            if (fromstatusid == VaultTransferStatus.Open || fromstatusid == VaultTransferStatus.Close || fromstatusid == VaultTransferStatus.Cancel)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
            }
            else if (fromstatusid == VaultTransferStatus.Ready)
            {
                tostatusid = VaultTransferStatus.Open;
            }
            else if (fromstatusid == VaultTransferStatus.VaultOut)
            {
                tostatusid = VaultTransferStatus.Ready;
            }
            else if (fromstatusid == VaultTransferStatus.InTransit)
            {
                tostatusid = VaultTransferStatus.VaultOut;
            }
            else if (fromstatusid == VaultTransferStatus.ArrivedAtBranch)
            {
                tostatusid = VaultTransferStatus.InTransit;
            }
            else if (fromstatusid == VaultTransferStatus.QualityCheck)
            {
                tostatusid = VaultTransferStatus.ArrivedAtBranch;
            }
            else if (fromstatusid == VaultTransferStatus.VaultIn)
            {
                tostatusid = VaultTransferStatus.QualityCheck;
            }
            else if (fromstatusid == VaultTransferStatus.Requested)
            {
                tostatusid = VaultTransferStatus.SaveAsDraft;
            }
            else
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            var data = "";
            if (tostatusid != 0)
            {
                data = _transfermodel.VaultTransferRollback(shipment_id, fromstatusid, tostatusid, 1, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT Transfer IS CREATED";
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

        [HttpPost]
        public JsonResult VaultTransferCompleteRollBack(string shipment_id, int fromstatusid, string remark)
        {
            string result = "";
            int tostatusid = 0;
            if (fromstatusid == VaultTransferStatus.Close || fromstatusid == VaultTransferStatus.Cancel)
            {
                result = "SHIPMENT STATUS NOT ROLLBACK ON THIS STATUS";
            }
            tostatusid = VaultTransferStatus.SaveAsDraft;

            var data = "";
            if (tostatusid != 0)
            {
                data = _transfermodel.VaultTransferCompleteRollBack(shipment_id, fromstatusid, tostatusid, 1, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "SHIPMENT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "RELEASE ORDER IS CREATED";
            }
            else if (data == "-4")
            {
                result = "DELIVERY ORDER IS CREATED";
            }
            else if (data == "-5")
            {
                result = "VAULT Transfer IS CREATED";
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

        #region OwnerShip
        [NoDirectAccessAttribute]
        public ActionResult OwnerShip()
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
            return View();
        }
        [HttpGet]
        public DataSet GetTableCount()
        {
            var res = _transfermodel.GetTableCount();
            return res;
        }

        public ActionResult OwnershipNewRequest(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public ActionResult ShipmentOwnerChange([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetOwnerchangeShipment().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        //get shipment for Ownership Change
        public IEnumerable<OwnerChangeShipment> GetOwnerchangeShipment()
        {
            // Guid id = new Guid(shipmentId);
            var branchid = SessionParam.User_BranchIDs;
            var data = _transfermodel.getOwnerchangeShipment(branchid);
            //if (shipmentId == "")
            //{
            return data;
            //}
            //else
            //{
            //return data.Where(c => c.shipmentid_Guid == new Guid(shipmentId));
            //}
        }

        public JsonResult VaultTransferPackingListCheck()
        {

            var SelectedpckList1 = Request.Form["SelectedpckList"];
            var pckListRIGHT1 = Request.Form["pckListRIGHT"];
            string transfromshipmentid = Request.Form["transfromshipmentid"];
            string transfromhawbid = Request.Form["transfromhawbid"];
            string bartype = Request.Form["bartype"];
            string transtoshipmentid = Request.Form["transtoshipmentid"];
            string transtohawbid = Request.Form["transtohawbid"];


            List<VaultMovePackingList> SelectedpckList = JsonConvert.DeserializeObject<List<VaultMovePackingList>>(SelectedpckList1);
            List<VaultMovePackingList> pckListRIGHT = JsonConvert.DeserializeObject<List<VaultMovePackingList>>(pckListRIGHT1);

            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _transfermodel.getVaultPackingListData(transfromshipmentid, transfromhawbid, bartype, transtoshipmentid, transtohawbid);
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


        public JsonResult VaultReversePackingListCheck()
        {

            var SelectedpckList1 = Request.Form["SelectedpckList"];
            var pckListLEFT1 = Request.Form["pckListLEFT"];
            var pckListRIGHT1 = Request.Form["pckListRIGHT"];

            List<VaultMovePackingList> SelectedpckList = JsonConvert.DeserializeObject<List<VaultMovePackingList>>(SelectedpckList1);
            List<VaultMovePackingList> pckListLEFT = JsonConvert.DeserializeObject<List<VaultMovePackingList>>(pckListLEFT1);
            List<VaultMovePackingList> pckListRIGHT = JsonConvert.DeserializeObject<List<VaultMovePackingList>>(pckListRIGHT1);

            List<string> list = new List<string>();
            List<VaultMovePackingList> OOut = new List<VaultMovePackingList>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListLEFTDT = _shipmentmodel.CreateDataTable(pckListLEFT);
            DataTable duplicateDataDT = new DataTable();

            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);

            duplicateDataDT = null;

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
        
        //Inser Docs Ownership Change request
        public JsonResult InsertOwnerDocument(TblShipmentDocument obj, HttpPostedFileBase file1)
        {
            ShipmentModel.ShipDetailModel.TblShipmentDocument filelist = new TblShipmentDocument();
            List<ShipmentModel.ShipDetailModel.TblShipmentDocument> shipfilelist = new List<TblShipmentDocument>();
            string FileName = "";
            string fileextension = "";
            string fname;
            string docTypesNew = Request.Form["docTypes"];
            DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);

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

                // string path = Server.MapPath("~/App_Data/");
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                // Get the complete folder path and store the file inside it.    
                fname = Path.Combine(path, fname);
                //filelist.document_type = obj.document_type;
                filelist.document_type = dtdoc.Rows[i].Field<string>(0);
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

                filelist.shipmentid_Guid = (System.Guid)(obj.shipmentid_Guid);
                filelist.CreatedBy = Convert.ToInt16(SessionParam.UserID);
                var res = _transfermodel.InsertOwnerDocument(filelist);
                file.SaveAs(fname);
                shipfilelist.Add(new TblShipmentDocument
                {
                    document_type = filelist.document_type,
                    filename = filelist.filename,
                    remarks = filelist.remarks
                });
            }
            var ress = JsonConvert.SerializeObject(shipfilelist);
            //return Json(ress, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
            //return 0;
        }

        //Ownership Creation Details for grid
        private IEnumerable<OwnerChangeShipment> GetOwnershipChangeList(OwnerShipSearch ownerShipSearch)
        {
            var data = _transfermodel.GetOwnershipChangeList(ownerShipSearch);
            var res = JsonConvert.SerializeObject(data);
            return data;
        }

        public ActionResult OwnershipChange_Read(OwnerShipSearch ownerShipSearch, [DataSourceRequest] DataSourceRequest request)
        {
            if (string.IsNullOrEmpty(ownerShipSearch.Mawbno))
            {
                ownerShipSearch.Mawbno = "";
            }
            return Json(GetOwnershipChangeList(ownerShipSearch).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        //Get status list for status dropdownlist 
        public JsonResult GetStatuslist(int parentid)
        {
            var coGroup = _transfermodel.GetStatuslist(parentid);

            return Json(coGroup.Select(c => new { statusid = c.statusid, statusname = c.statusname }), JsonRequestBehavior.AllowGet);
        }

        //Get status list for status dropdownlist 
        public JsonResult GetBranch()
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = _transfermodel.GetBranch(BranchId);
            coGroup = coGroup.OrderBy(o => o.branchname.Trim()).ToList();
            return Json(coGroup.Select(c => new { branchid = c.branchid, branchname = c.branchname }), JsonRequestBehavior.AllowGet);
        }
        #endregion

        //Get Search List and Bind OwnerShip Chnage Grid
        [HttpPost]
        public JsonResult SearchOwnerShipDetails(OwnerShipSearch obj, [DataSourceRequest] DataSourceRequest request)
        {
            if (string.IsNullOrEmpty(obj.Mawbno))
            {
                obj.Mawbno = "";
            }
            var data = _transfermodel.SearchOwnerShipDetails(obj);
            //var res = JsonConvert.SerializeObject(data);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        //get details of OwnerShip Change
        [HttpPost]
        public ActionResult getOwnerShipDetails(string shipmentID)
        {
            try
            {
                if (shipmentID != "")
                {
                    List<string> res = new List<string>();

                    //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                    var obj = _transfermodel.GetOwnerShipChangeForEDIT(shipmentID);
                    for (int i = 0; i < obj.Tables.Count; i++)
                    {
                        res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                    }
                    //return Json(res, JsonRequestBehavior.AllowGet);
                    var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                else
                {
                    //return Json("", JsonRequestBehavior.AllowGet);
                    var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        [HttpPost]
        public JsonResult OwnerShipChangeapproved(string shipmentId)
        {
            string result = "";
            var data = _transfermodel.OwnerShipChangeapproved(shipmentId, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD APPROVED SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Status is different. Please contact admin.";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        [HttpPost]
        public JsonResult OwnerShipChangeReject(string shipmentId, string CancelRemarks)
        {
            string result = "";
            var data = _transfermodel.OwnerShipChangeReject(shipmentId, CancelRemarks, Convert.ToInt16(SessionParam.UserID));
            if (data == "0")
            {
                result = "RECORD REJECTED SUCCESSFULLY";
            }
            else if (data == "-2")
            {
                result = "Status is different. Please contact admin.";
            }
            else if (data == "-3")
            {
                result = "OUTBOUND IS CREATED.";
            }
            //return Json(result, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }
        public ActionResult Status_VaultOut()
        {
            return View();
        }

        [HttpPost]
        public JsonResult VaultStatus(string shipmentid)
        {
            var data = _transfermodel.VaultStatus(shipmentid);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public JsonResult InsertTrackingStatus(List<ShipmentModel.VaultTransfer.TblVaultTrackStatus> status, string shipmentid, string hawbid, string statusid, string VOInvoiceValue, string VaultOut, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            List<ShipmentModel.VaultTransfer.TblVaultTrackStatus> lststat = new List<ShipmentModel.VaultTransfer.TblVaultTrackStatus>();
            var res = "-1";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid shipmentid_Guid = new Guid(shipmentid);
            Guid hawbid_Guid = new Guid(hawbid);
            int statusid_Guid = Convert.ToInt16(statusid);
            string InvoiceValue = VOInvoiceValue;
            foreach (var j in status)
            {
                lststat.Add(new ShipmentModel.VaultTransfer.TblVaultTrackStatus()
                {
                    ShipmentId = new Guid(shipmentid),
                    HawbId = new Guid(hawbid),
                    status = j.status,
                    StatusDate = DateTime.ParseExact(j.StatusDatenew, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                    AddedBy = userId
                });
            }
            if (status != null)
            {
                var dt = _shipmentmodel.CreateDataTable(lststat);
                dt.Columns.Remove("StatusDatenew");
                VaultOut = VaultOut == null ? "" : VaultOut;
                TruckNumber = TruckNumber == null ? "" : TruckNumber;
                AilrLinename = AilrLinename == null ? "" : AilrLinename;
                AWBNumber = AWBNumber == null ? "" : AWBNumber;
                typeofvehicle = typeofvehicle == null ? "" : typeofvehicle;
                vendorname = vendorname == null ? "" : vendorname;
                DocketNumber = DocketNumber == null ? "" : DocketNumber;
                Bankrefno = Bankrefno == null ? "" : Bankrefno;
                res = _transfermodel.InsertTrackingStatus(dt, shipmentid_Guid, hawbid_Guid, statusid_Guid, InvoiceValue, VaultOut, TruckNumber, AilrLinename, AWBNumber, typeofvehicle, vendorname, DocketNumber, Bankrefno);
            }
            //return Json("", JsonRequestBehavior.AllowGet);
            var jsonResult = Json("", JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public JsonResult RollBackTrackingStatus(string shipmentid, string hawbid, string statusid)
        {
            string result = "";
            var data = "";
            Guid shipmentid_Guid = new Guid(shipmentid);
            Guid hawbid_Guid = new Guid(hawbid);
            int statusid_Guid = Convert.ToInt16(statusid);
            if (shipmentid != "")
            {
                data = _transfermodel.RollBackTrackingStatus(shipmentid_Guid, hawbid_Guid, statusid_Guid);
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
        //public ActionResult _ConsigneeDetailsNew()
        //{
        //    return PartialView("_ConsigneeDetailsNew");
        //}

        #region Unwanted code
        //public ActionResult ReleaseVaultOutOpenDetail()
        //{
        //    ReportViewer reportViewer = getTransferChallan();
        //    ViewBag.ReportViewer = reportViewer;
        //    return View();
        //}
        // // GET: Transfer
        // public ActionResult VaultTransferOutNewRequest()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }

        // public ActionResult VaultTransferOutRequest()
        // {
        //     return View();
        // }

        // public ActionResult VaultTransferOutReserve()
        // {
        //     return View();
        // }
        // public ActionResult VaultTransferOut()
        // {
        //     return View();
        // }

        // public ActionResult VaultTransferInRequest()
        // {
        //     return View();
        // }

        // public ActionResult VaultTransferIn()
        // {
        //     return View();
        // }

        // public ActionResult VaultTransferOutRequestOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }

        // public ActionResult VaultTransferOutReserveOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }

        // public ActionResult VaultTransferOutOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }
        // public ActionResult VaultTransferInRequestOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }
        // public ActionResult VaultTransferInOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }
        // public ActionResult CustomerTransferRequest()
        // {

        //     return View();
        // }
        // public ActionResult CustomerTransferRequestNewRequest()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }
        // public ActionResult CustomerTransferRequestOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }

        //public ActionResult CustomerTransferReserve()
        // {

        //     return View();
        // }

        // public ActionResult CustomerTransferReserveOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }
        // public ActionResult CustomerTransfer()
        // {
        //     return View();
        // }

        // public ActionResult CustomerTransferOpenDetail()
        // {

        //     ViewBag.ServiceType = _shipmentmodel.getServiceType();
        //     return View();
        // }

        // public ActionResult PositionTransferRequest()
        // {
        //     return View();
        // }
        // public ActionResult PositionTransferRequestNewRequest()
        // {
        //     return View();
        // }
        // public ActionResult PositionTransferRequestOpenDetail()
        // {
        //     return View();

        // }

        // public ActionResult PositionTransferReserve()
        // {
        //     return View();
        // }
        // public ActionResult PositionTransfer()
        // {
        //     return View();
        // }
        // public ActionResult PositionTransferOpenDetail()
        // {
        //     return View();
        // }


        //private IEnumerable<VaultOutModel> VaultOutSearch()
        //{
        //    var data = new List<VaultOutModel>
        //    {
        //        new VaultOutModel{ShipperName="SCB",Consignee="HDFC",Mawb="123456",TransferToBranch ="kolhapur",TransferFromBranch ="Chennai-Mylapore"
        //        ,DeliveryDate="01-Jan-2018",Qty="10",Weight="100Kg",Commodity="Gold Bar",Status="Requested"
        //           },
        //          new VaultOutModel{ShipperName="SCB",Consignee="HDFC",Mawb="111199",TransferToBranch ="Agra",TransferFromBranch ="Delhi-Janakpuri"
        //        ,DeliveryDate="02-Jan-2018",Qty="20",Weight="500Kg",Commodity="Silver Bar",Status="Approved"
        //           },
        //    };


        //    return data;
        //}
        //public ActionResult VaultOutSearch_Read([DataSourceRequest] DataSourceRequest request)
        //{
        //    return Json(VaultOutSearch().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //}

        //[ChildActionOnly]
        //public ActionResult SelectCommodity()
        //{
        //    return PartialView();
        //}
        #endregion

        public ActionResult Report(string ReportId)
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
            //string ReportId = "15419203-3E97-4A7C-B4C0-8FEA5311DF90";

            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("deliveryorder_Guid", ReportId);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View();
        }


        public ActionResult ReportTransferChallan(string ReportId)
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
            rptViewer.ServerReport.ReportPath = "/WMS_TransferChallan";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "15419203-3E97-4A7C-B4C0-8FEA5311DF90";

            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("shipmentid", ReportId);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View();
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
        [HttpPost]
        public JsonResult ImportVTPackListData()
        {
            String FileError = "";
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            if (Request.Files.Count > 0)
            {
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase fileUpload = files[0];

                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    try
                    {
                        NameValueCollection FormCollection = Request.Form;
                        string FromShipGuid = "";
                        string FromHawbGuid = "";
                        string ToShipGuid = "";
                        string ToHawbGuid = "";
                        string pckList = "";
                        DataTable dtpackinglist;
                        if (Request.Form["FromShipGuid"] != "undefined")
                        {
                            FromShipGuid = Request.Form["FromShipGuid"];
                        }
                        if (Request.Form["FromHawbGuid"] != "undefined")
                        {
                            FromHawbGuid = Request.Form["FromHawbGuid"];
                        }
                        if (Request.Form["ToShipGuid"] != "undefined")
                        {
                            ToShipGuid = Request.Form["ToShipGuid"];
                        }
                        if (Request.Form["ToHawbGuid"] != "undefined")
                        {
                            ToHawbGuid = Request.Form["ToHawbGuid"];
                        }

                        if (Request.Form["json_arr"] != "undefined")
                        {
                            pckList = Request.Form["json_arr"];
                            DataTable dtpacking = JsonConvert.DeserializeObject<DataTable>(pckList);
                            DataColumnCollection columns = dtpacking.Columns;
                            if (!columns.Contains("Transfer_from_shipment_Guid"))
                            {
                                dtpacking.Columns.Add("Transfer_from_shipment_Guid", typeof(Guid)).SetOrdinal(0);
                            }
                            if (!columns.Contains("Transfer_from_hawb_Guid"))
                            {
                                dtpacking.Columns.Add("Transfer_from_hawb_Guid", typeof(Guid)).SetOrdinal(1);
                            }
                            if (!columns.Contains("Transfer_to_shipment_Guid"))
                            {
                                dtpacking.Columns.Add("Transfer_to_shipment_Guid", typeof(Guid)).SetOrdinal(2);
                            }
                            if (!columns.Contains("Transfer_to_hawb_Guid"))
                            {
                                dtpacking.Columns.Add("Transfer_to_hawb_Guid", typeof(Guid)).SetOrdinal(3);
                            }
                            if (!columns.Contains("Transfer_From_Packinglistid_Guid"))
                            {
                                dtpacking.Columns.Add("Transfer_From_Packinglistid_Guid", typeof(Guid)).SetOrdinal(4);
                            }
                            if (!columns.Contains("barno"))
                            {
                                dtpacking.Columns.Add("barno", typeof(Guid)).SetOrdinal(5);
                            }
                            if (!columns.Contains("boxmark"))
                            {
                                dtpacking.Columns.Add("boxmark", typeof(Guid)).SetOrdinal(6);
                            }
                            List<UploadVaultTransferOrder> objromap = new List<UploadVaultTransferOrder>();
                            foreach (DataRow dr in dtpacking.Rows)
                            {
                                objromap.Add(new UploadVaultTransferOrder()
                                {
                                    Transfer_from_shipment_Guid = Guid.Parse(Convert.ToString(dr["Transfer_from_shipment_Guid"])),
                                    Transfer_from_hawb_Guid = Guid.Parse(Convert.ToString(dr["Transfer_from_hawb_Guid"])),
                                    Transfer_to_shipment_Guid = Guid.Parse(Convert.ToString(dr["Transfer_to_shipment_Guid"])),
                                    Transfer_to_hawb_Guid = Guid.Parse(Convert.ToString(dr["Transfer_to_hawb_Guid"])),
                                    Transfer_From_Packinglistid_Guid = dr["Transfer_From_Packinglistid_Guid"] != DBNull.Value ? Guid.Parse(Convert.ToString(dr["Transfer_From_Packinglistid_Guid"])) : Guid.Empty,
                                    barno = Convert.ToString(dr["barno"]),
                                    boxmark = Convert.ToString(dr["boxmark"])
                                });
                            }
                            dtpackinglist = _shipmentmodel.CreateDataTable(objromap);

                        }
                        else
                        {
                            List<UploadVaultTransferOrder> objromap = new List<UploadVaultTransferOrder>();
                            dtpackinglist = _shipmentmodel.CreateDataTable(objromap);
                        }

                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";

                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            query = "SELECT * FROM[Sheet1$A:H]";
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }
                            conn = new OleDbConnection(connString);

                            //Open connection
                            if (conn.State == ConnectionState.Closed)
                            {
                                conn.Open();
                                cmd = new OleDbCommand(query, conn);
                                da = new OleDbDataAdapter(cmd);
                                ds = new DataSet();
                                da.Fill(ds);
                                conn.Close();
                            }

                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "No rows in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                                //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                //jsonResult.MaxJsonLength = int.MaxValue;
                                //return jsonResult;
                            }
                            else
                            {
                                //Add Column Name in DT
                                dt.Columns.Add("Transfer_from_shipment_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("Transfer_from_hawb_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("Transfer_to_shipment_Guid", typeof(Guid)).SetOrdinal(2);
                                dt.Columns.Add("Transfer_to_hawb_Guid", typeof(Guid)).SetOrdinal(3);

                                //Add values in the column
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["Transfer_from_shipment_Guid"] = FromShipGuid;
                                    dr["Transfer_from_hawb_Guid"] = FromHawbGuid;
                                    dr["Transfer_to_shipment_Guid"] = ToShipGuid;
                                    dr["Transfer_to_hawb_Guid"] = ToHawbGuid;
                                }

                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {

                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";
                                    }
                                    else if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                    }

                                    else if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                    }
                                }
                                if (!string.IsNullOrEmpty(FileError))
                                {
                                    var result = new { Result = "", Error = FileError };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                    //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                    //jsonResult.MaxJsonLength = int.MaxValue;
                                    //return jsonResult;

                                }
                            }
                            if (dt.Columns.Count < 11)
                            {
                                FileError = "Uploaded Excel File is not in proper format.";
                                var result = new { Result = "", Error = FileError };
                                return Json(result, JsonRequestBehavior.AllowGet);
                                //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                //jsonResult.MaxJsonLength = int.MaxValue;
                                //return jsonResult;
                            }

                            dt.Columns.Add("problem", typeof(string));
                            dt.Columns.Add("isproblematic", typeof(bool));
                            var errorMsg = "";
                            foreach (DataRow row in dt.Rows)
                            {
                                foreach (DataColumn col in dt.Columns)
                                {
                                    var x = row[col.ColumnName].ToString();
                                    //if (col.ColumnName.ToString().ToUpper() == "BARNO")
                                    //{
                                    //    if (!IsInteger(x))
                                    //    {
                                    //        var colName = col.ColumnName.ToString();
                                    //        errorMsg = errorMsg + "\n" + colName + " is not Integer";
                                    //    }
                                    //}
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
                                List<ImportVTPackingListExcelData> listflight = new List<ImportVTPackingListExcelData>();
                                int UserID = Convert.ToInt16(SessionParam.UserID);
                                var result = _transfermodel.importVTExcelData(FromShipGuid, FromHawbGuid, ToShipGuid, ToHawbGuid, dt, dtpackinglist, filepath, strFileName, UserID);

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = "" };
                            }

                            else
                            {
                                resop.Add(DataTableToJSONWithJSONNet(dt));
                                res = new { Result = resop, Error = "" };
                            }
                        }
                        //return Json(res, JsonRequestBehavior.AllowGet);
                        var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                        jsonResult.MaxJsonLength = int.MaxValue;
                        return jsonResult;
                    }
                    catch (Exception ex)
                    {
                        var result = new { Result = "", Error = "Error occurred. Error details: " + ex.Message };
                        //return Json(result, JsonRequestBehavior.AllowGet);
                        var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                        jsonResult.MaxJsonLength = int.MaxValue;
                        return jsonResult;
                    }
                }
                else
                {
                    var result = new { Result = "", Error = "PLease Upload Excel File" };
                    //return Json(result, JsonRequestBehavior.AllowGet);
                    var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
            }
            else
            {
                var result = new { Result = "", Error = "No files selected." };
                //return Json(result, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }

        public static bool IsInteger(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]{1,6}$");
        }
        public static bool IsDecimal(string input)
        {
            return Regex.IsMatch(input, @"^[0-9]\d{0,6}(\.\d{1,4})?%?$");
        }
        [HttpPost]
        public JsonResult importOwnerPackListData(List<OwnerChangePackingList> pckList)
        {
            TempData["pckList"] = pckList;
            var res = "success";
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        [HttpPost]
        public JsonResult importOwnerExcelData()
        {
            String FileError = "";
            List<string> Result = new List<string>();
            var res = new { Result, Error = "" };
            if (Request.Files.Count > 0)
            {
                HttpFileCollectionBase files = Request.Files;
                HttpPostedFileBase fileUpload = files[0];

                if (fileUpload.FileName.EndsWith("xls") || fileUpload.FileName.EndsWith("xlsx"))
                {
                    try
                    {
                        NameValueCollection FormCollection = Request.Form;
                        string FromShipGuid = "";
                        string FromHawbGuid = "";
                        string ToShipGuid = "";
                        string ToHawbGuid = "";
                        string pckList = "";
                        DataTable dtpackinglist;
                        if (Request.Form["from_shipmentid_Guid"] != "undefined")
                        {
                            FromShipGuid = Request.Form["from_shipmentid_Guid"];
                        }
                        if (Request.Form["from_Hawb_Guid"] != "undefined")
                        {
                            FromHawbGuid = Request.Form["from_Hawb_Guid"];
                        }
                        if (Request.Form["TO_shipmentid_Guid"] != "undefined")
                        {
                            ToShipGuid = Request.Form["TO_shipmentid_Guid"];
                        }
                        if (Request.Form["ToHawb_Guid"] != "undefined")
                        {
                            ToHawbGuid = Request.Form["ToHawb_Guid"];
                        }

                        if (Request.Form["json_arr"] != "undefined")
                        {
                            pckList = Request.Form["json_arr"];
                            List<OwnerChangePackingList> obj = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(pckList);
                            dtpackinglist = _shipmentmodel.CreateDataTable(obj);

                        }
                        else
                        {
                            List<UploadVaultTransferOrder> objromap = new List<UploadVaultTransferOrder>();
                            dtpackinglist = _shipmentmodel.CreateDataTable(objromap);
                        }
                        if (dtpackinglist != null)
                        {
                            dtpackinglist.Columns["From_shipmentid_Guid"].ColumnName = "Transfer_from_shipment_Guid";
                            dtpackinglist.Columns["From_hawbid_Guid"].ColumnName = "Transfer_from_hawb_Guid";
                            dtpackinglist.Columns["TO_shipmentid_Guid"].ColumnName = "Transfer_to_shipment_Guid";
                            dtpackinglist.Columns["TO_hawbid_Guid"].ColumnName = "Transfer_to_hawb_Guid";
                            dtpackinglist.Columns["From_packinglistid"].ColumnName = "Transfer_From_PackingList";
                        }

                        try
                        {
                            dtpackinglist.Columns.Remove("shipment_invoice_commodity_id");
                            dtpackinglist.Columns.Remove("shipment_invoice_id");
                        }
                        catch(Exception ex) { }
                        OleDbConnection conn = new OleDbConnection();
                        OleDbCommand cmd = new OleDbCommand();
                        OleDbDataAdapter da = new OleDbDataAdapter();
                        DataSet ds = new DataSet();
                        string query = null;
                        string connString = "";

                        string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                        string strFileType = System.IO.Path.GetExtension(fileUpload.FileName).ToString().ToLower();
                        string ServerPath = ConfigurationManager.AppSettings["UploadFilePath"];
                        string filepath = ServerPath + strFileName + strFileType;
                        if (strFileType == ".xls" || strFileType == ".xlsx")
                        {
                            fileUpload.SaveAs((ServerPath + strFileName + strFileType));
                            query = "SELECT * FROM[Sheet1$A:J]";
                            if (strFileType.Trim() == ".xlsx" || strFileType.Trim() == ".xls")
                            {
                                connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + ((ServerPath + strFileName + strFileType)) + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                            }
                            conn = new OleDbConnection(connString);

                            //Open connection
                            if (conn.State == ConnectionState.Closed)
                            {
                                conn.Open();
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
                            }

                            DataTable dt = ds.Tables[0];
                            if (dt.Rows.Count == 0)
                            {
                                var result = new { Result = "No rows in excel", Error = "No rows in excel" };
                                return Json(result, JsonRequestBehavior.AllowGet);
                                //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                //jsonResult.MaxJsonLength = int.MaxValue;
                                //return jsonResult;
                            }
                            else
                            {
                                //Add Column Name in DT
                                dt.Columns.Add("Transfer_from_shipment_Guid", typeof(Guid)).SetOrdinal(0);
                                dt.Columns.Add("Transfer_from_hawb_Guid", typeof(Guid)).SetOrdinal(1);
                                dt.Columns.Add("Transfer_to_shipment_Guid", typeof(Guid)).SetOrdinal(2);
                                dt.Columns.Add("Transfer_to_hawb_Guid", typeof(Guid)).SetOrdinal(3);

                                //Add values in the column
                                foreach (DataRow dr in dt.Rows)
                                {
                                    dr["Transfer_from_shipment_Guid"] = FromShipGuid;
                                    dr["Transfer_from_hawb_Guid"] = FromHawbGuid;
                                    dr["Transfer_to_shipment_Guid"] = ToShipGuid;
                                    dr["Transfer_to_hawb_Guid"] = ToHawbGuid;
                                }

                                for (int i = 0; i <= dt.Columns.Count - 1; i++)
                                {

                                    if (i == 4 && dt.Columns[i].ColumnName.ToString().ToUpper() != "MAWBNO")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'MAWBNo'.";
                                    }
                                    if (i == 5 && dt.Columns[i].ColumnName.ToString().ToUpper() != "INVOICENUMBER")
                                    {
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'INVOICE NUMBER'.";
                                    }
                                    if (i == 6 && dt.Columns[i].ColumnName.ToString().ToUpper() != "COMMODITYTYPE")
                                    {
                                        ViewBag.LblErrormsg = "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'COMMODITY TYPE'.";
                                    }
                                    else if (i == 7 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARNO")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarNo'.";
                                    }

                                    else if (i == 8 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHT")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight'.";
                                    }
                                    else if (i == 9 && dt.Columns[i].ColumnName.ToString().ToUpper() != "WEIGHTTYPE")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Weight Type'.";
                                    }
                                    else if (i == 10 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BRAND")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Brand'.";
                                    }
                                    else if (i == 11 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BOXMARK")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Boxmark'.";
                                    }
                                    else if (i == 12 && dt.Columns[i].ColumnName.ToString().ToUpper() != "FINENESS")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'Fineness'.";
                                    }
                                    else if (i == 13 && dt.Columns[i].ColumnName.ToString().ToUpper() != "BARTYPE")
                                    {
                                        FileError = FileError + "Column Name of Column " + Convert.ToString(i + 1) + "  should be 'BarType'.";
                                    }
                                }
                                if (!string.IsNullOrEmpty(FileError))
                                {
                                    var result = new { Result = "", Error = FileError };
                                    return Json(result, JsonRequestBehavior.AllowGet);
                                    //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                    //jsonResult.MaxJsonLength = int.MaxValue;
                                    //return jsonResult;

                                }
                            }
                            if (dt.Columns.Count < 13)
                            {
                                FileError = "Uploaded Excel File is not in proper format.";
                                var result = new { Result = "", Error = FileError };
                                return Json(result, JsonRequestBehavior.AllowGet);
                                //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                                //jsonResult.MaxJsonLength = int.MaxValue;
                                //return jsonResult;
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
                                List<ImportOwnerPackingListExcelData> listflight = new List<ImportOwnerPackingListExcelData>();
                                int UserID = Convert.ToInt16(SessionParam.UserID);
                                var result = _transfermodel.importOwnerExcelData(FromShipGuid, FromHawbGuid, ToShipGuid, ToHawbGuid, dt, dtpackinglist, filepath, strFileName, UserID);

                                for (int i = 0; i < result.Tables.Count; i++)
                                {
                                    resop.Add(DataTableToJSONWithJSONNet(result.Tables[i]));
                                }
                                res = new { Result = resop, Error = "" };
                            }

                            else
                            {
                                resop.Add(DataTableToJSONWithJSONNet(dt));
                                res = new { Result = resop, Error = "" };
                            }
                        }
                        //return Json(res, JsonRequestBehavior.AllowGet);
                        var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                        jsonResult.MaxJsonLength = int.MaxValue;
                        return jsonResult;
                    }
                    catch (Exception ex)
                    {
                        return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
                        //return Json(result, JsonRequestBehavior.AllowGet);
                        //var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                        //jsonResult.MaxJsonLength = int.MaxValue;
                        //return jsonResult;
                    }
                }
                else
                {
                    var result = new { Result = "", Error = "PLease Upload Excel File" };
                    //return Json(result, JsonRequestBehavior.AllowGet);
                    var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
            }
            else
            {
                var result = new { Result = "", Error = "No files selected." };
                //return Json(result, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public FileResult VT_DcoDownload(string Filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];

            return File(new FileStream(path + "\\" + Filename, FileMode.Open), "multipart/form-data", Filename);
        }

        public ActionResult GetRoDataForTransfer(Guid ShipmentId, Guid TransferId, [DataSourceRequest] DataSourceRequest request)
        {
            var branchid = SessionParam.User_BranchIDs;
            var data = _transfermodel.GetRoDataForTransfer(ShipmentId, TransferId, branchid);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetShipDataForTransfer(Guid ShipmentId, Guid TransferId, [DataSourceRequest] DataSourceRequest request)
        {
            var branchid = SessionParam.User_BranchIDs;
            var data = _transfermodel.GetShipDataForTransfer(ShipmentId, TransferId, branchid);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult VTPackingListExcelUpload()
        {
            return PartialView("_VTPackingListExcelUpload");
        }

        public ActionResult MyVTSearch_Read( string ShipmentCategory)
        {
            var jsonResult = Json(GetVTSearchField(ShipmentCategory), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public IEnumerable<ShipmentForVaultTransfer> GetVTSearchField(string ShipmentCategory)
        {
            Session["OutboundShipmentGuid"] = null;
            var branchid = SessionParam.User_BranchIDs;//get from session

            var data = _transfermodel.getInBoundBoundShipmentForOutBound(branchid, ShipmentCategory);
            return data;
        }

        public JsonResult Insert_SaveDarftVaultTransferShipment()
        {
            try
            {
                var shipment1 = Request.Form["shipment"];
                var objHAWB1 = Request.Form["objHAWB"];
                string shipperid = Request.Form["shipperid"];
                string HAWID = Request.Form["HAWID"];
                var obj1 = Request.Form["obj"];
                string original_shipment_Guid1 = Request.Form["original_shipment_Guid"];
                string parent_shipment_Guid1 = Request.Form["parent_shipment_Guid"];
                string shipmentCode = Request.Form["shipmentCode"];
                string shipmentMode = Request.Form["shipmentMode"];
                string outboundshipment_Guid1 = Request.Form["outboundshipment_Guid"];
                var outBoundshipmentInvoiceList = Request.Form["outBoundshipmentInvoiceList"];

                //Vault Details

                string delivery_site_Guid1 = Request.Form["delivery_site_Guid"];
                Guid delivery_site_Guid = Guid.Parse(delivery_site_Guid1);
                string transfer_from_branchid1 = Request.Form["transfer_from_branchid"];
                int transfer_from_branchid = Convert.ToInt16(transfer_from_branchid1);
                string transfer_from_vault_Guid1 = Request.Form["transfer_from_vault_Guid"];
                Guid transfer_from_vault_Guid = Guid.Parse(transfer_from_vault_Guid1);
                string transfer_to_vault_Guid1 = Request.Form["transfer_to_vault_Guid"];
                Guid transfer_to_vault_Guid = Guid.Parse(transfer_to_vault_Guid1);


                string carrier_Guid1 = Request.Form["carrier_Guid"];
                Guid carrier_Guid = Guid.Parse(carrier_Guid1);

                string vehicleid1 = Request.Form["vehicleid"];
                int vehicleid = int.Parse(vehicleid1);

                string selectedtransferdate1 = Request.Form["selectedtransferdate"];
                DateTime transferdate = DateTime.Parse(selectedtransferdate1);

                string SelectedModeTransfers = Request.Form["SelectedModeTransfers"];
                string typeofVehical = Request.Form["typeofVehical"];
                string vehicalNo = Request.Form["vehicalNo"];


                var weightdifference1 = Request.Form["weightdifference"];
                weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
                decimal weightdifference = Convert.ToDecimal(weightdifference1);
                var weightdifferenceremark = Request.Form["weightdifferenceremark"];
                weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

                Guid outboundshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                if (outboundshipment_Guid1 == "Failed")
                {
                    outboundshipment_Guid1 = "";
                }
                if (!string.IsNullOrEmpty(outboundshipment_Guid1))
                {
                    outboundshipment_Guid = Guid.Parse(outboundshipment_Guid1);
                }
                else
                {
                    outboundshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                var isnewinvoiceno = Request.Form["isnewinvoiceno"];
                var Newinvoiceno1 = Request.Form["Newinvoiceno1"];

                var txtReferenceNo = Request.Form["txtReferenceNo"];

                Guid original_shipment_Guid = Guid.Parse(original_shipment_Guid1);
                Guid parent_shipment_Guid = Guid.Parse(parent_shipment_Guid1);

                ShipmentModel.ShipDetailModel.ShipmentViewmodel shipment = JsonConvert.DeserializeObject<ShipmentViewmodel>(shipment1);
                List<ShipmentModel.HAWBDetails> objHAWB = JsonConvert.DeserializeObject<List<ShipmentModel.HAWBDetails>>(objHAWB1);
                List<ShipmentModel.ShipDetailModel.PakcingCommonShipment> obj = JsonConvert.DeserializeObject<List<ShipmentModel.ShipDetailModel.PakcingCommonShipment>>(obj1);
                //Shipment header
                List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();

                DataTable flightdte = new DataTable();
                List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail> clist = new List<ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail>();
                List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail> flightlist = new List<ShipmentModel.ShipDetailModel.TblShipmentFlightDetail>();
                ShipmentModel.ShipDetailModel.TblOutBoundShipmentMaster shipobj = new ShipmentModel.ShipDetailModel.TblOutBoundShipmentMaster();
                List<MultipleInboundForVaultTransferViewModel> multipleInboundForOutboundList = JsonConvert.DeserializeObject<List<MultipleInboundForVaultTransferViewModel>>(outBoundshipmentInvoiceList);
                string res = "";
                var ship = shipment;
                var commlist = shipment._commodityList;

                //if (shipperid != "")
                //{
                //    shipobj.shipmentid = Guid.Parse(shipperid);
                //}
                //else
                //{
                //    shipobj.shipmentid = Guid.NewGuid();

                //}



                shipobj.shipmentid = Guid.NewGuid();
                shipobj.branchid = shipment.branchid;

                string shipid = Convert.ToString(shipobj.shipmentid);

                if (!string.IsNullOrEmpty(shipment.flightguid))
                {
                    string st = shipment.flightguid.ToString();
                    string[] ft = st.Split(' ');
                    foreach (string wd in ft)
                    {
                        if (wd != "")
                        {
                            flightlist.Add(new ShipmentModel.ShipDetailModel.TblShipmentFlightDetail()
                            {
                                Guid = Guid.NewGuid(),
                                shipmentid_Guid = new Guid(shipid),
                                flight_Guid = wd,
                                action = "NEW"

                            });
                        }

                    }
                }


                List<ShipmentInvoiceDetailViewModel> ShipmentInvoicelist = new List<ShipmentInvoiceDetailViewModel>();
                ///Rahul
                if (outboundshipment_Guid1 != "00000000-0000-0000-0000-000000000000" && outboundshipment_Guid1 != "")
                {
                    //Edit
                    //var invoiceGuid = Guid.NewGuid();

                    for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                    {
                        ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                        if (multipleInboundForOutboundList[i].IOMapping != new Guid("00000000-0000-0000-0000-000000000000"))
                        {
                            // model.shipmentinvoiceid = invoiceGuid;
                            //model.shipmentid =new Guid(outboundshipment_Guid1);
                            model.IBInvoice = multipleInboundForOutboundList[i].IBInvoiceNumber;
                            model.Invoice = multipleInboundForOutboundList[i].InvoiceNumber;
                            //model.Invoice = shipment.invoiceno;
                            model.shipmentinvoiceid = multipleInboundForOutboundList[i].OutBoundInvoiceId;
                            //if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                            //{
                            //    for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                            //    {
                            //        if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                            //        {
                            //            ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                            //            ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                            //        }
                            //    }

                            //    model.shipmentInvocecommodityid = multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId;                          
                            //    model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            //    model.weight = multipleInboundForOutboundList[i].SelectedWeight;
                            //    model.InvoiceValue = 0;
                            //    model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            //    model.CommodityTypeDisplay = "";
                            //    model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            //    model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            //    //model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            //    model.CommodityWT_Unit = multipleInboundForOutboundList[i].netweight_UOM_Guid;

                            //    model.InvoiceDate = DateTime.Now;
                            //    model.action = "Update";
                            //    ShipmentInvoicelist.Add(model);
                            //}
                            //else
                            //{
                            if (multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId != new Guid("00000000-0000-0000-0000-000000000000"))
                            {
                                model.shipmentInvocecommodityid = multipleInboundForOutboundList[i].OutBoundInvoiceCommodityId;
                                model.action = "Update";
                            }
                            else
                            {
                                model.shipmentInvocecommodityid = Guid.NewGuid();
                                model.action = "New";
                            }
                            model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            model.weight = multipleInboundForOutboundList[i].SelectedWeight;
                            model.InvoiceValue = 0;
                            model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityTypeDisplay = "";
                            model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            //model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityWT_Unit = multipleInboundForOutboundList[i].netweight_UOM_Guid;
                            model.finnessid = multipleInboundForOutboundList[i].finnessid_commodity;
                            model.InvoiceDate = DateTime.Now;
                         
                            ShipmentInvoicelist.Add(model);
                            //}

                        }
                    }
                    //For New Record in edit mode
                    for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                    {
                        ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                        if (multipleInboundForOutboundList[i].IOMapping == new Guid("00000000-0000-0000-0000-000000000000"))
                        {
                            // model.shipmentinvoiceid = invoiceGuid;
                            //model.shipmentid =new Guid(outboundshipment_Guid1);
                            model.IBInvoice = multipleInboundForOutboundList[i].IBInvoiceNumber;
                            model.Invoice = multipleInboundForOutboundList[i].InvoiceNumber;
                            //model.Invoice = shipment.invoiceno;
                            model.shipmentinvoiceid = multipleInboundForOutboundList[i].OutBoundInvoiceId;
                            //if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                            //{
                            //    for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                            //    {
                            //        if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                            //        {
                            //            ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                            //            ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                            //        }
                            //    }

                            //}
                            //else
                            //{
                            model.shipmentInvocecommodityid = Guid.NewGuid();
                            model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                            model.weight = multipleInboundForOutboundList[i].SelectedWeight;

                            model.InvoiceValue = 0;
                            model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityTypeDisplay = "";
                            model.shipmentid = new Guid(outboundshipment_Guid1); // multipleInboundForOutboundList[i].ShipmentGuid;
                            model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            //model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                            model.CommodityWT_Unit = multipleInboundForOutboundList[i].netweight_UOM_Guid;
                            model.finnessid = multipleInboundForOutboundList[i].finnessid_commodity;
                            model.InvoiceDate = DateTime.Now;
                            model.action = "New";
                            ShipmentInvoicelist.Add(model);
                            //}

                        }
                    }
                }
                else
                {
                    //Add
                    var invoiceGuid = Guid.NewGuid();

                    for (int i = 0; i < multipleInboundForOutboundList.Count(); i++)
                    {

                        ShipmentInvoiceDetailViewModel model = new ShipmentInvoiceDetailViewModel();
                        //model.shipmentinvoiceid = invoiceGuid;
                        model.shipmentinvoiceid = Guid.NewGuid();
                        //model.shipmentid =new Guid(outboundshipment_Guid1);
                        model.IBInvoice = multipleInboundForOutboundList[i].IBInvoiceNumber;
                        model.Invoice = multipleInboundForOutboundList[i].InvoiceNumber;
                        //model.Invoice = shipment.invoiceno;
                        //if (i == 0)
                        //{
                            model.InvoiceDateDisplay = "New";
                        //}
                        //if (ShipmentInvoicelist.Select(m => m.CommodityType).Contains(multipleInboundForOutboundList[i].commoditytypeid))
                        //{
                        //    for (int j = 0; j < ShipmentInvoicelist.Count(); j++)
                        //    {
                        //        if (ShipmentInvoicelist[j].CommodityType == multipleInboundForOutboundList[i].commoditytypeid)
                        //        {
                        //            ShipmentInvoicelist[j].quantity = ShipmentInvoicelist[j].quantity + multipleInboundForOutboundList[i].SelectedQuantity;
                        //            ShipmentInvoicelist[j].weight = ShipmentInvoicelist[j].weight + multipleInboundForOutboundList[i].SelectedWeight;
                        //        }
                        //    }

                        //}
                        //else
                        //{
                        model.shipmentInvocecommodityid = Guid.NewGuid();
                        model.quantity = multipleInboundForOutboundList[i].SelectedQuantity;
                        model.weight = multipleInboundForOutboundList[i].SelectedWeight;

                        model.InvoiceValue = 0;
                        model.CommodityType = multipleInboundForOutboundList[i].commoditytypeid; //new Guid("00000000-0000-0000-0000-000000000000");
                        model.CommodityTypeDisplay = "";
                        model.shipmentid = new Guid(shipid); // multipleInboundForOutboundList[i].ShipmentGuid;
                        model.InvoiceValue_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                        //model.CommodityWT_Unit = new Guid("00000000-0000-0000-0000-000000000000");
                        model.CommodityWT_Unit = multipleInboundForOutboundList[i].netweight_UOM_Guid;
                        model.finnessid = multipleInboundForOutboundList[i].finnessid_commodity;
                        model.InvoiceDate = DateTime.Now;
                        model.action = "New";
                       
                        ShipmentInvoicelist.Add(model);
                        //}


                    }
                }
                //Mapping
                List<MultipleInboundForVaultTransferViewModel> multipleInboundobj = new List<MultipleInboundForVaultTransferViewModel>();
                if (outboundshipment_Guid1 != "00000000-0000-0000-0000-000000000000" && outboundshipment_Guid1 != "")
                {
                    //Edit
                    foreach (var item in multipleInboundForOutboundList)
                    {
                        MultipleInboundForVaultTransferViewModel model = new MultipleInboundForVaultTransferViewModel();
                        if (item.IOMapping == new Guid("00000000-0000-0000-0000-000000000000"))
                        {
                            model = item;
                            model.outbound_inbound_invoice_mapping_guid = Guid.NewGuid();
                            model.OutboundShipmentGuid = new Guid(outboundshipment_Guid1);
                            multipleInboundobj.Add(model);
                        }
                        else
                        {
                            model = item;
                            model.OutboundShipmentGuid = new Guid(outboundshipment_Guid1);
                            multipleInboundobj.Add(model);
                        }

                    }
                    TempData["OutboundShipmentGuid"] = new Guid(outboundshipment_Guid1);
                    Session["OutboundShipmentGuid"] = new Guid(outboundshipment_Guid1);
                }
                else
                {
                    //Add  
                    foreach (var item in multipleInboundForOutboundList)
                    {
                        MultipleInboundForVaultTransferViewModel model = new MultipleInboundForVaultTransferViewModel();
                        model = item;
                        model.outbound_inbound_invoice_mapping_guid = Guid.NewGuid();
                        model.OutboundShipmentGuid = new Guid(shipid);
                        multipleInboundobj.Add(model);
                    }
                    TempData["OutboundShipmentGuid"] = new Guid(shipid);
                    Session["OutboundShipmentGuid"] = new Guid(shipid);
                }

                var multipleInboundDatatable = _shipmentmodel.CreateDataTable(multipleInboundobj);
                var ShipmentInvoicelistDatatable = _shipmentmodel.CreateDataTable(ShipmentInvoicelist);


                var fdt = _shipmentmodel.CreateDataTable(flightlist);

                if (commlist != null)
                {
                    foreach (var item in commlist)
                    {
                        clist.Add(new ShipmentModel.ShipDetailModel.TblShipmentCommodityDetail()
                        {
                            shipmentcommodityid = Guid.NewGuid(),
                            commodityid = (System.Guid)(item.CommodityTypeID),
                            shipmentid = new Guid(shipid),
                            action = "A"
                        });
                    }
                }

                var comdt = _shipmentmodel.CreateDataTable(clist);
                if (!string.IsNullOrEmpty(shipment.shipmenttypeid))
                {
                    shipobj.shipmenttypeid = new Guid(shipment.shipmenttypeid);
                }
                else
                {
                    shipobj.shipmenttypeid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipment.shipper_customer_Guid))
                {
                    shipobj.shipper_customer_Guid = new Guid(shipment.shipper_customer_Guid);
                }
                else
                {
                    shipobj.shipper_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.consignee_customer_Guid))
                {
                    shipobj.consignee_customer_Guid = new Guid(shipment.consignee_customer_Guid);
                }
                else
                {
                    shipobj.consignee_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                shipobj.billofentry = shipment.billofentry;
                if (!string.IsNullOrEmpty(shipment.pickup_customer_Guid))
                {
                    shipobj.pickup_customer_Guid = new Guid(shipment.pickup_customer_Guid);
                }
                else
                {
                    shipobj.pickup_customer_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.pickup_site_Guid))
                {
                    shipobj.pickup_site_Guid = new Guid(shipment.pickup_site_Guid);
                }
                else
                {
                    shipobj.pickup_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.delivery_customer_guid))
                {
                    shipobj.delivery_customer_guid = new Guid(shipment.delivery_customer_guid);
                }
                else
                {
                    shipobj.delivery_customer_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.delivery_site_Guid))
                {
                    shipobj.delivery_site_Guid = new Guid(shipment.delivery_site_Guid);
                }
                else
                {
                    shipobj.delivery_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.origin_site_Guid))
                {
                    shipobj.origin_site_Guid = new Guid(shipment.origin_site_Guid);
                }
                else
                {
                    shipobj.origin_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.destination_site_Guid))
                {
                    shipobj.destination_site_Guid = new Guid(shipment.destination_site_Guid);
                }
                else
                {
                    shipobj.destination_site_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }


                //DateTime dtschedule_arrival_date = Convert.ToDateTime(shipment.schedule_arrival_date);

                //shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("yyyy-MM-dd HH:mm:ss");


                shipobj.mawbno = shipment.mawbno;
                if (!string.IsNullOrEmpty(shipment.carrier_guid))
                {
                    shipobj.carrier_guid = new Guid(shipment.carrier_guid);
                }
                else
                {
                    shipobj.carrier_guid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipment.servicetype_Guid))
                {
                    shipobj.servicetype_Guid = new Guid(shipment.servicetype_Guid);
                }
                else
                {
                    shipobj.servicetype_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.LiabilityCurrency_Guid))
                {
                    shipobj.LiabilityCurrency_Guid = new Guid(shipment.LiabilityCurrency_Guid);
                }
                else
                {
                    shipobj.LiabilityCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.InvoiceCurrency_Guid))
                {
                    shipobj.InvoiceCurrency_Guid = new Guid(shipment.InvoiceCurrency_Guid);
                }
                else
                {
                    shipobj.InvoiceCurrency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.customvalue_currency_Guid))
                {
                    shipobj.customvalue_currency_Guid = new Guid(shipment.customvalue_currency_Guid);
                }
                else
                {
                    shipobj.customvalue_currency_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.grossweight_UOM_Guid))
                {
                    shipobj.grossweight_UOM_Guid = new Guid(shipment.grossweight_UOM_Guid);
                }
                else
                {
                    shipobj.grossweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.netweight_UOM_Guid))
                {
                    shipobj.netweight_UOM_Guid = new Guid(shipment.netweight_UOM_Guid);
                }
                else
                {
                    shipobj.netweight_UOM_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                //shipobj.modeoftransportid = new Guid(shipment.transportid);
                if (shipment.modeoftransportid != null)
                {
                    shipobj.modeoftransportid = new Guid(shipment.modeoftransportid);
                }
                //shipobj.delivery_site_Guid = new Guid(shipment.destination_site_Guid);
                shipobj.invoiceno = shipment.invoiceno;
                //  DateTime dtinvoice = Convert.ToDateTime(shipment.invoice_date);
                //shipobj.invoicedate = shipment.invoice_date.ToString("yyyy-MM-dd HH:mm:ss");
                shipobj.trackingno = shipment.trackingno;
                shipobj.customvalue = Convert.ToDouble(shipment.customvalue);
                shipobj.brinksliablity = shipment.brinksliablity;
                shipobj.netweight = Convert.ToDecimal(shipment.netweight);
                shipobj.grossweight = Convert.ToDecimal(shipment.grossweight);
                shipobj.noofpackages = Convert.ToInt32(shipment.noofpackages);
                shipobj.contentqty = Convert.ToInt32(shipment.contentqty);
                shipobj.destination_duty_tax = Convert.ToInt32(shipment.destination_duty_tax);
                shipobj.transport_expenses = Convert.ToInt32(shipment.transport_expenses);
                shipobj.other_expenses = Convert.ToInt32(shipment.other_expenses);
                shipobj.chaname = shipment.chaname;
                shipobj.remarks = shipment.remarks;
                shipobj.ispackinglistrequired = shipment.CONODNotifications;
                shipobj.statusid = shipment.statusid;


                if (!string.IsNullOrEmpty(shipment.executiondate))
                {
                    DateTime dtexecutiondate = DateTime.ParseExact(shipment.executiondate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.executiondate = dtexecutiondate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.executiondate = "";
                }


                if (!string.IsNullOrEmpty(shipment.invoice_date))
                {
                    DateTime dtinvoicedate = DateTime.ParseExact(shipment.invoice_date, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.invoicedate = dtinvoicedate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.invoicedate = "";
                }

                if (!string.IsNullOrEmpty(shipment.schedule_arrival_date))
                {
                    DateTime dtschedule_arrival_date = DateTime.ParseExact(shipment.schedule_arrival_date, "dd-MM-yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.schedule_arrival_date = dtschedule_arrival_date.ToString("MM'/'dd'/'yyyy HH':'mm");
                }
                else
                {
                    shipobj.schedule_arrival_date = "";
                }

                //DateTime dtexecutiondate = Convert.ToDateTime(shipment.executiondate);
                //shipobj.executiondate = dtexecutiondate.ToString("yyyy-MM-dd HH:mm:ss");
                if (shipment.commoditygroup_Guid != null)
                {
                    shipobj.commoditygroup_Guid = Convert.ToString(shipment.commoditygroup_Guid);
                }
                else
                {
                    shipobj.commoditygroup_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipment.shipmentcontroller_Guid))
                {
                    shipobj.shipmentcontroller_Guid = Convert.ToString(shipment.shipmentcontroller_Guid);
                }
                else
                {
                    shipobj.shipmentcontroller_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
                }


                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.invoicevalue = shipment.invoicevalue;// Convert.ToDouble(0);
                shipobj.hawbno = "12345";
                shipobj.action = "NEW";
                shipobj.Is_FTWZ = true;
                //shipobj.FTWZ_Guid = Guid.NewGuid();
                shipobj.FTWZ_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                shipobj.InBound_OutBound = "Out Bound";
                shipobj.out_bound_type = shipment.out_bound_type;
                shipobj.packing_list = shipment.packing_list;

                if (!string.IsNullOrEmpty(shipment.country_Guid))
                {
                    shipobj.country_Guid = Convert.ToString(shipment.country_Guid);
                }
                else
                {
                    shipobj.country_Guid = Convert.ToString("00000000-0000-0000-0000-000000000000");
                }
                //JavaScriptSerializer js = new JavaScriptSerializer();
                //string shipjson = js.Serialize(shipobj);
                DataTable dtshipment = new DataTable();
                //dtshipment = ConvertJsonToDatatable(shipjson);
                dtshipment = CreateDataTableFromObject(shipobj);

                //Hwab details

                List<InsertHAWBDetails> lstHAW = new List<InsertHAWBDetails>();
                if (objHAWB != null && objHAWB.Count != 0)
                {
                    foreach (var j in objHAWB)
                    {
                        lstHAW.Add(new InsertHAWBDetails()
                        {
                            // hawbid =new Guid(j.hawbid),
                            hawbid = j.hawbid,
                            shipmentid_Guid = new Guid(j.shipmentid_Guid),
                            consignee_customer_Guid = new Guid(j.consignee_customer_Guid),
                            hawbno = j.hawbno,
                            commoditygroup_Guid = new Guid(j.commoditygroup_Guid),
                            commodity_Guid = new Guid(j.commodity_Guid),
                            netweight = j.netweight,
                            grossweight = j.grossweight,
                            noofpackages = j.noofpackages,
                            contentqty = j.contentqty,
                            action = j.action
                        });


                    }
                }
                //int statusid = Convert.ToInt32(2);
                int statusid = Convert.ToInt32(shipment.statusid);
                var dthwab = _shipmentmodel.CreateDataTable(lstHAW);

                //Packing List


                var dt_pack = _shipmentmodel.CreateDataTable(obj);

                if (dt_pack != null)
                {
                    dt_pack.Columns.Remove("weight_UOM_Guid");
                    dt_pack.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";
                    foreach (DataRow dr in dt_pack.Rows)
                    {
                        dr["shipmentid_Guid"] = shipperid;
                        dr["hawbid_Guid"] = HAWID;
                    }
                }

                //dt_pack.Columns.Remove("dbStatus");

                //TODO: Save the data in database  


                //    List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
                //Test purpose
                //          shipment.tolocation_Guid = new Guid("00000000 - 0000 - 0000 - 0000 - 000000000000");
                res = _transfermodel.Insert_SaveDarftVaultTransferShipment(dtshipment, comdt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, shipobj.shipmentid, shipobj.FTWZ_Guid, shipobj.out_bound_type, shipobj.packing_list, shipobj.country_Guid, shipment.tolocation_Guid, shipobj.branchid, original_shipment_Guid, parent_shipment_Guid, shipmentCode, shipmentMode, outboundshipment_Guid, multipleInboundDatatable, ShipmentInvoicelistDatatable, weightdifference, weightdifferenceremark, delivery_site_Guid, transfer_from_branchid, transfer_from_vault_Guid, transfer_to_vault_Guid, carrier_Guid, vehicleid, transferdate, SelectedModeTransfers, typeofVehical, vehicalNo, isnewinvoiceno, Newinvoiceno1, txtReferenceNo);

                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetVaultTransferDetailsEdit(string OB_Guid)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _transfermodel.GetVTDetailForEDIT(OB_Guid);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                try
                {
                    TempData["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
                    Session["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
                    //    TempData["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
                    Session["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
                }
                catch (Exception) { }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static DataTable CreateDataTableFromObject(object Obj)
        {
            PropertyInfo[] properties = Obj.GetType().GetProperties();
            DataTable dataTable = new DataTable();
            object[] array = new object[properties.Count()];
            int x = 0;
            foreach (PropertyInfo info in properties)
            {
                dataTable.Columns.Add(new DataColumn(info.Name, Nullable.GetUnderlyingType(info.PropertyType) ?? info.PropertyType));
                array[x] = Obj.GetType().GetProperty(info.Name).GetValue(Obj, null);
                x++;
            }
            dataTable.Rows.Add(array);
            return dataTable;
        }

        public FileResult VTshipPckDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/VaultTransferShipmentPackingList.xlsx"));
            string fileName = "VaultTransferShipmentPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

        public ActionResult selectedShipmentOfIO(string[] shipmentIdList, [DataSourceRequest] DataSourceRequest request)
        {
            //Session["OutboundShipmentGuid"] = null;
            var branchid = SessionParam.User_BranchIDs;//get from session
            var Customer_Group_Guid = Session["Customer_Group_Guid"];
            List<ShipmentForVaultTransfer> list = new List<ShipmentForVaultTransfer>();
            for (int i = 0; i < shipmentIdList.Length; i++)
            {
                var resp = _transfermodel.getShipmentForVaultTransfer(branchid).Where(c => c.shipmentid_Guid == new Guid(shipmentIdList[i]));
                list.Add(resp.FirstOrDefault());
            }


            return Json(list.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult ChildShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid, [DataSourceRequest] DataSourceRequest request)
        {

            //if (releaseid_Guid == null)
            //{
            //    releaseid_Guid = (string)TempData["ReleaseOrder_Guid"];
            //}
            if (string.IsNullOrEmpty(OutboundShipmentGuid))
            {
                //OutboundShipmentGuid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
                if (Session["OutboundShipmentGuid"] != null)
                {
                    OutboundShipmentGuid = Session["OutboundShipmentGuid"].ToString();
                }
                else
                {
                    OutboundShipmentGuid = "00000000-0000-0000-0000-000000000000";
                }
            }
            var jsonResult = Json(_transfermodel.ChildShipmentRead(InboundShipmentGuid, OutboundShipmentGuid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public JsonResult ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid, [DataSourceRequest] DataSourceRequest request)
        {

            //if (releaseid_Guid == null)
            //{
            //    releaseid_Guid = (string)TempData["ReleaseOrder_Guid"];
            //}
            if (string.IsNullOrEmpty(OutboundShipmentGuid))
            {
                //OutboundShipmentGuid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
                if (Session["OutboundShipmentGuid"] != null)
                {
                    OutboundShipmentGuid = Session["OutboundShipmentGuid"].ToString();
                }
                else
                {
                    OutboundShipmentGuid = "00000000-0000-0000-0000-000000000000";
                }
            }
            var jsonResult = Json(_transfermodel.ChildInboundShipmentRead(InboundShipmentGuid, OutboundShipmentGuid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;

            return jsonResult;
        }

        [HttpPost]
        public JsonResult MyVaultTransferPackinglist(string shipmentId, string hawbid, string outboundshipment_Guid)
        {
            try
            {
                List<string> list = new List<string>();
                var res = _transfermodel.getVaultTransferPackingListData(shipmentId, hawbid, outboundshipment_Guid);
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
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult Insert_VaultTransferpackingListDetails()
        {
            try
            {
                var header = Request.Form["Header"];
                DataTable DataTable = JsonConvert.DeserializeObject<DataTable>(header);
                DataRow DataRow = DataTable.Rows[0];
                string inboundshipmentid = DataRow["inboundshipmentid_Guid"].ToString();
                string shipmentid = DataRow["shipmentid_Guid"].ToString();
                String hawbid = DataRow["hawbid_Guid"].ToString();

                var dataa = Request.Form["data"];
                List<Pakcingviewmodel> obj = JsonConvert.DeserializeObject<List<Pakcingviewmodel>>(dataa);
                var res = -1;
                // convert model in dataset
                if (obj != null)
                {

                    var dt = _shipmentmodel.CreateDataTable(obj);
                    if (dt != null)
                    {
                        dt.Columns.Remove("dbStatus");
                        //added by shaihzeb
                        dt.Columns.Remove("weight_Unit");
                        //dt.Columns["weight_Unit"].ColumnName = "weight_UOM_Guid";                
                        //dt.Columns.Remove("weight_Unit");
                        dt.Columns.Remove("Code");
                        dt.Columns.Remove("Barname");

                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["shipmentid_Guid"] = shipmentid;
                            dr["hawbid_Guid"] = hawbid;
                            dr["action"] = "NEW";
                        }
                    }
                    else
                    {

                        dt = new DataTable();
                        dt.Columns.Add("packinglistid", typeof(Guid));
                        dt.Columns.Add("shipmentid_Guid", typeof(Guid));
                        dt.Columns.Add("hawbid_Guid", typeof(Guid));
                        dt.Columns.Add("MawbNo", typeof(string));
                        dt.Columns.Add("shipment_commodity_id", typeof(Guid));
                        dt.Columns.Add("invoiceno", typeof(string));
                        dt.Columns.Add("CommodityName", typeof(Guid));
                        dt.Columns.Add("barno", typeof(string));
                        dt.Columns.Add("weight", typeof(decimal));
                        dt.Columns.Add("weight_UOM_Guid", typeof(Guid));
                        dt.Columns.Add("brand", typeof(string));
                        dt.Columns.Add("containerno", typeof(string));
                        dt.Columns.Add("boxmark", typeof(string));
                        dt.Columns.Add("fineness", typeof(string));
                        dt.Columns.Add("statusid", typeof(int));
                        dt.Columns.Add("action", typeof(string));
                        dt.Columns.Add("bar_type_Guid", typeof(Guid));
                        dt.Columns.Add("shipment_invoice_commodity_id", typeof(Guid));
                        dt.Columns.Add("shipment_invoice_id", typeof(Guid));
                        dt.Columns.Add("InKgs", typeof(decimal));
                        dt.Columns.Add("InOz", typeof(decimal));
                        dt.Columns.Add("inbound_invoice_no", typeof(string));

                    }
                    //end
                    //TODO: Save the data in database  
                    res = _shipmentmodel.InsetVaultTransferPackingListData(dt, Convert.ToInt16(SessionParam.UserID), shipmentid, inboundshipmentid);
                }
                List<Pakcingviewmodel> lst = new List<Pakcingviewmodel>();
                if (res == 0)
                {

                    foreach (var i in obj)
                    {
                        lst.Add(new Pakcingviewmodel()
                        {
                            barno = i.barno,
                            boxmark = i.boxmark,
                            brand = i.brand,
                            dbStatus = "inserted",
                            fineness = i.fineness,
                            hawbid_Guid = i.hawbid_Guid,
                            packinglistid = i.packinglistid,
                            shipmentid_Guid = i.shipmentid_Guid,
                            statusid = 2,
                            weight = i.weight,
                            weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                            weight_UOM_Guid = i.weight_UOM_Guid,
                            bar_type_Guid = i.bar_type_Guid,
                            action = "UPDATE"
                        });
                    }
                    //return Json(lst, JsonRequestBehavior.AllowGet);
                    var jsonResult1 = Json(lst, JsonRequestBehavior.AllowGet);
                    jsonResult1.MaxJsonLength = int.MaxValue;
                    return jsonResult1;
                }
                foreach (var i in obj)
                {
                    lst.Add(new Pakcingviewmodel()
                    {
                        barno = i.barno,
                        boxmark = i.boxmark,
                        brand = i.brand,
                        dbStatus = "",
                        fineness = i.fineness,
                        hawbid_Guid = i.hawbid_Guid,
                        packinglistid = i.packinglistid,
                        shipmentid_Guid = i.shipmentid_Guid,
                        statusid = i.statusid,
                        weight = i.weight,
                        weight_Unit = Convert.ToString(i.weight_UOM_Guid),
                        weight_UOM_Guid = i.weight_UOM_Guid,
                        bar_type_Guid = i.bar_type_Guid,
                        action = "NEW"
                    });
                }
                var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult VTPackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];

            List<PackingListViewModel> SelectedpckList = JsonConvert.DeserializeObject<List<PackingListViewModel>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<PackingListViewModel> pckListRIGHT = JsonConvert.DeserializeObject<List<PackingListViewModel>>(RightData);
            string shipmentId = Request.Form["shipmentId"];
            string hawbid = Request.Form["hawbid"];
            string outboundshipment_Guid = Request.Form["outboundshipment_Guid"];
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _transfermodel.getVaultTransferPackingListData(shipmentId, hawbid, outboundshipment_Guid);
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
        public JsonResult ROReversePackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];
            List<PackingListViewModel> SelectedpckList = JsonConvert.DeserializeObject<List<PackingListViewModel>>(SelectData);
            var LefttData = Request.Form["pckListLEFT"];
            List<PackingListViewModel> pckListLEFT = JsonConvert.DeserializeObject<List<PackingListViewModel>>(LefttData);
            var RightData = Request.Form["pckListRIGHT"];
            List<PackingListViewModel> pckListRIGHT = JsonConvert.DeserializeObject<List<PackingListViewModel>>(RightData);
            List<PackingListViewModel> OOut = new List<PackingListViewModel>();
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
        public ActionResult EditingInlineVaultTransfer_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.MultipleInboundForOutboundViewModel outbound)
        {
            List<MultipleInboundForOutboundViewModel> outboundList = new List<MultipleInboundForOutboundViewModel>();
            outboundList.Add(outbound);

            return Json(new[] { outbound }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInlineVaultTransfer_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.MultipleInboundForOutboundViewModel outbound)
        {
            return Json(new[] { outbound }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }

        ///Vishal For Ownership transfer
        public ActionResult MyOTSearch_Read([DataSourceRequest] DataSourceRequest request)
        {
            //return Json(GetOTSearchField().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            var jsonResult = Json(GetOTSearchField().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        //get shipment for release order
        public IEnumerable<OwnerChangeShipment> GetOTSearchField()
        {
            var branchid = SessionParam.User_BranchIDs;//get from session
            var data = _transfermodel.getShipmentForOT(branchid);
            //    TempData["ReleaseOrder_Guid"] = null;
            return data;
        }
        public JsonResult ChildOTRead(string shipmentid_Guid, string OTShipment_Guid, [DataSourceRequest] DataSourceRequest request)
        {

            if (OTShipment_Guid == null)
            {
                OTShipment_Guid = (string)TempData["OT_Guid"];
            }
            if (string.IsNullOrEmpty(OTShipment_Guid))
            {
                OTShipment_Guid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
            }
            var jsonResult = Json(GetInvoiceDetailsOT(shipmentid_Guid, OTShipment_Guid).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        private IEnumerable<ShipmentModel.OTInvoiceViewModel> GetInvoiceDetailsOT(string shipmentid_Guid, string releaseid_Guid)
        {
            try
            {
                string branchid = SessionParam.User_BranchIDs;
                var invoiceList = _transfermodel.GetInvoiceDetailsOT(shipmentid_Guid, releaseid_Guid);
                return invoiceList.ToList();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public JsonResult saveOwnerShipCommonData()
        {

            try
            {
                var dataa = Request.Form["data"];

                var weightdifference1 = Request.Form["weightdifference"];
                weightdifference1 = weightdifference1 == "" ? "0.00" : weightdifference1;
                decimal weightdifference = Convert.ToDecimal(weightdifference1);
                var weightdifferenceremark = Request.Form["weightdifferenceremark"];
                weightdifferenceremark = weightdifferenceremark == null ? "" : weightdifferenceremark;

                OwnerShipCommonData obj = JsonConvert.DeserializeObject<OwnerShipCommonData>(dataa);
                obj.header.createdby = Convert.ToInt16(SessionParam.UserID);
                obj.header.branchid = SessionParam.User_BranchIDs;

                List<InvoiceUDTForOT> invoiceUDTForOT = new List<InvoiceUDTForOT>();
                foreach (OTInvoiceViewModel item in obj.header.invoiceList)
                {
                    invoiceUDTForOT.Add(new InvoiceUDTForOT
                    {
                        InvoiceId = item.InvoiceId,
                        shipment_available_qty = item.AvailableQty,
                        shipment_available_weight = item.AvailableWeight,
                        OTQty = item.OTQty,
                        OTWeight = item.OTWeight,
                        shipmentInvocecommodityid = item.shipmentInvocecommodityid
                    });
                }
                DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUDTForOT);

                var pcklist = _shipmentmodel.CreateDataTable(obj.pckList);
                if (pcklist != null)
                {
                    pcklist.Columns.Remove("dbStatus");
                    pcklist.Columns.Remove("statusid");
                    pcklist.Columns.Remove("Code");
                    pcklist.Columns.Remove("Barname");
                    pcklist.Columns.Remove("invoiceno");
                    pcklist.Columns.Remove("CommodityName");
                }
                var data = _transfermodel.saveOwnerShipCommonData(obj.header, pcklist, invoiceList, weightdifference, weightdifferenceremark);
                TempData["OT_Guid"]= data["OC_Guid"];

                var res = JsonConvert.SerializeObject(data);
                //return Json(data, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }catch(Exception ex)
            {
                return null;
            }
        }

        public ActionResult selectedShipmentOfOT(Guid shipmentId, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                var branchid = SessionParam.User_BranchIDs;//get from session
                var data = _transfermodel.getShipmentForOT(branchid).Where(c => c.shipmentid_Guid == shipmentId);
                return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        //Get Packing list for OwnerShip Chnage
        public JsonResult MyOwnerPackinglist(string shipmentId, string hawbid, string bartype, string OC_Shipment_Guid, List<OTInvoiceViewModel> invoicelist)
        {
            List<string> list = new List<string>();

            List<InvoiceUDTForOT> invoiceUDTForOT = new List<InvoiceUDTForOT>();
            foreach (OTInvoiceViewModel item in invoicelist)
            {
                invoiceUDTForOT.Add(new InvoiceUDTForOT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty = item.AvailableQty,
                    shipment_available_weight = item.AvailableWeight,
                    OTQty = item.OTQty,
                    OTWeight = item.OTWeight,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUDTForOT);

            var data = _transfermodel.getOwnerPackingListData(shipmentId, hawbid, bartype, OC_Shipment_Guid, invoiceList);
            for (int i = 0; i < data.Tables.Count; i++)
            {
                list.Add(DataTableToJSONWithJSONNet(data.Tables[i]));
            }

            //return Json(list, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(list, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        //Next button add record
        public ActionResult InsertOwnershipChangeHeader(OwnershipShipmentHeader obj)
        {
            obj.createdby = Convert.ToInt16(SessionParam.UserID);
            if (obj.original_shipment_Guid != null)
            {
                obj.original_shipment_Guid = (System.Guid)(obj.original_shipment_Guid);
            }
            else
            {
                obj.original_shipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
            }

            List<InvoiceUDTForOT> invoiceUDTForOT = new List<InvoiceUDTForOT>();
            foreach (OTInvoiceViewModel item in obj.invoiceList)
            {
                invoiceUDTForOT.Add(new InvoiceUDTForOT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty = item.AvailableQty,
                    shipment_available_weight = item.AvailableWeight,
                    OTQty = item.OTQty,
                    OTWeight = item.OTWeight,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUDTForOT);

            var res = _transfermodel.InsertOwnershipChangeHeader(obj, invoiceList);

            //try
            //{
            //    TempData["OT_Guid"] = res["OT_Guid"];
            //}catch(Exception ex)
            //{
            //}
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        //Next button update record
        public ActionResult UpdateOwnershipChangeHeader(OwnershipShipmentHeader obj)
        {
            obj.createdby = Convert.ToInt16(SessionParam.UserID);

            List<InvoiceUDTForOT> invoiceUDTForOT = new List<InvoiceUDTForOT>();
            foreach (OTInvoiceViewModel item in obj.invoiceList)
            {
                invoiceUDTForOT.Add(new InvoiceUDTForOT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty = item.AvailableQty,
                    shipment_available_weight = item.AvailableWeight,
                    OTQty = item.OTQty,
                    OTWeight = item.OTWeight,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUDTForOT);

            var res = _transfermodel.UpdateOwnershipChangeHeader(obj, invoiceList);
            //return Json(res, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public ActionResult MyOwnerPackinglist_Read([DataSourceRequest] DataSourceRequest request, string shipmentId, string hawbid, string bartype, string OC_Shipment_Guid, List<OTInvoiceViewModel> invoicelist)
        {
            return Json(MyOwnerPackinglist(shipmentId, hawbid, bartype, OC_Shipment_Guid, invoicelist), JsonRequestBehavior.AllowGet);
        }

        public JsonResult OwnershipPackingListCheck()
        {
            var SelectedpckList1 = Request.Form["SelectedpckList"];
            var pckListRIGHT1 = Request.Form["pckListRIGHT"];
            string shipmentId = Request.Form["shipmentId"];
            string hawbid = Request.Form["hawbid"];
            string bartype = Request.Form["bartype"];
            string OC_Shipment_Guid = Request.Form["OC_Shipment_Guid"];
            var invoice_list = Request.Form["invoicelist"];


            List<OwnerChangePackingList> SelectedpckList = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(SelectedpckList1);
            List<OwnerChangePackingList> pckListRIGHT = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(pckListRIGHT1);
            List<OTInvoiceViewModel> invoicelist = JsonConvert.DeserializeObject<List<OTInvoiceViewModel>>(invoice_list);

            List<InvoiceUDTForOT> invoiceUDTForOT = new List<InvoiceUDTForOT>();
            foreach (OTInvoiceViewModel item in invoicelist)
            {
                invoiceUDTForOT.Add(new InvoiceUDTForOT
                {
                    InvoiceId = item.InvoiceId,
                    shipment_available_qty = item.AvailableQty,
                    shipment_available_weight = item.AvailableWeight,
                    OTQty = item.OTQty,
                    OTWeight = item.OTWeight,
                    shipmentInvocecommodityid = item.shipmentInvocecommodityid
                });
            }
            DataTable invoiceList = _shipmentmodel.CreateDataTable(invoiceUDTForOT);

            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataSet res1 = _transfermodel.getOwnerPackingListData(shipmentId, hawbid, bartype, OC_Shipment_Guid, invoiceList);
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

        public JsonResult OwnershipPackingListReverseCheck()
        {
            var SelectedpckList1 = Request.Form["SelectedpckList"];
            var pckListLEFT1 = Request.Form["pckListLEFT"];
            var pckListRIGHT1 = Request.Form["pckListRIGHT"];

            List<OwnerChangePackingList> SelectedpckList = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(SelectedpckList1);
            List<OwnerChangePackingList> pckListLEFT = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(pckListLEFT1);
            List<OwnerChangePackingList> pckListRIGHT = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(pckListRIGHT1);

            List<string> list = new List<string>();
            List<OwnerChangePackingList> OOut = new List<OwnerChangePackingList>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListLEFTDT = _shipmentmodel.CreateDataTable(pckListLEFT);
            DataTable duplicateDataDT = new DataTable();

            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            DataTable pckListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);

            duplicateDataDT = null;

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

        public ActionResult InsertOwnerPackingList()
        {
            try
            {
                var dataa = Request.Form["obj"];
                List<OwnerChangePackingList> obj = JsonConvert.DeserializeObject<List<OwnerChangePackingList>>(dataa);

                string TO_hawbid_Guid = Request.Form["TO_hawbid_Guid"]; ;
                string TO_shipmentid_Guid = Request.Form["TO_shipmentid_Guid"];

                string From_shipment_Guid = Request.Form["From_shipment_Guid"]; ;
                string From_hawbid_Guid = Request.Form["From_hawbid_Guid"];

                int userid = Convert.ToInt16(SessionParam.UserID);//session userid
                var dt = _shipmentmodel.CreateDataTable(obj);
                dt.Columns.Remove("dbStatus");
                dt.Columns.Remove("statusid");
                dt.Columns.Remove("Code");
                dt.Columns.Remove("Barname");
                dt.Columns.Remove("invoiceno");
                dt.Columns.Remove("CommodityName");
                var data = _transfermodel.InsertOwnerPackingList(dt, new Guid(TO_hawbid_Guid), new Guid(TO_shipmentid_Guid), new Guid(From_shipment_Guid), new Guid(From_hawbid_Guid), userid);
                //return Json(data, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch(Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public FileResult OTPckDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/OTPackingList.xlsx"));
            string fileName = "OTPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public FileResult Owner_DcoDownload(string filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];
            string fname = Path.Combine(path, filename);
            byte[] fileBytes = System.IO.File.ReadAllBytes(fname);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
        [HttpPost]
        public JsonResult OTRollBack(string ot_id, int statusid, string remark)
        {
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid otid_Guid = new Guid(ot_id);

            if (statusid == 51 || statusid == 53 || statusid == 54 || statusid == 64)
            {
                result = "OT STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (ot_id != "")
            {
                data = _transfermodel.OTRollBack(otid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "OT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "OUTBOUND IS CREATED";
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
        [HttpPost]
        public JsonResult OTCompleteRollBack(string ot_id, int statusid, string remark)
        {
            string result = "";
            var data = "";
            var userId = Convert.ToInt16(SessionParam.UserID);
            Guid otid_Guid = new Guid(ot_id);

            if (statusid == 51 || statusid == 53 || statusid == 54)
            {
                result = "DO STATUS NOT ROLLBACK ON THIS STATUS";
                var jsonResult1 = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult1.MaxJsonLength = int.MaxValue;
                return jsonResult1;
            }

            if (ot_id != "")
            {
                data = _transfermodel.CompleteOTRollBack(otid_Guid, userId, remark);
            }

            if (data == "0")
            {
                result = "SUCCESSFULLY ROLLBACKED";
            }
            else if (data == "-2")
            {
                result = "OT STATUS IS DIFFERENT";
            }
            else if (data == "-3")
            {
                result = "OUTBOUND IS CREATED";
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
        public ActionResult OwnerPackingList()
        {
            return PartialView("_OwnerPackingList");
        }
        public ActionResult EditingInlineRelease_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.OTInvoiceViewModel invoice)
        {
            List<OTInvoiceViewModel> listInvoice = new List<OTInvoiceViewModel>();
            listInvoice.Add(invoice);

            return Json(new[] { invoice }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInlineRelease_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.OTInvoiceViewModel invoice)
        {
            return Json(new[] { invoice }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }

        /* Release Transfer - April 2023 - By Anitha BYVAL */
        public ActionResult ReleaseROCreation(string id, string parent_shipmentid)
        {
            ReportViewer reportViewer = getTransferChallan();
            ViewBag.response = id;
            ViewBag.parent_shipmentid = parent_shipmentid;
            ViewBag.ReportViewer = reportViewer;
            Dynamicdropdown obj = new Dynamicdropdown();
            obj.ModeTransfers = obj.ModeTransferss.ToList();
            VaultTransferShipmentHeader v = new VaultTransferShipmentHeader();
            v.ModeTransfers = obj.ModeTransfers;
            return View(v);
        }
        public ActionResult MyRTSearch_Read()
        {
            //return Json(GetVTSearchField(), JsonRequestBehavior.AllowGet);
            var jsonResult = Json(GetRTSearchField(), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public IEnumerable<ShipmentForReleaseROTransfer> GetRTSearchField()
        {
            Session["OutboundShipmentGuid"] = null;
            var branchid = SessionParam.User_BranchIDs;//get from session

            var data = _transfermodel.getInBoundBoundShipmentForOutBound_ReleaseTransfer(branchid);
            return data;
        }
        public ActionResult RTCreationROInvoice(string ShipmentId, string ShipmentId_New, string AddEdit)
        {
            ViewBag.ShipmentId = ShipmentId;
            ViewBag.ShipmentIdNew = ShipmentId_New;
            ViewBag.AddEditMode = AddEdit;
            return View();
        }
        public JsonResult Insert_Update_ReleaseTransferShipment()
        {
            try
            {
                string original_shipment_Guid1 = Request.Form["original_shipment_Guid"];
                string parent_shipment_Guid1 = Request.Form["parent_shipment_Guid"];
                string RTshipment_Guid1 = Request.Form["Shipmentid_Guid_Edit"];
                Guid original_shipment_Guid = Guid.Parse(original_shipment_Guid1);
                Guid parent_shipment_Guid = Guid.Parse(parent_shipment_Guid1);

                //Vault Details
                string transfer_from_branchid1 = Request.Form["transfer_from_branchid"];
                int transfer_from_branchid = Convert.ToInt16(transfer_from_branchid1);
                string transfer_from_vault_Guid1 = Request.Form["transfer_from_vault_Guid"];
                Guid transfer_from_vault_Guid = Guid.Parse(transfer_from_vault_Guid1);
                string transfer_to_vault_Guid1 = Request.Form["transfer_to_vault_Guid"];
                Guid transfer_to_vault_Guid = Guid.Parse(transfer_to_vault_Guid1);


                string carrier_Guid1 = Request.Form["carrier_Guid"];
                Guid carrier_Guid = Guid.Parse(carrier_Guid1);
                string vehicleid1 = Request.Form["vehicleid"];
                int vehicleid = int.Parse(vehicleid1);

                string selectedtransferdate1 = Request.Form["selectedtransferdate"];
                DateTime transferdate = DateTime.Parse(selectedtransferdate1);

                string transferQtyStr = Request.Form["transferQty"];
                int transferQty = Convert.ToInt16(transferQtyStr);
                string transferWtStr = Request.Form["transferweight"];
                Decimal transferWt = Convert.ToDecimal(transferWtStr);
                Guid transfer_weight_type_Guid = Guid.Parse(Request.Form["transfer_weight_type_Guid"].ToString());
                string SelectedModeTransfers = Request.Form["SelectedModeTransfers"];
                string typeofVehical = Request.Form["typeofVehical"];
                string vehicalNo = Request.Form["vehicalNo"];
                String remarks = Request.Form["remarks"];
                int statusid = Convert.ToInt32(Request.Form["statusid"]);
                Guid RTshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                if (RTshipment_Guid1 == "Failed")
                {
                    RTshipment_Guid1 = "";
                }
                if (!string.IsNullOrEmpty(RTshipment_Guid1))
                {
                    RTshipment_Guid = Guid.Parse(RTshipment_Guid1);
                }
                else
                {
                    RTshipment_Guid = new Guid("00000000-0000-0000-0000-000000000000");
                }
                string ReleaseTransfer = Request.Form["ReleaseTransfer"];
                List<ShipmentModel.VaultTransfer.ReleaseDetail_DataTable> RT = JsonConvert.DeserializeObject<List<ShipmentModel.VaultTransfer.ReleaseDetail_DataTable>>(ReleaseTransfer);
                var RTDataTable = _shipmentmodel.CreateDataTable(RT);
                var result = _transfermodel.Insert_Update_ReleaseTransferShipment(RTshipment_Guid, original_shipment_Guid, parent_shipment_Guid, transfer_from_branchid, transfer_from_vault_Guid, transfer_to_vault_Guid, carrier_Guid, vehicleid, transferdate, transferQty, transferWt, transfer_weight_type_Guid, SelectedModeTransfers, typeofVehical, vehicalNo, statusid, remarks, RTDataTable);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ChildReleaseReadForRT(string shipmentid_Guid, string releaseid_Guid,string shipmentIdGuid_new, [DataSourceRequest] DataSourceRequest request)

        {
            try
            {
                if (string.IsNullOrEmpty(releaseid_Guid))
                {
                    releaseid_Guid = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
                }
                if (string.IsNullOrEmpty(shipmentIdGuid_new))
                {
                    shipmentIdGuid_new = Guid.Parse("00000000-0000-0000-0000-000000000000").ToString();
                }
                var invoiceList = _transfermodel.GetInvoiceDetail_ReleaseTransfer(shipmentid_Guid, releaseid_Guid, shipmentIdGuid_new);
                var jsonResult = Json(invoiceList, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return null;
            }
        }
        public ActionResult getReleaseReadForRT(string shipmentid_Guid, string shipmentid_Guid_New, string AddEdit)
        {
            //return Json(GetDeliveryCreationlist().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            //var res = Json(getReleaseDetailForRT(shipmentid_Guid), JsonRequestBehavior.AllowGet);
            if (shipmentid_Guid_New == "" || shipmentid_Guid_New == null)
                shipmentid_Guid_New = "00000000-0000-0000-0000-000000000000";
            var res = _transfermodel.GetReleaseDetail_ReleaseTransfer(shipmentid_Guid, shipmentid_Guid_New,AddEdit);
            List<string> list = new List<string>();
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
        //public DataSet getReleaseDetailForRT(string shipmentid_Guid)
        //{
        //    try
        //    {

        //        var invoiceList = _transfermodel.GetReleaseDetail_ReleaseTransfer(shipmentid_Guid);
        //        return invoiceList;
        //    }
        //    catch (Exception ex)
        //    {
        //        //Log.Error("Error : " + ex.Message);
        //        return null;
        //    }
        //}
        public ActionResult EditingInline_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer product)
        {
            return Json(new[] { product }.ToDataSourceResult(request, ModelState));

        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingInline_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer product)
        {
            return Json(new[] { product }.ToDataSourceResult(request, ModelState));
        }

        [HttpPost]
        public JsonResult MyReleaseTransferPackinglist()
        {
            try
            {
                string from_shipmentid = Request.Form["from_shipment_Guid"];
                string to_shipmentid = Request.Form["to_shipmentid_guid"];
                string AddEdit = Request.Form["AddEdit"];
                Guid from_shipment_Guid = Guid.Parse(from_shipmentid);
                Guid to_shipment_Guid = Guid.Parse(to_shipmentid);
                string ReleaseTransfer = Request.Form["VaultTransferReleaseOrder_ReleaseTransfer"];
                List<ShipmentModel.VaultTransfer.ReleaseTransfer_DataTable> RT = JsonConvert.DeserializeObject<List<ShipmentModel.VaultTransfer.ReleaseTransfer_DataTable>>(ReleaseTransfer);
                var RTDataTable = _shipmentmodel.CreateDataTable(RT);

                List<string> list = new List<string>();
                var res = _transfermodel.getReleaseTransferPackingListData(from_shipmentid, to_shipmentid, AddEdit, RTDataTable);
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
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult RTPackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];

            List<RTPackingListViewModel> SelectedpckList = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(SelectData);
            var RightData = Request.Form["pckListRIGHT"];
            List<RTPackingListViewModel> pckListRIGHT = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(RightData);
            List<string> list = new List<string>();
            DataTable SelectedpckListDT = _shipmentmodel.CreateDataTable(SelectedpckList);
            DataTable pckListRIGHTDT = _shipmentmodel.CreateDataTable(pckListRIGHT);
            string from_shipmentid = Request.Form["from_shipment_Guid"];
            string to_shipmentid = Request.Form["to_shipmentid_guid"];
            string AddEdit = Request.Form["AddEdit"];
            Guid from_shipment_Guid = Guid.Parse(from_shipmentid);
            Guid to_shipment_Guid = Guid.Parse(to_shipmentid);
            string ReleaseTransfer = Request.Form["VaultTransferReleaseOrder_ReleaseTransfer"];
            List<ShipmentModel.VaultTransfer.ReleaseTransfer_DataTable> RT = JsonConvert.DeserializeObject<List<ShipmentModel.VaultTransfer.ReleaseTransfer_DataTable>>(ReleaseTransfer);
            var RTDataTable = _shipmentmodel.CreateDataTable(RT);
            DataSet res1 = _transfermodel.getReleaseTransferPackingListData(from_shipmentid, to_shipmentid, AddEdit, RTDataTable);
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
            }
            if (duplicateDataDT == null)
            {
                foreach (DataRow dr in SelectedpckListDT.Rows)
                {
                    dr["New_Old"] = "New";
                }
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
                    ExceptionLogging.SendErrorToText(ex);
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
        public JsonResult RTReversePackingListCheck()
        {
            var SelectData = Request.Form["SelectedpckList"];
            List<RTPackingListViewModel> SelectedpckList = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(SelectData);
            var LefttData = Request.Form["pckListLEFT"];
            List<RTPackingListViewModel> pckListLEFT = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(LefttData);
            var RightData = Request.Form["pckListRIGHT"];
            List<RTPackingListViewModel> pckListRIGHT = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(RightData);
            List<RTPackingListViewModel> OOut = new List<RTPackingListViewModel>();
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
        [HttpPost]
        public JsonResult Insert_RTpackingListDetails()
        {
            try
            {
                Dictionary<string, string> result ;
                string shipmentid_to_string = Request.Form["shipmentid_guid_to"].ToString();
                Guid shipmentid_to = Guid.Parse(shipmentid_to_string);
                var dataa = Request.Form["data"];
                List<RTPackingListViewModel> obj = JsonConvert.DeserializeObject<List<RTPackingListViewModel>>(dataa);
                var dt = new DataTable();
                List<RTPackingListModel> list = new List<RTPackingListModel>();
                // convert model in dataset
                if (obj != null)
                {
                    foreach(var packing in obj)
                    {
                        RTPackingListModel temp = new RTPackingListModel();
                        temp.packinglistid_to = packing.packinglistid_to;
                        temp.parent_packinglist_Guid = packing.parent_packinglist_Guid;
                        temp.hawbid_Guid_to = packing.hawbid_Guid;
                        temp.inbound_invoice_no = packing.inbound_invoice_no;
                        temp.outbound_invoice_no = packing.outbound_invoice_no;
                        temp.shipmentInvocecommodityid_to = packing.shipmentInvocecommodityid;
                        temp.shipmentInvoceid_to = packing.shipmentInvoceid;
                        temp.barno = packing.barno;
                        temp.commoditytypeid = packing.commoditytypeid;
                        temp.old_new = packing.New_Old;
                        if (packing.releaserorderid_guid == "" || packing.releaserorderid_guid == null)
                            temp.releaserorderid_guid = "00000000-0000-0000-0000-000000000000";
                        else
                            temp.releaserorderid_guid = packing.releaserorderid_guid;
                        list.Add(temp);
                    }

                    dt = _shipmentmodel.CreateDataTable(list);
                    if (dt != null)
                    {
                    }
                    else
                    {

                        dt = new DataTable();
                        dt.Columns.Add("packinglistid_to", typeof(Guid));
                        dt.Columns.Add("parent_packinglist_Guid", typeof(Guid));
                        dt.Columns.Add("barno", typeof(string));
                        dt.Columns.Add("hawbid_Guid_to", typeof(Guid));
                        dt.Columns.Add("shipmentInvoceid_to", typeof(Guid));
                        dt.Columns.Add("shipmentInvocecommodityid_to", typeof(Guid));
                        dt.Columns.Add("inbound_invoice_no", typeof(string));
                        dt.Columns.Add("outbound_invoice_no", typeof(string));
                        dt.Columns.Add("commoditytypeid", typeof(Guid));
                        dt.Columns.Add("old_new", typeof(string));
                        dt.Columns.Add("releaserorderid_guid", typeof(string));
                    }
                    //end
                    
                }
                //TODO: Save the data in database  
                result = _transfermodel.InsetRTPackingListData(dt, Convert.ToInt16(SessionParam.UserID), shipmentid_to);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetReleaseTransferDetails_Edit(string shipmentid_Guid, string parent_shipmentid_Guid)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _transfermodel.GetReleaseTransferDetailForEdit(shipmentid_Guid,parent_shipmentid_Guid);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                //try
                //{
                //    TempData["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
                //    Session["OutboundShipmentGuid"] = obj.Tables[1].Rows[0][0].ToString();
                //    //    TempData["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
                //    Session["Customer_Group_Guid"] = obj.Tables[4].Rows[0][0];
                //}
                //catch (Exception) { }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return null;
            }
        }

        /* End of Release Transfer - April 2023 - By Anitha BYVAL */

        #region DOTNumber
        [NoDirectAccessAttribute]
        public ActionResult DOTNumber()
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
            return View();
        }

        public ActionResult DOTNumberCreation(string id, string actionname)
        {
            ViewBag.response = id;
            ViewBag.actionname = actionname;
            return View();
        }

        public ActionResult UpdateDOTDetails(string id, string selectedDOTDetail)
        {
            ViewBag.response = id;
            ViewBag.selectedDOTDetail = selectedDOTDetail;
            return View();
        }
        private IEnumerable<ShipmentModel.Delivery.DeliveryOutDocument> GetDOTDocDetails()
        {
            var data = new List<ShipmentModel.Delivery.DeliveryOutDocument>();
            ShipmentModel.Delivery.DeliveryOutDocument data1 = new ShipmentModel.Delivery.DeliveryOutDocument();
            data1.document_type = "DOC";
            data1.filename = "DOTNumberDoc";
            data1.remarks = "";

            data.Add(data1);
            ShipmentModel.Delivery.DeliveryOutDocument data2 = new ShipmentModel.Delivery.DeliveryOutDocument();
            data2.document_type = "Xls";
            data2.filename = "DOTNumberExcel";
            data2.remarks = "";

            data.Add(data2);

            var res = JsonConvert.SerializeObject(data);
            return data;
        }

        public ActionResult DOTDocRead([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetDOTDocDetails().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult SearchMovementForDOT(string SearchMovementForDOT)
        {
            ViewBag.response = SearchMovementForDOT;
            return View();
        }
        //Get Search List and Bind DOT Chnage Grid
        [HttpPost]
        public JsonResult SearchPendingDOTDetails(DOTNumberSearchModel obj, string SelectedMovement, [DataSourceRequest] DataSourceRequest request)
        {
            if (string.IsNullOrEmpty(obj.Mawbno))
            {
                obj.Mawbno = null;
            }
            if (string.IsNullOrEmpty(obj.ShipperGuidstr))
            {
                obj.ShipperGuid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                obj.ShipperGuid = Guid.Parse(obj.ShipperGuidstr);
            }
            if (string.IsNullOrEmpty(obj.ConsigneeGuidstr))
            {
                obj.ConsigneeGuid = new Guid("00000000-0000-0000-0000-000000000000");
            }
            else
            {
                obj.ConsigneeGuid = Guid.Parse(obj.ConsigneeGuidstr);
            }
            if (string.IsNullOrEmpty(obj.BranchIdstr))
            {
                obj.BranchId = SessionParam.User_BranchIDs;

            }
            else
            {
                obj.BranchId = obj.BranchIdstr;
            }
            if (string.IsNullOrEmpty(obj.InvoiceNo))
            {
                obj.InvoiceNo = null;
            }
            if (obj.MovementDateFrom != "" && obj.MovementDateFrom != null)
            {
                DateTime dt = Convert.ToDateTime(obj.MovementDateFrom, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.MovementDateFrom = dt.ToString("MM/dd/yyyy");
            }
            if (obj.MovementDateTo != "" && obj.MovementDateTo != null)
            {
                DateTime dt = Convert.ToDateTime(obj.MovementDateTo, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.MovementDateTo = dt.ToString("MM/dd/yyyy");
            }
            DataTable selectedMovementDT;
            if (SelectedMovement != null)
            {
                List<SelectedMovement_DOT> SelectedMovementList = JsonConvert.DeserializeObject<List<SelectedMovement_DOT>>(SelectedMovement);
                selectedMovementDT = _shipmentmodel.CreateDataTable(SelectedMovementList);
            }
            else
            {
                List<DOTDetail_DataTable> SelectedMovementList = new List<DOTDetail_DataTable>();
                selectedMovementDT = _shipmentmodel.CreateDataTable(SelectedMovementList);
            }

            var data = _transfermodel.SearchPendingDOTDetails(obj, selectedMovementDT);
            //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            //var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            //jsonResult.MaxJsonLength = int.MaxValue;
            //return jsonResult;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        //Insert DOT Detail
        [HttpPost]
        public JsonResult InsertUpdateDOTDetail(DOTDetail_Model obj, List<HttpPostedFileBase> postedFiles)
        {
            try
            {
                List<DOTDocument_DataTable> lstDocs = new List<DOTDocument_DataTable>();
                string FileName = "";
                HttpFileCollectionBase files = Request.Files;
                string docTypesNew = Request.Form["DOTDocument"];
                List<DOTDocument_DataTable> dtdoc = JsonConvert.DeserializeObject<List<DOTDocument_DataTable>>(docTypesNew);
                for (int i = 0; i < files.Count; i++)
                {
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
                        fname = DateTime.Now.ToString("ddMMyyyyHHmmss") + file.FileName;
                        FileName = file.FileName;
                    }

                    string name = fname;
                    name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                    fname = name;
                    FileName = name;

                    // string path = Server.MapPath("~/Uploads/");
                    string path = ConfigurationManager.AppSettings["UploadFilePath"];
                    // Get the complete folder path and store the file inside it.    
                    string filepath = Path.Combine(path, fname);

                    file.SaveAs(filepath);
                    lstDocs.Add(new DOTDocument_DataTable
                    {
                        doc_type = dtdoc[i].doc_type,
                        filename = FileName,
                        filepath = filepath,
                    });
                }
                DOTDetail_Model dotDetail = new DOTDetail_Model();
                string dotHeaderGuid = Request.Form["dotheaderguid"];
                if (dotHeaderGuid != "" && dotHeaderGuid != null)
                {
                    dotDetail.DOT_HeaderGuid = Guid.Parse(dotHeaderGuid);
                }
                else
                {
                    dotDetail.DOT_HeaderGuid = new Guid("00000000-0000-0000-0000-000000000000");
                }

                dotDetail.DOTNumber = Request.Form["dotnumber"];
                dotDetail.TransportationCost = Decimal.Parse(Request.Form["transportationCost"] == "" ? "0" : Request.Form["transportationCost"]);
                dotDetail.LiabilityCharge = Decimal.Parse(Request.Form["liablityCharge"] == "" ? "0" : Request.Form["liablityCharge"]);
                dotDetail.Total_invoicevalue = Decimal.Parse(Request.Form["Total_invoicevalue"]);
                dotDetail.HolidayCharge = Decimal.Parse(Request.Form["holidayCharge"] == "" ? "0" : Request.Form["holidayCharge"]);
                dotDetail.handlingcharge = Decimal.Parse(Request.Form["handlingcharge"] == "" ? "0" : Request.Form["handlingcharge"]);
                dotDetail.Windowcharge = Decimal.Parse(Request.Form["Windowcharge"] == "" ? "0" : Request.Form["Windowcharge"]);
                dotDetail.AdditionalDelivery = Decimal.Parse(Request.Form["AdditionalDelivery"] == "" ? "0" : Request.Form["AdditionalDelivery"]);
                dotDetail.localdelcharg = Decimal.Parse(Request.Form["localdelcharg"] == "" ? "0" : Request.Form["localdelcharg"]);
                dotDetail.Remarks = Request.Form["remark"];
                dotDetail.AddedBy = Convert.ToInt16(SessionParam.UserID);
                dotDetail.IsApproved = Convert.ToInt16(Request.Form["isapproved"] == "" ? "0" : Request.Form["isapproved"]);
                dotDetail.AddEditApprove = Request.Form["AddEditApprove"];
                dotDetail.ConsigneeGuid = Guid.Parse(Request.Form["Consignee_Guid"]);
                dotDetail.LiabilityPercentage = Request.Form["liabilityPercentage"];
                var dotDate = Request.Form["DOTDate"];
                if (dotDate != "" && dotDate != null)
                {
                    DateTime dt = Convert.ToDateTime(dotDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    dotDetail.DOTDate = dt.ToString("MM/dd/yyyy");
                }
                DataTable DOTDocument = _shipmentmodel.CreateDataTable(lstDocs);
                var dotdetailstring = Request.Form["DOTDetail"];
                List<DOTDetail_DataTable> Pending_DOTList = JsonConvert.DeserializeObject<List<DOTDetail_DataTable>>(dotdetailstring);
                foreach (var dot in Pending_DOTList)
                {
                    DateTime? dt = dot.movementdate == "" ? (DateTime?)null : Convert.ToDateTime(dot.movementdate);
                    dot.movementdate = dt?.ToString("MM/dd/yyyy");
                    dt = dot.transferdate == "" ? (DateTime?)null : Convert.ToDateTime(dot.transferdate);
                    dot.transferdate = dt?.ToString("MM/dd/yyyy");
                    dt = dot.vaultindate == "" ? (DateTime?)null : Convert.ToDateTime(dot.vaultindate);
                    dot.vaultindate = dt?.ToString("MM/dd/yyyy");
                }
                DataTable Pending_DOTDetail = _shipmentmodel.CreateDataTable(Pending_DOTList);
                var data = _transfermodel.InsertUpdateDOTDetail(dotDetail, DOTDocument, Pending_DOTDetail);

                var res = JsonConvert.SerializeObject(lstDocs);
                //return Json(res, JsonRequestBehavior.AllowGet);
                if (data["ReturnStatus"] == "SUCCESS")
                {
                    var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                else
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }

                //return 0;
            }
            catch (Exception ex)
            {
                //Log.Error("Error : " + ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult CancelDOTDetail()
        {
            try
            {
                CancelDOTDetail_Model dotDetail = new CancelDOTDetail_Model();
                string dotHeaderGuid = Request.Form["dotheaderguid"];
                if (dotHeaderGuid != "" && dotHeaderGuid != null)
                {
                    dotDetail.DOT_HeaderId = Guid.Parse(dotHeaderGuid);
                }
                else
                {
                    dotDetail.DOT_HeaderId = new Guid("00000000-0000-0000-0000-000000000000");
                }
                dotDetail.remarks = Request.Form["remark"];
                dotDetail.CancelledBy = Convert.ToInt16(SessionParam.UserID);
                var data = _transfermodel.CancelDOTDetail(dotDetail);
                //return Json(res, JsonRequestBehavior.AllowGet);
                if (data["ReturnStatus"] == "SUCCESS")
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(data["Retmessage"], JsonRequestBehavior.AllowGet);
                }

                //return 0;
            }
            catch (Exception ex)
            {
                //Log.Error("Error : " + ex.Message);
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        //Get DOTNumber Main List
        [HttpPost]
        public JsonResult SearchDOTMainList(DOTMainListSearchModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            if (string.IsNullOrEmpty(obj.Mawbno))
            {
                obj.Mawbno = null;
            }
            if (string.IsNullOrEmpty(obj.ConsigneeGuidstr))
            {
                obj.ConsigneeGuid = null;
            }
            else
            {
                obj.ConsigneeGuid = Guid.Parse(obj.ConsigneeGuidstr);
            }
            if (string.IsNullOrEmpty(obj.InvoiceNo))
            {
                obj.InvoiceNo = null;
            }
            if (obj.MovementDateFrom != "" && obj.MovementDateFrom != null)
            {
                DateTime dt = Convert.ToDateTime(obj.MovementDateFrom, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.MovementDateFrom = dt.ToString("MM/dd/yyyy");
            }
            if (obj.MovementDateTo != "" && obj.MovementDateTo != null)
            {
                DateTime dt = Convert.ToDateTime(obj.MovementDateTo, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.MovementDateTo = dt.ToString("MM/dd/yyyy");
            }
            if (obj.DOTDateFrom != "" && obj.DOTDateFrom != null)
            {
                DateTime dt = Convert.ToDateTime(obj.DOTDateFrom, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.DOTDateFrom = dt.ToString("MM/dd/yyyy");
            }
            if (obj.DOTDateTo != "" && obj.DOTDateTo != null)
            {
                DateTime dt = Convert.ToDateTime(obj.DOTDateTo, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                obj.DOTDateTo = dt.ToString("MM/dd/yyyy");
            }
            if (string.IsNullOrEmpty(obj.BranchId))
            {
                obj.BranchId = SessionParam.User_BranchIDs;
            }
            var data = _transfermodel.SearchDOTMainList(obj);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        [HttpPost]
        public ActionResult GetDOTDetailByDOTHeaderId(string DOT_HeaderGuid, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                if (DOT_HeaderGuid != "")
                {
                    List<string> res = new List<string>();

                    //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                    var obj = _transfermodel.GetDOTDetailByDOTHeaderId(DOT_HeaderGuid);
                    for (int i = 0; i < obj.Tables.Count; i++)
                    {
                        res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                    }
                    //return Json(res, JsonRequestBehavior.AllowGet);
                    var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                else
                {
                    //return Json("", JsonRequestBehavior.AllowGet);
                    var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion

       
    }
}