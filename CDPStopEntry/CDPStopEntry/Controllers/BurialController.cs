using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CDPStopEntry.Models;
using System.Data;
using CDPStopEntry.CDP_DAL;
using System.Configuration;
using System.Net;
using System.Web.Security;
using CDPStopEntry.Content.Authorization;

namespace CDPStopEntry.Controllers
{
    public class BurialController : Controller
    {
        [CustomAuthorizationAttribute]
        public ActionResult Funding()
        {

            ViewBag.username = SessionParam.User_Name;
            return View();
        }


        public JsonResult GetFundingData(int billCust, DateTime fundingDate, string checkboxValue , [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                BurialDal data = new BurialDal();
                var FundingData = data.GetFundings(billCust, fundingDate , checkboxValue);
                var dataSourceResult = FundingData.ToDataSourceResult(request);
                return Json(dataSourceResult);
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An error occurred while fetching funding data.");
            }
        }


        public JsonResult GetMisData(int billCust, DateTime fundingDate, string checkboxValue, List<FundingData> udtFundingData_Burial)
        {
            try
            {
                BurialDal data = new BurialDal();
                var result = data.GetMis(billCust, fundingDate , checkboxValue , udtFundingData_Burial);
                return Json(result);
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An error occurred while fetching funding data.");
            }
        }


        public JsonResult DDLBillingCustomer()
        {
            try
            {
                BurialDal data = new BurialDal();
                var BillingCustomer = data.billCustddl();
                return Json(BillingCustomer.Select(c => new { BillingCustomerId = c.billtocustomerid, BillingCustomerName = c.billtocustomer }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while fetching funding data: " + ex.Message);
                return Json("An error occurred while fetching funding data.");
            }
        }


        public JsonResult Generate_Burial(int billCust, DateTime fundingDate, string checkboxValue, List<FundingData> udtFundingData_Burial)
        {
            try
            {
                if (string.IsNullOrEmpty(SessionParam.UserID))
                {
                    return Json(new { redirectToLogin = true });
                }
                BurialDal data = new BurialDal();
                var result = data.Generate_Burial(billCust, fundingDate, udtFundingData_Burial , checkboxValue);
                return Json(new { RetMessage = result });

            }

            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json(new { retStatus = -1, retMessage = "An unexpected error occurred. " + ex.Message });
            }
        }


        public JsonResult Generate_Approve_Burial(int billCust, DateTime fundingDate, string checkboxValue, List<FundingData> udtFundingData_Burial)
        {
            try
            {
                BurialDal data = new BurialDal();
                var result = data.Generate_Approve_Burial(billCust, fundingDate, udtFundingData_Burial , checkboxValue);
                return Json(new { RetMessage = result });

            }

            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json(new { retStatus = -1, retMessage = "An unexpected error occurred. " + ex.Message });
            }
        }


        public JsonResult GetMainFunding(int billtocustomerid, DateTime fundingfromdate, DateTime fundingtodate, string status)
        {
            try
            {
                BurialDal data = new BurialDal();
                var result = data.MainFunding(billtocustomerid, fundingfromdate, fundingtodate, status);
                return Json(result);
            }

            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An unexpected error occurred. " + ex.Message);
            }

        }


        public JsonResult GetExpandList(int fundingheaderid)
        {
            try
            {
                BurialDal data = new BurialDal();
                var result = data.ExpandList(fundingheaderid);
                return Json(result);
            }

            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An unexpected error occurred. " + ex.Message);
            }

        }


        public ActionResult ExportMainList(List<int> fundingHeaderIds, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                BurialDal data = new BurialDal();
                var MisData = data.ExportMainFunding(fundingHeaderIds);
                var dataSourceResult = MisData.ToDataSourceResult(request);


                JsonResult result = Json(dataSourceResult, JsonRequestBehavior.AllowGet);
                result.MaxJsonLength = int.MaxValue;

                return result;
            }
            catch (Exception)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An error occurred while fetching funding data.");
            }
        }



        public JsonResult ApproveFunding(int fundingheaderid)
        {
            try
            {
                BurialDal data = new BurialDal();
                var result = data.ApproveFund(fundingheaderid);
                return Json(new { RetMessage = result });
            }

            catch (Exception ex)
            {
                Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                return Json("An unexpected error occurred. " + ex.Message);
            }

        }


    }

}