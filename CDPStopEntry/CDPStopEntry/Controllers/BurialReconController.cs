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
    public class BurialReconController : Controller
    {
        // GET: BurialRecon
        //public ActionResult Index()
        //{
        //    return View();
        //}
        //public ActionResult vaultEntry()
        //{
        //    ViewBag.username = SessionParam.User_Name;
        //    string branch_ids = "1,6,7";
        //    burialReconBAL bal = new burialReconBAL();
        //    depositEntryPage page = new depositEntryPage();
        //    string currentDate = DateTime.Now.ToString("dd-mm-yy");
        //    ViewBag.username = SessionParam.User_Name;
        //    try
        //    {
        //        page.branchList = bal.getBranchListBAL(branch_ids);
        //    }
        //    catch { }
        //    return View(page);
        //}
        public ActionResult depositEntry()
        {
            ViewBag.username = SessionParam.User_Name;
            string branch_ids = "1,6,7";
            burialReconBAL bal = new burialReconBAL();
            depositEntryPage page = new depositEntryPage();
            string currentDate = DateTime.Now.ToString("dd-mm-yy");
            ViewBag.username = SessionParam.User_Name;
            try
            {
                page.branchList = bal.getBranchListBAL(branch_ids);
                page.bankList = bal.getBankListBAL(branch_ids);
            }
            catch { }
            return View(page);
        }
        public JsonResult getDepositAccount(string burialbankid)
        {
            List<bankAccount> daily = new List<bankAccount>();
            try
            {
                burialReconBAL bal = new burialReconBAL();
                daily = bal.getDepositAccountListBAL(burialbankid);
                var dailyList = JsonConvert.SerializeObject(daily);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop getDepositBankAccount Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult SearchDepositeDataEntry(searchDepositData deposit)
        {
            try
            {
                burialReconBAL bal = new burialReconBAL();
                deposit = bal.searchDepositeDataListBAL(deposit);
                var dailyList = JsonConvert.SerializeObject(deposit);
                return Json(dailyList, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                errorLogging.logError("CDPStop SearchDepositeDataEntry Error : " + ex.Message);
                string rtnVal = ex.Message;
                return Json(rtnVal, JsonRequestBehavior.AllowGet);
            }
        }



    }
}