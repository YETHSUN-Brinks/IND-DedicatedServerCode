using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.Reporting.WebForms;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using WMS.CustomAuthentication;

namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class ReportController : Controller
    {
        DeliveryDataInfo _ReportDeliveryModel = new DeliveryDataInfo();
        MasterDataInfo masterModel = new MasterDataInfo();
        DataInfo dataModel = new DataInfo();
        CommonBAL _commonbal = new CommonBAL();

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

        [NoDirectAccessAttribute]
        public ActionResult DeliveryChallanReport()
        {
            return View();
        }
        
        [HttpPost]
        public JsonResult SearchDelivery_Order(string branchid, string shipper_customer_guid, string consignee_customer_guid, string deliveryparty_guid, string deliveryorderDate_From, string deliveryorderDate_To, string deliverydate_From, string deliverydate_To, string mawbno, [DataSourceRequest] DataSourceRequest request)
        {
            if (shipper_customer_guid == "")
            {
                shipper_customer_guid = null;
            }
            if (consignee_customer_guid == "")
            {
                consignee_customer_guid = null;
            }
            if (deliveryparty_guid == "")
            {
                deliveryparty_guid = null;
            }
            if (deliveryorderDate_From != "" && deliveryorderDate_From != null)
            {
                // DateTime dt = DateTime.Parse(deliveryorderDate_From);
                DateTime dt = Convert.ToDateTime(deliveryorderDate_From, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                deliveryorderDate_From = dt.ToString("yyyy/MM/dd");
            }
            else
            {
                deliveryorderDate_From = null;
            }
            if (deliveryorderDate_To != "" && deliveryorderDate_To != null)
            {
                //DateTime dt = DateTime.Parse(deliveryorderDate_To);
                DateTime dt = Convert.ToDateTime(deliveryorderDate_To, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                deliveryorderDate_To = dt.ToString("yyyy/MM/dd");
            }
            else
            {
                deliveryorderDate_To = null;
            }
            if (deliverydate_From != "" && deliverydate_From != null)
            {
                //DateTime dt = DateTime.Parse(deliverydate_From);
                DateTime dt = Convert.ToDateTime(deliverydate_From, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                deliverydate_From = dt.ToString("yyyy/MM/dd");
            }
            else
            {
                deliverydate_From = null;
            }

            if (deliverydate_To != "" && deliverydate_To != null)
            {
                // DateTime dt = DateTime.Parse(deliverydate_To);
                DateTime dt = Convert.ToDateTime(deliverydate_To, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                deliverydate_To = dt.ToString("yyyy/MM/dd");
            }
            else
            {
                deliverydate_To = null;
            }

            var data = _ReportDeliveryModel.SearchDelivery_Order(branchid, shipper_customer_guid, consignee_customer_guid, deliveryparty_guid, deliveryorderDate_From, deliveryorderDate_To, deliverydate_From, deliverydate_To, mawbno);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }


        public ActionResult DeliverySSRReport(string id)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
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
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("deliveryorder_Guid", id);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        [NoDirectAccessAttribute]
        public ActionResult ConsigneeReport()
        {
            return View();
        }

        //AnithaByval 27Jun2023 - ConsigneeRport
        public ActionResult ConsigneeSSRSReport(string BranchId, string CustId, string InventoryDate, string MawbNo, string ReportType)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (CustId == "")
            {
                CustId = null;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (InventoryDate != "" && InventoryDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                InventoryDate = null;
            }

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
            // var reportPath = _commonbal.GetConsigneeReportName(CustId, "ConsigneeReport");
            var reportPath = ReportType;
            if (reportPath != "")
            {
                rptViewer.ServerReport.ReportPath = "/" + reportPath;
            }
            else
            {

                //rptViewer.ServerReport.ReportPath = "/rptConsigneeReport";
                rptViewer.ServerReport.ReportPath = "/rptConsigneeReport_CommonFormat";
            }
            //rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[5];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("consignee_customer_id", CustId);
            Param[2] = new ReportParameter("mawbno", MawbNo);
            Param[3] = new ReportParameter("inventory_from", InventoryDate);
            Param[4] = new ReportParameter("inventory_to", InventoryDate);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public JsonResult EODStatusInConsigneeReport(string BranchId, string InventoryFromDate, string InventoryToDate)
        {
            EODStatusInConsigneeReportModel EODStatus = new EODStatusInConsigneeReportModel();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (InventoryFromDate != "" && InventoryFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryFromDate = dt.ToString("MM/dd/yyyy");
            }
            if (InventoryToDate != "" && InventoryToDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryToDate = dt.ToString("MM/dd/yyyy");
            }

            //EODStatus = _commonbal.GetEODStatusInConsigneeReport(BranchId, InventoryFromDate, InventoryToDate);
            var data = _commonbal.GetEODStatusInConsigneeReport(BranchId, InventoryFromDate, InventoryToDate);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult EODStatus()
        {
            return View();
        }
        //public ActionResult ConsigneeSSRSReport(string BranchId, string CustId, string VaultInFromDate, string VaultInToDate, string MawbNo, string ShipmentCreationFromDate, string ShipmentCreationToDate)
        //{
        //    Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
        //    if (BranchId == "")
        //    {
        //        BranchId = SessionParam.User_BranchIDs;
        //    }
        //    if (CustId == "")
        //    {
        //        CustId = null;
        //    }
        //    if (MawbNo == "")
        //    {
        //        MawbNo = null;
        //    }
        //    if (VaultInFromDate != "" && VaultInFromDate != null)
        //    {
        //        //DateTime dt = DateTime.Parse(VaultInFromDate);
        //        DateTime dt = Convert.ToDateTime(VaultInFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        VaultInFromDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    else
        //    {
        //        VaultInFromDate = null;
        //    }
        //    if (VaultInToDate != "" && VaultInToDate != null)
        //    {
        //        //DateTime dt = DateTime.Parse(VaultInToDate);
        //        DateTime dt = Convert.ToDateTime(VaultInToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        VaultInToDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    else
        //    {
        //        VaultInToDate = null;
        //    }


        //    if (ShipmentCreationFromDate != "" && ShipmentCreationFromDate != null)
        //    {
        //        DateTime dt = Convert.ToDateTime(ShipmentCreationFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        ShipmentCreationFromDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    else
        //    {
        //        ShipmentCreationFromDate = null;
        //    }
        //    if (ShipmentCreationToDate != "" && ShipmentCreationToDate != null)
        //    {
        //        DateTime dt = Convert.ToDateTime(ShipmentCreationToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
        //        ShipmentCreationToDate = dt.ToString("MM/dd/yyyy");
        //    }
        //    else
        //    {
        //        ShipmentCreationToDate = null;
        //    }

        //    // ProcessingMode will be Either Remote or Local  
        //    rptViewer.ProcessingMode = ProcessingMode.Remote;
        //    rptViewer.SizeToReportContent = true;
        //    rptViewer.ZoomMode = ZoomMode.PageWidth;
        //    rptViewer.Width = Unit.Percentage(100);
        //    rptViewer.Height = Unit.Percentage(100);
        //    rptViewer.AsyncRendering = false;
        //    rptViewer.ShowPrintButton = true;
        //    rptViewer.ShowParameterPrompts = false;

        //    string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
        //    string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
        //    string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
        //    IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);

        //    rptViewer.ServerReport.ReportServerCredentials = irsc;
        //    rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
        //    rptViewer.ServerReport.ReportPath = "/WMS_ConsigneeRegister";
        //    // rptViewer.ServerReport.ReportPath = "/Untitled";

        //    //string ReportId = TempData.Peek("ReportId").ToString();
        //    //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

        //    ReportParameter[] Param = new ReportParameter[7];
        //    Param[0] = new ReportParameter("branchids", BranchId);
        //    Param[1] = new ReportParameter("consignee_customer_id", CustId);
        //    Param[2] = new ReportParameter("vaultindate_from", VaultInFromDate);
        //    Param[3] = new ReportParameter("vaultindate_to", VaultInToDate);
        //    Param[4] = new ReportParameter("mawbno", MawbNo);
        //    Param[5] = new ReportParameter("shipmentcreation_from", ShipmentCreationFromDate);
        //    Param[6] = new ReportParameter("shipmentcreation_to", ShipmentCreationToDate);

        //    rptViewer.ServerReport.SetParameters(Param);
        //    //rptViewer.ServerReport.Refresh();
        //    ViewBag.ReportViewer = rptViewer;
        //    return View("SSRSReport");
        //}


        [NoDirectAccessAttribute]
        public ActionResult StockRegistrationReport()
        {
            return View();
        }
        public ActionResult StockRegisterSSRSReport(string BranchId, string MawbNo, string ShipperId, string ConsigneeId)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchID;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (ShipperId == "")
            {
                ShipperId = null;
            }
            if (ConsigneeId == "")
            {
                ConsigneeId = null;
            }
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
            rptViewer.ServerReport.ReportPath = "/WMS_BranchStockRegiste";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[4];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("mawbno", MawbNo);
            Param[2] = new ReportParameter("shipperid", ShipperId);
            Param[3] = new ReportParameter("consigneeid", ConsigneeId);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        [NoDirectAccessAttribute]
        public ActionResult DailyStockRegisterReport()
        {
            return View();
        }
        public ActionResult DailyStockRegisterSSRSReport(string BranchId, string MawbNo, string ShipperId, string ConsigneeId, string ReportDate, string Commodity)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchID;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (ShipperId == "")
            {
                ShipperId = null;
            }
            if (ConsigneeId == "")
            {
                ConsigneeId = null;
            }
            if (Commodity == "")
            {
                Commodity = null;
            }
            if (ReportDate != "" && ReportDate != null)
            {
                DateTime dt = Convert.ToDateTime(ReportDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ReportDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ReportDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/WMS_DailyStockRegister";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[6];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("mawbno", MawbNo);
            Param[2] = new ReportParameter("shipperid", ShipperId);
            Param[3] = new ReportParameter("consigneeid", ConsigneeId);
            Param[4] = new ReportParameter("reportdate", ReportDate);
            Param[5] = new ReportParameter("Commodity", Commodity);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        [NoDirectAccessAttribute]
        public ActionResult ShipperReport()
        {
            return View();
        }

        public ActionResult ShipperSSRSReport(string BranchId, string CustId, string InventoryDate, string MawbNo)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (CustId == "")
            {
                CustId = null;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (InventoryDate != "" && InventoryDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryDate = dt.ToString("dd/MM/yyyy");
            }
            else
            {
                InventoryDate = null;
            }
            var Date = InventoryDate;
            if (Date != "" && Date != null)
            {
                DateTime dt = Convert.ToDateTime(Date, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                Date = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                Date = null;
            }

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
            //var reportPath = _commonbal.GetConsigneeReportName(CustId, "ConsigneeReport");
            var reportPath = dataModel.GetReportType(CustId, Date, "Shipper");

            if (reportPath != "")
            {
                rptViewer.ServerReport.ReportPath = "/" + reportPath;
            }

            //rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[6];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("shipper_customer_id", CustId);
            Param[2] = new ReportParameter("commodityGroup", "");
            Param[3] = new ReportParameter("mawbno", MawbNo);
            Param[4] = new ReportParameter("ftwz", "NO");
            Param[5] = new ReportParameter("Date", InventoryDate);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        public ActionResult AdminReport()
        {
            AdminReportModel model = new AdminReportModel();
            return View(model);
        }


        public ActionResult GetCommodityGroup()
        {
            List<CommodityGroupViewModel> lst = new List<CommodityGroupViewModel>();
            foreach (var item in dataModel.GetCommodityGroupNew())
            {
                CommodityGroupViewModel vm = new CommodityGroupViewModel();
                vm.guid = item.guid;
                vm.name = item.name;
                lst.Add(vm);
            }

            var jsonResult = Json(lst, JsonRequestBehavior.AllowGet);
            return jsonResult;
        }
       // [NoDirectAccessAttribute]
        public ActionResult BarDetailsReport()
        {
            return View();
        }
        public ActionResult GetBarDetailReport(string BranchId, string CustId, string SelectedDate, string CommodityGroupID, string MawbNo)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (CustId == "")
            {
                CustId = null;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (SelectedDate != "" && SelectedDate != null)
            {
                DateTime dt = Convert.ToDateTime(SelectedDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                SelectedDate = dt.ToString("dd/MM/yyyy");
            }

            if (CommodityGroupID == "")
            {
                CommodityGroupID = null;
            }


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
            rptViewer.ServerReport.ReportPath = "/WMS_BarStatusReport";


            ReportParameter[] Param = new ReportParameter[5];


            Param[0] = new ReportParameter("shipperid", CustId);
            Param[1] = new ReportParameter("commoditygroupid", CommodityGroupID);
            Param[2] = new ReportParameter("branchid", BranchId);
            Param[3] = new ReportParameter("mawbno", MawbNo);
            Param[4] = new ReportParameter("date", SelectedDate);


            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");

        }
        [HttpPost]
        public ActionResult AdminReport(AdminReportModel reportModel)
        {
            ReportViewer rptViewer = new ReportViewer();
            string path = string.Empty;

            reportModel.FromDate = null;
            reportModel.ToDate = null;

            //if (!string.IsNullOrEmpty(reportModel.FromDate))
            //{
            //    DateTime dt = Convert.ToDateTime(reportModel.FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //    reportModel.FromDate = dt.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    reportModel.FromDate = null;
            //}

            //if (!string.IsNullOrEmpty(reportModel.ToDate))
            //{
            //    DateTime dt = Convert.ToDateTime(reportModel.ToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            //    reportModel.ToDate = dt.ToString("MM/dd/yyyy");
            //}
            //else
            //{
            //    reportModel.ToDate = null;
            //}

            path = GetAdminReportPath(reportModel.SelectedReportType);
            rptViewer = ConfigureReportViewer(path);
            ReportParameter[] Param = SetAdminReportParams(reportModel.SelectedReportType, reportModel.FromDate, reportModel.ToDate, Convert.ToString(reportModel.Days),reportModel.yearmonth);
            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        [NoDirectAccessAttribute]
        public ActionResult FTWZReport()
        {
            return View();
        }

        public ActionResult FTWZSSRSReport(string BranchId, string FTWZGuid, string MawbNo, string VaultInFromDate, string VaultInToDate, string ClearanceFromDate, string ClearanceToDate, string CustId)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (FTWZGuid == "")
            {
                FTWZGuid = "00000000-0000-0000-0000-000000000000";
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (VaultInFromDate != "" && VaultInFromDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInFromDate);
                DateTime dt = Convert.ToDateTime(VaultInFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                VaultInFromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                VaultInFromDate = null;
            }
            if (VaultInToDate != "" && VaultInToDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInToDate);
                DateTime dt = Convert.ToDateTime(VaultInToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                VaultInToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                VaultInToDate = null;
            }

            if (ClearanceFromDate != "" && ClearanceFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(ClearanceFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ClearanceFromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ClearanceFromDate = null;
            }
            if (ClearanceToDate != "" && ClearanceToDate != null)
            {
                DateTime dt = Convert.ToDateTime(ClearanceToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ClearanceToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ClearanceToDate = null;
            }

            if (CustId == "" || CustId == null)
            {
                CustId = "00000000-0000-0000-0000-000000000000";
            }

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
            rptViewer.ServerReport.ReportPath = "/WMS_FTWZ_BalStockReport";

            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[7];
            //Param[0] = new ReportParameter("branchids", BranchId);
            Param[0] = new ReportParameter("FTWZGuid", FTWZGuid);
            Param[1] = new ReportParameter("MawbNo", MawbNo);
            Param[2] = new ReportParameter("VaultInFromDate", VaultInFromDate);
            Param[3] = new ReportParameter("VaultInToDate", VaultInToDate);
            Param[4] = new ReportParameter("ClearanceFromDate", ClearanceFromDate);
            Param[5] = new ReportParameter("ClearanceToDate", ClearanceToDate);
            Param[6] = new ReportParameter("shipper_Guid", CustId);


            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }


        private ReportViewer ConfigureReportViewer(string path)
        {
            ReportViewer rptViewer = new ReportViewer();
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
            rptViewer.ServerReport.ReportPath = path;
            return rptViewer;
        }

        private ReportParameter[] SetAdminReportParams(string reportType, string fromDate, string toDate, string days, string yearmonth)
        {
            ReportParameter[] param = new ReportParameter[0];
            if (reportType.ToLower() == "active users report" || reportType.ToLower() == "inactive users report")
            {
                param = new ReportParameter[3];
                param[0] = new ReportParameter("FromDate", fromDate);
                param[1] = new ReportParameter("ToDate", toDate);
                param[2] = new ReportParameter("yearmonth", yearmonth);
            }
            if (reportType.ToLower() == "dormant account report")
            {
                param = new ReportParameter[4];
                param[0] = new ReportParameter("FromDate", fromDate);
                param[1] = new ReportParameter("ToDate", toDate);
                param[2] = new ReportParameter("Days", days);
                param[3] = new ReportParameter("yearmonth", yearmonth);
            }
            if (reportType.ToLower() == "admin account report" || reportType.ToLower() == "group permission report")
            {
                param = new ReportParameter[1];
                param[0] = new ReportParameter("yearmonth", yearmonth);
            }
            return param;
        }

        private string GetAdminReportPath(string reportType)
        {
            string path = string.Empty;
            if (reportType.ToLower() == "active users report")
            {
                path = "/WMS_ActiveUserReport";
            }
            else if (reportType.ToLower() == "inactive users report")
            {
                path = "/WMS_DeActivatedUserReport";
            }
            else if (reportType.ToLower() == "admin account report")
            {
                path = "/WMS_AdminAccountReport";
            }
            else if (reportType.ToLower() == "dormant account report")
            {
                path = "/WMS_DormantAccountReport";
            }
            else
            {
                path = "/WMS_GroupPermissionReport";
            }
            return path;
        }

        public JsonResult GetReportType()
        {
            AdminReportModel model = new AdminReportModel();
            var data = model.ReportTypes.ToList();
            return Json(data.Select(c => new
            {
                ReportTypeKey
                = c.Key,
                ReportTypeValue = c.Value
            }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult BranchListListDropDown()
        {
            string BranchIds = SessionParam.User_BranchIDs;
            var list = _ReportDeliveryModel.GetBranchList(BranchIds);
            return Json(list.Select(c => new { BranchId = c.BranchId, BranchName = c.BranchName }).OrderBy(c => c.BranchName), JsonRequestBehavior.AllowGet);
        }

        public string GetHomeBranchOfUser()
        {
            string BranchIds = SessionParam.User_BranchID;
            return BranchIds;
            //var list = { 'value' : BranchIds}
            //return Json(list.Select(c => new { BranchId = c.BranchId, BranchName = c.BranchName }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetMonthMasterList(int year)
        {
            var list = masterModel.GetMonthMasterList(year);
            return Json(list.Select(c => new { MonthNo = c.MonthNo, MonthName = c.MonthName }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetYearMasterList()
        {
            var list = masterModel.GetYearMasterList();
            return Json(list.Select(c => new { Id = c.Id, year = c.year }), JsonRequestBehavior.AllowGet);
        }

        public ActionResult EODReport()
        {
            return View();
        }
        public ActionResult EODStatusReport()
        {
            return View();
        }
        public ActionResult EODStatReport(string BranchId, string EODFromDate, string EODToDate)
        {

            EODModelStatus EODStatus = new EODModelStatus();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (EODFromDate != "" && EODFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(EODFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                EODFromDate = dt.ToString("MM/dd/yyyy");
            }
            if (EODToDate != "" && EODToDate != null)
            {
                DateTime dt = Convert.ToDateTime(EODToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                EODToDate = dt.ToString("MM/dd/yyyy");
            }

            var data = _commonbal.GetEODStatusReport(BranchId, EODFromDate, EODToDate);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public ActionResult EODStatSSRReport(string BranchId, string EODFromDate, string EODToDate)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            //EODModelStatus EODStatus = new EODModelStatus();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (EODFromDate != "" && EODFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(EODFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                EODFromDate = dt.ToString("MM/dd/yyyy");
            }
            if (EODToDate != "" && EODToDate != null)
            {
                DateTime dt = Convert.ToDateTime(EODToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                EODToDate = dt.ToString("MM/dd/yyyy");
            }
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
            rptViewer.ServerReport.ReportPath = "/WMSEODReport";

            ReportParameter[] Param = new ReportParameter[3];

            Param[0] = new ReportParameter("branchid", BranchId);
            Param[1] = new ReportParameter("fromdate", EODFromDate);
            Param[2] = new ReportParameter("todate", EODToDate);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");

        }

        public ActionResult StockMovement_Report()
        {
            return View();
        }

        public ActionResult StcokMovementSSR_Report(string BranchId, string ShipperId, string ConsigneeId, string FromDate, string ToDate)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = "0";
            }
            if (ShipperId == "")
            {
                ShipperId = "00000000-0000-0000-0000-000000000000";
            }
            if (ConsigneeId == "")
            {
                ConsigneeId = "00000000-0000-0000-0000-000000000000";
            }
            //if (Commodity == "")
            //{
            //    Commodity = "00000000-0000-0000-0000-000000000000";
            //}
            if (FromDate != "" && FromDate != null)
            {
                DateTime dt = Convert.ToDateTime(FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                FromDate = dt.ToString("MM/dd/yyyy");
            }
            if (ToDate != "" && ToDate != null)
            {
                DateTime dt = Convert.ToDateTime(ToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ToDate = dt.ToString("MM/dd/yyyy");
            }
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
            rptViewer.ServerReport.ReportPath = "/MovementData";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[5];
            Param[0] = new ReportParameter("fromdate", FromDate);
            Param[1] = new ReportParameter("todate", ToDate);
            Param[2] = new ReportParameter("consignee_customer_Guid", ConsigneeId);
            Param[3] = new ReportParameter("shipper_customer_Guid", ShipperId);
            Param[4] = new ReportParameter("branchid", BranchId);

            //Param[5] = new ReportParameter("Commodity", Commodity);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult ETFInventoryPurchase()
        {
            return View();
        }
        public ActionResult SearchETFPurchaseInventory_Summary(string branchid, string Custodian_guid, string Mutualfund_guid, string ETFdate_From, string selectedMutualFund, string selectedCustodian)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (branchid == "")
            {
                branchid = SessionParam.User_BranchID;
            }
            if (Custodian_guid == "")
            {
                Custodian_guid = null;
            }
            if (Mutualfund_guid == "")
            {
                Mutualfund_guid = null;
            }

            if (ETFdate_From != "" && ETFdate_From != null)
            {
                DateTime dt = Convert.ToDateTime(ETFdate_From, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ETFdate_From = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ETFdate_From = null;
            }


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
            rptViewer.ServerReport.ReportPath = "/ETFHoldingSummaryReport";
            rptViewer.ServerReport.DisplayName = $"{selectedCustodian} - {selectedMutualFund}";


            ReportParameter[] Param = new ReportParameter[5];
            Param[0] = new ReportParameter("inventoryDate", ETFdate_From);
            Param[1] = new ReportParameter("custodianid", Custodian_guid);
            Param[2] = new ReportParameter("mutualfundid", Mutualfund_guid);
            Param[3] = new ReportParameter("branchid", branchid);
            Param[4] = new ReportParameter("userid", SessionParam.UserID);

            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("viewBarWiseStockReport_SSRS");
        }
        public ActionResult SearchETFPurchaseInventory(string branchid, string Custodian_guid, string Mutualfund_guid, string ETFdate_From, string selectedMutualFund, string selectedCustodian)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (branchid == "")
            {
                branchid = SessionParam.User_BranchID;
            }
            if (Custodian_guid == "")
            {
                Custodian_guid = null;
            }
            if (Mutualfund_guid == "")
            {
                Mutualfund_guid = null;
            }

            if (ETFdate_From != "" && ETFdate_From != null)
            {
                DateTime dt = Convert.ToDateTime(ETFdate_From, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ETFdate_From = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ETFdate_From = null;
            }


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
            rptViewer.ServerReport.ReportPath = "/ETFInventoryPurchase_Sale";
            rptViewer.ServerReport.DisplayName = $"{selectedCustodian} - {selectedMutualFund}";


            ReportParameter[] Param = new ReportParameter[5];
            Param[0] = new ReportParameter("inventoryDate", ETFdate_From);
            Param[1] = new ReportParameter("custodianid", Custodian_guid);
            Param[2] = new ReportParameter("mutualfundid", Mutualfund_guid);
            Param[3] = new ReportParameter("branchid", branchid);
            Param[4] = new ReportParameter("userid", SessionParam.UserID);

            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("viewBarWiseStockReport_SSRS");
        }
        public ActionResult ETFInventoryPurchasesale()
        {
            return View();
        }
        public ActionResult SearchETFPurchaseSaleInventory(string branchid, string Custodian_guid, string Mutualfund_guid, string ETFdate_From, string ETFdate_To, string reporttype, string selectedMutualFund, string selectedCustodian)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (branchid == "")
            {
                branchid = SessionParam.User_BranchID;
            }
            if (Custodian_guid == "")
            {
                Custodian_guid = null;
            }
            if (Mutualfund_guid == "")
            {
                Mutualfund_guid = null;
            }
            if (reporttype == "")
            {
                reporttype = null;
            }

            if (ETFdate_From != "" && ETFdate_From != null)
            {
                DateTime dt = Convert.ToDateTime(ETFdate_From, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ETFdate_From = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ETFdate_From = null;
            }
            if (ETFdate_To != "" && ETFdate_To != null)
            {
                DateTime dt = Convert.ToDateTime(ETFdate_To, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ETFdate_To = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ETFdate_To = null;
            }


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
            rptViewer.ServerReport.ReportPath = "/ETFInventoryPurchaseSaledatewiserreport";
            rptViewer.ServerReport.DisplayName = $"{selectedCustodian} - {selectedMutualFund}";


            ReportParameter[] Param = new ReportParameter[7];
            Param[0] = new ReportParameter("inventoryFromDate", ETFdate_From);
            Param[1] = new ReportParameter("inventoryToDate", ETFdate_To);
            Param[2] = new ReportParameter("custodianid", Custodian_guid);
            Param[3] = new ReportParameter("mutualfundid", Mutualfund_guid);
            Param[4] = new ReportParameter("branchid", branchid);
            Param[5] = new ReportParameter("ReportType", reporttype);
            Param[6] = new ReportParameter("userid", SessionParam.UserID);

            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult ETFInventory_Report()
        {
            return View();
        }
        public ActionResult Inventory_Report_ETF(string ReportDate)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();


            if (ReportDate != "" && ReportDate != null)
            {
                DateTime dt = Convert.ToDateTime(ReportDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ReportDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ReportDate = null;
            }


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
            rptViewer.ServerReport.ReportPath = "/ETFTotalInventoryCountReport";


            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("ReportDate", ReportDate);


            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        public ActionResult Deal_In_Documents(string dealInId, string dealrefNo)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();

            rptViewer.ProcessingMode = ProcessingMode.Remote;
            rptViewer.SizeToReportContent = true;
            rptViewer.ZoomMode = ZoomMode.PageWidth;
            rptViewer.Width = Unit.Percentage(100);
            rptViewer.Height = Unit.Percentage(100);
            rptViewer.AsyncRendering = false;
            rptViewer.ShowPrintButton = false;
            rptViewer.ShowParameterPrompts = false;
            rptViewer.ShowExportControls = false;



            string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
            string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
            string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
            IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
            rptViewer.ServerReport.ReportPath = "/DealInCoverLetter";
            rptViewer.ServerReport.DisplayName = $"{dealrefNo}";


            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("dealinId", dealInId);


            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult Deal_Out_Documents(string shipmentid, string DealOutRefNo)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();

            rptViewer.ProcessingMode = ProcessingMode.Remote;
            rptViewer.SizeToReportContent = true;
            rptViewer.ZoomMode = ZoomMode.PageWidth;
            rptViewer.Width = Unit.Percentage(100);
            rptViewer.Height = Unit.Percentage(100);
            rptViewer.AsyncRendering = false;
            rptViewer.ShowPrintButton = false;
            rptViewer.ShowParameterPrompts = false;
            rptViewer.ShowExportControls = false;



            string un = WebConfigurationManager.AppSettings["ReportServerUSER"];
            string pw = WebConfigurationManager.AppSettings["ReportServerPASSWORD"];
            string dm = WebConfigurationManager.AppSettings["ReportServerDOMAIN"];
            IReportServerCredentials irsc = new CustomReportCredentials(un, pw, dm);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);
            rptViewer.ServerReport.ReportPath = "/DealOutCoverLetter";
            rptViewer.ServerReport.DisplayName = $"{DealOutRefNo}";


            ReportParameter[] Param = new ReportParameter[1];
            Param[0] = new ReportParameter("DealOutId", shipmentid);


            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult DealDocDI(string dealInId, string DealRefNo)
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
                rptViewer.ServerReport.ReportPath = "/DealInCoverLetter";
                rptViewer.ServerReport.DisplayName = $"{DealRefNo}";
                ReportParameter[] Param = new ReportParameter[1];
                Param[0] = new ReportParameter("dealinId", dealInId);
                rptViewer.ServerReport.SetParameters(Param);
                //rptViewer.ServerReport.Refresh();
                ViewBag.ReportViewer = rptViewer;
                return View();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ActionResult DealDocDO(string DealOutId,string DealOutRefNo)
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
                rptViewer.ServerReport.ReportPath = "/DealOutCoverLetter";
                rptViewer.ServerReport.DisplayName = $"{DealOutRefNo}";
                ReportParameter[] Param = new ReportParameter[1];
                Param[0] = new ReportParameter("DealOutId", DealOutId);
                rptViewer.ServerReport.SetParameters(Param);
                //rptViewer.ServerReport.Refresh();
                ViewBag.ReportViewer = rptViewer;
                return View();
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public ActionResult ShipmentReleaseAndNoc_Report()
        {
            return View();
        }

        public ActionResult Ship_Release_Noc_Report(string AwbNo, string InvoiceNo, string Branch, string Shipper, string FromDate, string ToDate)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();

            if (Branch == "")
            {
                Branch = "0";
            }
            if (InvoiceNo == "")
            {
                InvoiceNo = null;
            }
            if (AwbNo == "")
            {
                AwbNo = null;
            }

            if (FromDate != "" && FromDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInFromDate);
                DateTime dt = Convert.ToDateTime(FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                FromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                FromDate = null;
            }
            if (ToDate != "" && ToDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInToDate);
                DateTime dt = Convert.ToDateTime(ToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ToDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/rptShipmentReleaseTransferHistory";


            ReportParameter[] Param = new ReportParameter[6];
            Param[0] = new ReportParameter("mawbo", AwbNo);
            Param[1] = new ReportParameter("invoiceno", InvoiceNo);
            Param[2] = new ReportParameter("branchid", Branch);
            Param[3] = new ReportParameter("Shipper_Customer_Group_Guid", Shipper);
            Param[4] = new ReportParameter("fromdate", FromDate);
            Param[5] = new ReportParameter("todate", ToDate);


            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }

        public ActionResult TransferChallan(string ReportId)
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
        public ActionResult viewBarWiseStockReport_SSRS()
        {
            return View();
        }
        public ActionResult ConsigneeSSRSReportFromTODate(string BranchId, string CustId, string InventoryFromDate, string InventoryToDate, string MawbNo)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (CustId == "")
            {
                CustId = null;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (InventoryFromDate != "" && InventoryFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryFromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                InventoryFromDate = null;
            }
            if (InventoryToDate != "" && InventoryToDate != null)
            {
                DateTime dt = Convert.ToDateTime(InventoryToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                InventoryToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                InventoryToDate = null;
            }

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
            var reportPath = _commonbal.GetConsigneeReportName(CustId, "ConsigneeReport");
            if (reportPath != "")
            {
                rptViewer.ServerReport.ReportPath = "/" + reportPath;
            }
            else
            {

                //rptViewer.ServerReport.ReportPath = "/rptConsigneeReport";
                rptViewer.ServerReport.ReportPath = "/rptConsigneeReport_CommonFormat";
            }
            //rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[5];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("consignee_customer_id", CustId);
            Param[2] = new ReportParameter("mawbno", MawbNo);
            Param[3] = new ReportParameter("inventory_from", InventoryFromDate);
            Param[4] = new ReportParameter("inventory_to", InventoryToDate);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult ShipperSSRSReportTwoDate(string BranchId, string CustId, string VaultInFromDate, string VaultInToDate, string MawbNo, string ShipmentCreationFromDate, string ShipmentCreationToDate, string shipmentstatus)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = SessionParam.User_BranchIDs;
            }
            if (CustId == "")
            {
                CustId = null;
            }
            if (MawbNo == "")
            {
                MawbNo = null;
            }
            if (VaultInFromDate != "" && VaultInFromDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInFromDate);
                DateTime dt = Convert.ToDateTime(VaultInFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                VaultInFromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                VaultInFromDate = null;
            }
            if (VaultInToDate != "" && VaultInToDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInToDate);
                DateTime dt = Convert.ToDateTime(VaultInToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                VaultInToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                VaultInToDate = null;
            }

            if (ShipmentCreationFromDate != "" && ShipmentCreationFromDate != null)
            {
                DateTime dt = Convert.ToDateTime(ShipmentCreationFromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ShipmentCreationFromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ShipmentCreationFromDate = null;
            }
            if (ShipmentCreationToDate != "" && ShipmentCreationToDate != null)
            {
                DateTime dt = Convert.ToDateTime(ShipmentCreationToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ShipmentCreationToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ShipmentCreationToDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/WMS_ShipperRegister";

            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[8];
            Param[0] = new ReportParameter("branchids", BranchId);
            Param[1] = new ReportParameter("shipper_customer_id", CustId);
            Param[2] = new ReportParameter("vaultindate_from", VaultInFromDate);
            Param[3] = new ReportParameter("vaultindate_to", VaultInToDate);
            Param[4] = new ReportParameter("mawbno", MawbNo);
            Param[5] = new ReportParameter("shipmentcreation_from", ShipmentCreationFromDate);
            Param[6] = new ReportParameter("shipmentcreation_to", ShipmentCreationToDate);
            Param[7] = new ReportParameter("shipmentstatus", shipmentstatus);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult DOTReport()
        {
            return View();
        }
        public ActionResult DailyStockRegisterSSRSReportDomSummary(string BranchId, string ReportDate, string CustomerName)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = "0";
            }
            if (ReportDate != "" && ReportDate != null)
            {
                DateTime dt = Convert.ToDateTime(ReportDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ReportDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ReportDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/rptDomesticSummaryInventoryNew";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[3];
            Param[0] = new ReportParameter("inventoryDate", ReportDate);
            Param[1] = new ReportParameter("Customer_Group_Guid", CustomerName);
            Param[2] = new ReportParameter("Branchid", BranchId);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult DailyStockRegisterSSRSReportDomDetail(string BranchId, string ReportDate, string CustomerName)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();
            if (BranchId == "")
            {
                BranchId = "0";
            }
            if (ReportDate != "" && ReportDate != null)
            {
                DateTime dt = Convert.ToDateTime(ReportDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ReportDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ReportDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/rptDomesticInventoryNew";
            // rptViewer.ServerReport.ReportPath = "/Untitled";

            //string ReportId = TempData.Peek("ReportId").ToString();
            //string ReportId = "9bdc0eb6-4a09-43e7-a3ae-9ada7fbd0dc6";

            ReportParameter[] Param = new ReportParameter[3];
            Param[0] = new ReportParameter("inventoryDate", ReportDate);
            Param[1] = new ReportParameter("Customer_Group_Guid", CustomerName);
            Param[2] = new ReportParameter("Branchid", BranchId);

            rptViewer.ServerReport.SetParameters(Param);
            //rptViewer.ServerReport.Refresh();
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
        public ActionResult DOT_Report(string Customer, string Branch, string DOTNo, string FromDate, string ToDate)
        {
            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer();

            if (Branch == "")
            {
                Branch = "0";
            }

            if (FromDate != "" && FromDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInFromDate);
                DateTime dt = Convert.ToDateTime(FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                FromDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                FromDate = null;
            }
            if (ToDate != "" && ToDate != null)
            {
                //DateTime dt = DateTime.Parse(VaultInToDate);
                DateTime dt = Convert.ToDateTime(ToDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                ToDate = dt.ToString("MM/dd/yyyy");
            }
            else
            {
                ToDate = null;
            }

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
            rptViewer.ServerReport.ReportPath = "/rptDOTReport_DOT";


            ReportParameter[] Param = new ReportParameter[6];
            Param[0] = new ReportParameter("fromdate", FromDate);
            Param[1] = new ReportParameter("todate", ToDate);
            Param[2] = new ReportParameter("branchid", Branch);
            Param[3] = new ReportParameter("userid", SessionParam.UserID);
            Param[4] = new ReportParameter("CustomerID", Customer);
            Param[5] = new ReportParameter("dotnumber", DOTNo);



            rptViewer.ServerReport.SetParameters(Param);
            ViewBag.ReportViewer = rptViewer;
            return View("SSRSReport");
        }
    }
}