using System;
using Newtonsoft.Json;
using System.Web;
using System.Web.Mvc;
using CDPStopEntry.Models;
using CDPStopEntry.CDP_BAL;
using System.Collections.Generic;
using System.Text;
using CDPStopEntry.Content.Authorization;

namespace CDPStopEntry.Controllers
{
    [CustomAuthorizationAttribute]
    public class MBCController : Controller
    {
        // GET: MBC
        public ActionResult Index()
        {
            return RedirectToAction("MBCFinalize", "MBC");
        }
        public ActionResult MBCFinalize()
        {
            //string branch_ids = "1,6,7";
            string branch_ids = SessionParam.User_BranchIDs.ToString();
            mbcFinalizeBAL bal = new mbcFinalizeBAL();
            mbcFinalizeModel page = new mbcFinalizeModel();
            string currentDate = DateTime.Now.ToString("dd-mm-yy");
            ViewBag.username = SessionParam.User_Name;
            try
            {
                page.mbranchList = bal.getBranchListBAL(branch_ids);
                page.mbillingcustomerList = bal.GetBillingCustomerBAL(branch_ids);
            }
            catch { }
            return View(page);
        }
        public ActionResult MBCDataEntry()
        {
            string branch_ids = SessionParam.User_BranchIDs.ToString();
            mbcFinalizeBAL bal = new mbcFinalizeBAL();
            mbcFinalizeModel page = new mbcFinalizeModel();
            string currentDate = DateTime.Now.ToString("dd-mm-yy");
            ViewBag.username = SessionParam.User_Name;
            try
            {
                page.mbranchList = bal.getBranchListBAL(branch_ids);
                page.mbillingcustomerList = bal.GetBillingCustomerBAL(branch_ids);
                page.mbillingEmpList = bal.GetBillingEmpoyeeBAL("1");
                page.mbillingRejected = bal.GetBillingRejectedBAL();
            }
            catch { }
            return View(page);
        }
        
        public JsonResult GetMBCBillingEmpoyee(string branchid)
        {
            List<mbcbillingEmployee> daily = new List<mbcbillingEmployee>();
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                daily = bal.GetBillingEmpoyeeBAL(branchid);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC getMBCServiceCustomer Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult getMBCServiceCustomer(string billtocustomerid)
        {
            List<mbcServiceCustomer> daily = new List<mbcServiceCustomer>();
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                daily = bal.getMBCServiceCustomerBAL(billtocustomerid);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC getMBCServiceCustomer Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult SearchMBCFinalize(searchMBCStopModel cdp)
        {
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                cdp = bal.getMBCFinalizeListBAL(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC SearchMBCFinalize Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult SubmitMBCFinalize_Data(classMBCFinalizeData finalizeData)
        {
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                finalizeData.addedby = SessionParam.UserID;
                finalizeData = bal.SubmitMBCFinalizeBAL(finalizeData);
                var PickupData1 = JsonConvert.SerializeObject(finalizeData);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC SubmitPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult SearchMBCDataEntry(searchMBCEntryModel cdp)
        {
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                cdp = bal.getMBCDataEntryListBAL(cdp);
                var dailyList = JsonConvert.SerializeObject(cdp);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC SearchMBCDataEntry Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult submitMBCDataEntry_Data(clsSubmitMBCDataEntry dataEntry)
        {
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                dataEntry.addedby = SessionParam.UserID;
                dataEntry = bal.submitMBCDataEntryBAL(dataEntry);
                var PickupData1 = JsonConvert.SerializeObject(dataEntry);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC SubmitPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult submitCancelMBCDataEntry_Data(clsCancelSubmitMBCDataEntry dataEntry)
        {
            try
            {
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                dataEntry.addedby = SessionParam.UserID;
                dataEntry = bal.submitCancelMBCDataEntryBAL(dataEntry);
                var PickupData1 = JsonConvert.SerializeObject(dataEntry);
                return Json(PickupData1, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("MBC SubmitPickupData Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult getImagePathDetails(string dailyrunmbcid)
        {
            List<depSlipDetails> daily = new List<depSlipDetails>();
            try
            {
                string isBrinksIndiaURL = "0";
                mbcFinalizeBAL bal = new mbcFinalizeBAL();
                daily = bal.getImagePathDetailsBAL(dailyrunmbcid, isBrinksIndiaURL);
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


        [ChildActionOnly]
        public ActionResult RenderDataEntry()
        {
            return PartialView("_DataEntryMBC");
        }

        [ChildActionOnly]
        public ActionResult RenderFinalizeList()
        {
            return PartialView("_FinalizeListMBC");
        }
    }
}