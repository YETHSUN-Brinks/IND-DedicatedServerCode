using System;
using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Collections.Generic;
using System.Text;
using CDPStopEntry.Content.Authorization;
using System.IO;
//using System.Windows.;

namespace CDPStopEntry.Controllers
{
    [CustomAuthorizationAttribute]
    public class CDPStopController : Controller
    {
        //[OutputCache(Duration = 300, VaryByParam = "none")]
        //[Authorize]
        // GET: CDPStop
        //[NoDirectAccessAttribute]

        public ActionResult Index(string cdpid,string branchid,string pickupdate)
        {
            ViewBag.cdpid = cdpid;
            ViewBag.branchid = branchid;
            ViewBag.pickupdate = pickupdate;
            //string branch_ids = Convert.ToString(Session["branchids"]);
            string branch_ids = Convert.ToString(Session["User_BranchIDs"]);
            //string branch_ids = "1,6,7";
            cdpStopBAL bal = new cdpStopBAL();
            cdpStopPage page = new cdpStopPage();
            string currentDate = DateTime.Now.ToString("dd-mm-yy");
            ViewBag.username = SessionParam.User_Name;
            try {
                page.branchList = bal.getBranchListBAL(branch_ids);
                page.billingcustomerList = bal.getcustomerListBAL(branch_ids);
            }
            catch { }
            return View(page);
        }

        public ActionResult CDPList()
        {
            //string branch_ids = Convert.ToString(Session["branchids"]);
            string branch_ids = Convert.ToString(Session["User_BranchIDs"]);
            //string branch_ids = "1,6,7";
            cdpStopBAL bal = new cdpStopBAL();
            cdpListPage page = new cdpListPage();
            string currentDate = DateTime.Now.ToString("dd-mm-yy");
            ViewBag.username = SessionParam.User_Name;
            try
            {
                page.branchList = bal.getBranchListBAL(branch_ids);
                page.billingcustomerList = bal.getcustomerListBAL(branch_ids);
                page.cdpList = new List<cdpList>();
            }
            catch { }
            return View(page);
        }

        public JsonResult getDailyRunRoute( string pickupDate, string branchid)
        {
            List<dailyRunRoute> daily = new List<dailyRunRoute>();
            if (string.IsNullOrEmpty(pickupDate))
            {
                pickupDate = DateTime.Now.ToString("dd-mm-yy");
            }
            try {
                cdpStopBAL bal = new cdpStopBAL();
                daily = bal.getRunRouteListBAL(pickupDate, branchid);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDailyRunRoute Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal,JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getServiceCustomer(string billtocustomerid)
        {
            List<serviceCustomer> daily = new List<serviceCustomer>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                daily = bal.getServiceCustomerListBAL(billtocustomerid);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getServiceCustomer Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getBillToCustomerATM()
        {
            List<billingCustomer> custList = new List<billingCustomer>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                custList = bal.getBillToCustomer();
                var custListJson = JsonConvert.SerializeObject(custList);
                return Json(custListJson, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getBillToCustomerATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getServiceCustomerATM(string branchId,string billtocustomerId)
        {
            List<serviceCustomer> custList = new List<serviceCustomer>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                custList = bal.getServiceCustomerListATM(branchId, billtocustomerId);
                var custListJson = JsonConvert.SerializeObject(custList);
                return Json(custListJson, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getServiceCustomerATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getFeederBranchATM(string branchId,string billtocustomerId, string customerid)
        {
            List<FeederBranch> feederBranchList = new List<FeederBranch>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                feederBranchList = bal.getFeederBranchATM(branchId, billtocustomerId, customerid);
                var feederBranchListJson = JsonConvert.SerializeObject(feederBranchList);
                return Json(feederBranchListJson, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getFeederBranchATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getServiceTypeListATM()
        {
            List<servicePickup> serviceTypeList = new List<servicePickup>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                serviceTypeList = bal.getServiceTypeATM();
                var serviceTypeListJson = JsonConvert.SerializeObject(serviceTypeList);
                return Json(serviceTypeListJson, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getFeederBranchATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getServiceTypeListCheque()
        {
            List<servicePickup> serviceTypeList = new List<servicePickup>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                serviceTypeList = bal.getServiceTypeCheque();
                var serviceTypeListJson = JsonConvert.SerializeObject(serviceTypeList);
                return Json(serviceTypeListJson, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getFeederBranchATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getCDPStopEntryByStopData(string stopID)
        {
            //List<serviceCustomer> daily = new List<serviceCustomer>();
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getCDPStopEntryByStopData(stopID);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getCDPStopEntryByStopData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getCDPStopEntryByStopDataC(string stopID)
        {
            //List<serviceCustomer> daily = new List<serviceCustomer>();
            clsCDPStopEntryByStop cdp = new clsCDPStopEntryByStop();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getCDPStopEntryByStopDataC(stopID);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getCDPStopEntryByStopData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        
        public JsonResult viewHeaderInformation(string dailyrunid)
        {
            List<headerInformation> header = new List<headerInformation>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                header = bal.viewHeaderInformationBAL(dailyrunid);
                var dailyList = JsonConvert.SerializeObject(header);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop viewHeaderInformation Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetDepositeBindingDataATM(string cdpid)
        {
            List<DepositeBindingDataATM> header = new List<DepositeBindingDataATM>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                header = bal.GetDepositeBindingDataATMBAL(cdpid);
                var dailyList = JsonConvert.SerializeObject(header);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop GetDepositeBindingDataATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        //added by priyanka 10012024
        public JsonResult GetDepositeBindingDataCheque(string cdpid)
        {
            List<classDepositeSlipUnderStopList> header = new List<classDepositeSlipUnderStopList>();
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                header = bal.GetDepositeBindingDataChequeBAL(cdpid);
                var dailyList = JsonConvert.SerializeObject(header);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop GetDepositeBindingDataCheque Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult SearchCDPStopEntry(searchCdpStop_new cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getCDPStopListBAL(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                 return Json(dailyList, JsonRequestBehavior.AllowGet);
               //return PartialView("_serviceStopList", cdp.stopList);
              
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SearchCDPStopEntry Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitPickUpDataATM(PickUpDataATM pickupDataAtm)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                pickupDataAtm.AddedBy = 4620;
                pickupDataAtm = bal.SubmitPickupDataATM(pickupDataAtm);
                var pickupDataAtm1 = JsonConvert.SerializeObject(pickupDataAtm);
                return Json(pickupDataAtm1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitPickUpDataATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitPickUpDataCheque(PickUpDataCheque pickUpDataCheque)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                pickUpDataCheque.AddedBy = 4620;
                pickUpDataCheque.IsFirstTime = "Yes";
                pickUpDataCheque = bal.SubmitPickupDataCheque(pickUpDataCheque);
                var pickupDataAtm1 = JsonConvert.SerializeObject(pickUpDataCheque);
                return Json(pickupDataAtm1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitPickUpDataCheque Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult updatePickupDataCheque(PickUpDataCheque pickUpDataCheque)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                pickUpDataCheque.AddedBy = 4620;
                pickUpDataCheque.IsFirstTime = "No";
                pickUpDataCheque = bal.updatePickupDataChequeBAL(pickUpDataCheque);
                var PickupData1 = JsonConvert.SerializeObject(pickUpDataCheque);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop updatePickupDataCheque Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitPickupData(classPickupData PickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                PickupData.addedby = "4620";
                PickupData = bal.SubmitPickupDataBAL(PickupData);
                var PickupData1 = JsonConvert.SerializeObject(PickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult updateSubmitPickupData(classPickupData PickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                PickupData.addedby = "4620";
                PickupData = bal.updateSubmitPickupDataBAL(PickupData);
                var PickupData1 = JsonConvert.SerializeObject(PickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop updateSubmitPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult SubmitNilPickupData(classNilPickupData NilPickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                NilPickupData.addedby = "4620";
                NilPickupData = bal.SubmitNilPickupDataBAL(NilPickupData);
                var PickupData1 = JsonConvert.SerializeObject(NilPickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitNilPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitNoPickupData(classNoPickupData NoPickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                NoPickupData.addedby = "4620";
                NoPickupData = bal.SubmitNoPickupDataBAL(NoPickupData);
                var PickupData1 = JsonConvert.SerializeObject(NoPickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitNilPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult SubmitCancelPickupData(classCancelPickupData cancelPickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cancelPickupData.addedby = "4620";
                cancelPickupData = bal.SubmitCancelPickupDataBAL(cancelPickupData);
                var PickupData1 = JsonConvert.SerializeObject(cancelPickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitCancelPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SubmitCancelPickupDataCheque(classCancelPickupData cancelPickupData)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cancelPickupData.addedby = "4620";
                cancelPickupData = bal.SubmitCancelPickupDataBALCheque(cancelPickupData);
                var PickupData1 = JsonConvert.SerializeObject(cancelPickupData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SubmitCancelPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        // 11-4-2022
        public JsonResult getDepositeSlipDetails(classDepositeSlipDetails cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getDepositeSlipDetailsListBAL(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
                //string viewContent = ConvertViewToString("_serviceStopList", cdp.stopList);
                //return Json(new
                //{
                //    resultlist = dailyList,
                //    PartialView = viewContent
                //});
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDepositeSlipDetails Error : " + ex.Message);
                Console.WriteLine("Error parsing JSON: " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
           
        }

        public JsonResult getDepositeSlipDetailsATM(classDepositeSlipDetails cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getDepositeSlipDetailsListBALATM(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDepositeSlipDetailsATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        //priyanka 09012024
        public JsonResult getChequeDetails(classDepositeSlipDetails cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getChequeDetailsBAL(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDepositeSlipDetailsATM Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getDepositeSlipDetailsCheque(classDepositeSlipDetails cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                cdp = bal.getDepositeSlipDetailsListBALCheque(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDepositeSlipDetailsCheque Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult getDepositeSlipsDetails(string dailyrunStopId)
        {
            List<depSlipDetails> daily = new List<depSlipDetails>();
            try
            {
                string isBrinksIndiaURL = "0";
                cdpStopBAL bal = new cdpStopBAL();
                daily = bal.getDepositeSlipsDetailsBAL(dailyrunStopId, isBrinksIndiaURL);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDailyRunRoute Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult getSignatureDetails(string dailyrunStopId,string StopClientCodeID, string cdpid)
        {
            cdpStopBAL bal = new cdpStopBAL();
            List<ImageModel> images = new List<ImageModel>();
            images = bal.getSignatureDetailsBAL(dailyrunStopId, StopClientCodeID, cdpid);
            return Json(images, JsonRequestBehavior.AllowGet);
            //ImageModel image = images.Find(p => p.Id == dailyrunStopId);
            //if (image != null)
            //{
            //    image.IsSelected = true;
            //    ViewBag.Base64String = "data:image/png;base64," + Convert.ToBase64String(image.Data, 0, image.Data.Length);
            //}
            //return View(images);
        }
        [HttpGet]
        public ActionResult ShowImages()
        {
            //OrderDB1Entities ODB = new OrderDB1Entities(); //DBcontext class   
            //var listofpic = ODB.FileTBs.ToList(); // Get List of images stored in FileTB table 
            List<ImageModel> images = new List<ImageModel>();
            return View(images);
        }

        //public ActionResult cdpSignature(string dailyrunStopId, string StopClientCodeID, string cdpid)
        //{
        //    return PartialView("_cdpSignatureView");
        //}
        public ActionResult cdpSignature(string dailyrunStopId, string StopClientCodeID, string cdpid)
        {
            cdpStopBAL bal = new cdpStopBAL();
            List<ImageModel> images = bal.getSignatureDetailsBAL(dailyrunStopId, StopClientCodeID, cdpid);
            ImageModel image = images.Find(p => p.dailyrunStopId == dailyrunStopId);
            if (image != null)
            {
                //image.IsSelected = true;
                if (image.type == "table")
                {
                    string str = UTF32Encoding.UTF8.GetString(image.Data, 0, image.Data.Length);
                    Byte[] imgByte = Convert.FromBase64String(str);
                    //bitm
                    var base64 = Convert.ToBase64String(imgByte);
                    var imgSrc = String.Format("data:image/png;base64," + base64);
                    ViewBag.Base64String = imgSrc;
                }
                else {
                    ViewBag.Base64String = image.path;
                }
                //ViewBag.type = image.type;
            }


            return PartialView("_cdpSignatureView",images);
        }
        [ChildActionOnly]
        public ActionResult RenderServiceStopList()
        {
            var list = new List<cdpStopList>();
            return PartialView("_serviceStopList",list);
        }

        [ChildActionOnly]
        public ActionResult RenderstopWithCIT()
        {
            return PartialView("_stopWithCIT");
        }

        [ChildActionOnly]
        public ActionResult RenderstopWithATM()
        {
            return PartialView("_stopWithATM");
        }
        /// kumaran 18-7-2023  for cheque pickup
        [ChildActionOnly]
        public ActionResult RenderstopWithCheque()
        {
            return PartialView("_stopWithCheque");
        }
        //-----25-3-2022  CDP List

        [ChildActionOnly]
        public ActionResult RendercdpList()
        {
            return PartialView("_cdpList");
        }

        public ActionResult SearchCDP(searchCdplist cdp)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                var cdplist = bal.getCDPListBAL(cdp);
                //var dailyList = JsonConvert.SerializeObject(cdplist);
                // return Json(dailyList, JsonRequestBehavior.AllowGet);
                return PartialView("_cdpList", cdplist);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SearchCDPList Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        private string ConvertViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (StringWriter writer = new StringWriter())
            {
                ViewEngineResult vResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                ViewContext vContext = new ViewContext(this.ControllerContext, vResult.View, ViewData, new TempDataDictionary(), writer);
                vResult.View.Render(vContext, writer);
                return writer.ToString();
            }
        }

        //-----25-3-2022  CDP List
    }
}