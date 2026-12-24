using CDPStopEntry.CDP_BAL;
using CDPStopEntry.CDP_DAL;
using CDPStopEntry.Content.Authorization;
using CDPStopEntry.Models;
using Microsoft.Reporting.WebForms;
using ReportViewerForMvc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
namespace CDPStopEntry.Controllers
{


    public class BurialVaultEntryController : Controller
    {
        [CustomAuthorizationAttribute]
        public ActionResult Index()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
        }
        public ActionResult Reports()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
        }

        public ActionResult VCBReports()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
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

        public JsonResult DDLBranch()
        {
            try
            {
                BurialDal data = new BurialDal();
                string branch_ids = Convert.ToString(Session["User_BranchIDs"]);
                var branchList = data.getBranchListBAL(branch_ids);
                return Json(branchList.Select(c => new { BranchId = c.branchid, BranchName = c.branchname }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while fetching funding data: " + ex.Message);
                return Json("An error occurred while fetching funding data.");
            }
        }

        [HttpPost]
        public JsonResult GetBurialDescripencyDetail(string branch, string billingCustomer, string runDate)
        {
            try
            {
                string formattedDate = DateTime.ParseExact(runDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                                      .ToString("MM/dd/yyyy");
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetCustomerDescripencyDetail_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@billtocustomerid", billingCustomer);
                        cmd.Parameters.AddWithValue("@branchid", branch);
                        cmd.Parameters.AddWithValue("@vaultdate", formattedDate);

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<object> result = new List<object>();

                        while (reader.Read())
                        {
                            result.Add(new
                            {
                                StopName = reader["stopname"]?.ToString(),
                                BranchName = reader["branchname"]?.ToString(),
                                Suspect = reader["SUSPECT"] != DBNull.Value ? Convert.ToDecimal(reader["SUSPECT"]) : 0,
                                Short = reader["SHORT"] != DBNull.Value ? Convert.ToDecimal(reader["SHORT"]) : 0,
                                Excess = reader["EXCESS"] != DBNull.Value ? Convert.ToDecimal(reader["EXCESS"]) : 0
                            });
                        }

                        return Json(new { Data = result }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetBurialVaultDetail(string branch, string billingCustomer, string runDate)
        { 
            try
            {
                string formattedDate = DateTime.ParseExact(runDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                                      .ToString("dd/MM/yyyy");
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetVaultEntryDetail_Burial", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@billtocustomerid", billingCustomer);
                        cmd.Parameters.AddWithValue("@branchid", branch);
                        cmd.Parameters.AddWithValue("@vaultdate", formattedDate);

                        SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 10)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(retStatus);

                        SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 500)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(retMessage);

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<object> result = new List<object>();

                        if (reader.Read())
                        {
                            result.Add(new
                            {
                                burialvaultid_last = reader["burialvaultid_last"],
                                OpBal_500N = reader["opbal_500N"],
                                OpBal_200N = reader["opbal_200N"],
                                OpBal_100N = reader["opbal_100N"],
                                OpBal_50N = reader["opbal_50N"],
                                OpBal_20N = reader["opbal_20N"],
                                OpBal_10N = reader["opbal_10N"],
                                OpBal_5N = reader["opbal_5N"],
                                OpBal_2N = reader["opbal_2N"],
                                OpBal_1N = reader["opbal_1N"],
                                OpBal_20C = reader["opbal_20C"],
                                OpBal_10C = reader["opbal_10C"],
                                OpBal_5C = reader["opbal_5C"],
                                OpBal_2C = reader["opbal_2C"],
                                OpBal_1C = reader["opbal_1C"],
                                OpBal_01C = reader["opbal_01C"],
                                OpBal_Total = reader["opbal_total"],

                                Cashrcv_Nburial_500N = reader["cashReceivedFromNonBurialVault_500N"],
                                Cashrcv_Nburial_200N = reader["cashReceivedFromNonBurialVault_200N"],
                                Cashrcv_Nburial_100N = reader["cashReceivedFromNonBurialVault_100N"],
                                Cashrcv_Nburial_50N = reader["cashReceivedFromNonBurialVault_50N"],
                                Cashrcv_Nburial_20N = reader["cashReceivedFromNonBurialVault_20N"],
                                Cashrcv_Nburial_10N = reader["cashReceivedFromNonBurialVault_10N"],
                                Cashrcv_Nburial_5N = reader["cashReceivedFromNonBurialVault_5N"],
                                Cashrcv_Nburial_2N = reader["cashReceivedFromNonBurialVault_2N"],
                                Cashrcv_Nburial_1N = reader["cashReceivedFromNonBurialVault_1N"],
                                Cashrcv_Nburial_20C = reader["cashReceivedFromNonBurialVault_20C"],
                                Cashrcv_Nburial_10C = reader["cashReceivedFromNonBurialVault_10C"],
                                Cashrcv_Nburial_5C = reader["cashReceivedFromNonBurialVault_5C"],
                                Cashrcv_Nburial_2C = reader["cashReceivedFromNonBurialVault_2C"],
                                Cashrcv_Nburial_1C = reader["cashReceivedFromNonBurialVault_1C"],
                                Cashrcv_Nburial_01C = reader["cashReceivedFromNonBurialVault_01C"],
                                Cashrcv_Nburial_Total = reader["cashReceivedFromNonBurialVault_Total"],

                                CashPickup_500N = reader["cashpickup_500N"],
                                CashPickup_200N = reader["cashpickup_200N"],
                                CashPickup_100N = reader["cashpickup_100N"],
                                CashPickup_50N = reader["cashpickup_50N"],
                                CashPickup_20N = reader["cashpickup_20N"],
                                CashPickup_10N = reader["cashpickup_10N"],
                                CashPickup_5N = reader["cashpickup_5N"],
                                CashPickup_2N = reader["cashpickup_2N"],
                                CashPickup_1N = reader["cashpickup_1N"],
                                CashPickup_20C = reader["cashpickup_20C"],
                                CashPickup_10C = reader["cashpickup_10C"],
                                CashPickup_5C = reader["cashpickup_5C"],
                                CashPickup_2C = reader["cashpickup_2C"],
                                CashPickup_1C = reader["cashpickup_1C"],
                                CashPickup_01C = reader["cashpickup_01C"],
                                CashPickup_Total = reader["cashpickup_Total"],

                                Overage_500N = reader["Overage_500N"],
                                Overage_200N = reader["Overage_200N"],
                                Overage_100N = reader["Overage_100N"],
                                Overage_50N = reader["Overage_50N"],
                                Overage_20N = reader["Overage_20N"],
                                Overage_10N = reader["Overage_10N"],
                                Overage_5N = reader["Overage_5N"],
                                Overage_2N = reader["Overage_2N"],
                                Overage_1N = reader["Overage_1N"],
                                Overage_20C = reader["Overage_20C"],
                                Overage_10C = reader["Overage_10C"],
                                Overage_5C = reader["Overage_5C"],
                                Overage_2C = reader["Overage_2C"],
                                Overage_1C = reader["Overage_1C"],
                                Overage_01C = reader["Overage_01C"],
                                Overage_Total = reader["Overage_Total"],

                                Shortage_500N = reader["Shortage_500N"],
                                Shortage_200N = reader["Shortage_200N"],
                                Shortage_100N = reader["Shortage_100N"],
                                Shortage_50N = reader["Shortage_50N"],
                                Shortage_20N = reader["Shortage_20N"],
                                Shortage_10N = reader["Shortage_10N"],
                                Shortage_5N = reader["Shortage_5N"],
                                Shortage_2N = reader["Shortage_2N"],
                                Shortage_1N = reader["Shortage_1N"],
                                Shortage_20C = reader["Shortage_20C"],
                                Shortage_10C = reader["Shortage_10C"],
                                Shortage_5C = reader["Shortage_5C"],
                                Shortage_2C = reader["Shortage_2C"],
                                Shortage_1C = reader["Shortage_1C"],
                                Shortage_01C = reader["Shortage_01C"],
                                Shortage_Total = reader["Shortage_Total"],

                                Suspected_500N = reader["Suspected_500N"],
                                Suspected_200N = reader["Suspected_200N"],
                                Suspected_100N = reader["Suspected_100N"],
                                Suspected_50N = reader["Suspected_50N"],
                                Suspected_20N = reader["Suspected_20N"],
                                Suspected_10N = reader["Suspected_10N"],
                                Suspected_5N = reader["Suspected_5N"],
                                Suspected_2N = reader["Suspected_2N"],
                                Suspected_1N = reader["Suspected_1N"],
                                Suspected_20C = reader["Suspected_20C"],
                                Suspected_10C = reader["Suspected_10C"],
                                Suspected_5C = reader["Suspected_5C"],
                                Suspected_2C = reader["Suspected_2C"],
                                Suspected_1C = reader["Suspected_1C"],
                                Suspected_01C = reader["Suspected_01C"],
                                Suspected_Total = reader["Suspected_Total"],

                                Shortage_NONCCV_500N = reader["Shortage_NONCCV_500N"],
                                Shortage_NONCCV_200N = reader["Shortage_NONCCV_200N"],
                                Shortage_NONCCV_100N = reader["Shortage_NONCCV_100N"],
                                Shortage_NONCCV_50N = reader["Shortage_NONCCV_50N"],
                                Shortage_NONCCV_20N = reader["Shortage_NONCCV_20N"],
                                Shortage_NONCCV_10N = reader["Shortage_NONCCV_10N"],
                                Shortage_NONCCV_5N = reader["Shortage_NONCCV_5N"],
                                Shortage_NONCCV_2N = reader["Shortage_NONCCV_2N"],
                                Shortage_NONCCV_1N = reader["Shortage_NONCCV_1N"],
                                Shortage_NONCCV_20C = reader["Shortage_NONCCV_20C"],
                                Shortage_NONCCV_10C = reader["Shortage_NONCCV_10C"],
                                Shortage_NONCCV_5C = reader["Shortage_NONCCV_5C"],
                                Shortage_NONCCV_2C = reader["Shortage_NONCCV_2C"],
                                Shortage_NONCCV_1C = reader["Shortage_NONCCV_1C"],
                                Shortage_NONCCV_01C = reader["Shortage_NONCCV_01C"],
                                Shortage_NONCCV_Total = reader["Shortage_NONCCV_Total"],

                                Suspected_NONCCV_500N = reader["Suspected_NONCCV_500N"],
                                Suspected_NONCCV_200N = reader["Suspected_NONCCV_200N"],
                                Suspected_NONCCV_100N = reader["Suspected_NONCCV_100N"],
                                Suspected_NONCCV_50N = reader["Suspected_NONCCV_50N"],
                                Suspected_NONCCV_20N = reader["Suspected_NONCCV_20N"],
                                Suspected_NONCCV_10N = reader["Suspected_NONCCV_10N"],
                                Suspected_NONCCV_5N = reader["Suspected_NONCCV_5N"],
                                Suspected_NONCCV_2N = reader["Suspected_NONCCV_2N"],
                                Suspected_NONCCV_1N = reader["Suspected_NONCCV_1N"],
                                Suspected_NONCCV_20C = reader["Suspected_NONCCV_20C"],
                                Suspected_NONCCV_10C = reader["Suspected_NONCCV_10C"],
                                Suspected_NONCCV_5C = reader["Suspected_NONCCV_5C"],
                                Suspected_NONCCV_2C = reader["Suspected_NONCCV_2C"],
                                Suspected_NONCCV_1C = reader["Suspected_NONCCV_1C"],
                                Suspected_NONCCV_01C = reader["Suspected_NONCCV_01C"],
                                Suspected_NONCCV_Total = reader["Suspected_NONCCV_Total"],

                                ShortRecovered_500N = reader["ShortRecovered_500N"],
                                ShortRecovered_200N = reader["ShortRecovered_200N"],
                                ShortRecovered_100N = reader["ShortRecovered_100N"],
                                ShortRecovered_50N = reader["ShortRecovered_50N"],
                                ShortRecovered_20N = reader["ShortRecovered_20N"],
                                ShortRecovered_10N = reader["ShortRecovered_10N"],
                                ShortRecovered_5N = reader["ShortRecovered_5N"],
                                ShortRecovered_2N = reader["ShortRecovered_2N"],
                                ShortRecovered_1N = reader["ShortRecovered_1N"],
                                ShortRecovered_20C = reader["ShortRecovered_20C"],
                                ShortRecovered_10C = reader["ShortRecovered_10C"],
                                ShortRecovered_5C = reader["ShortRecovered_5C"],
                                ShortRecovered_2C = reader["ShortRecovered_2C"],
                                ShortRecovered_1C = reader["ShortRecovered_1C"],
                                ShortRecovered_01C = reader["ShortRecovered_01C"],
                                ShortRecovered_Total = reader["ShortRecovered_Total"],

                                SuspectedRecovered_500N = reader["SuspectedRecovered_500N"],
                                SuspectedRecovered_200N = reader["SuspectedRecovered_200N"],
                                SuspectedRecovered_100N = reader["SuspectedRecovered_100N"],
                                SuspectedRecovered_50N = reader["SuspectedRecovered_50N"],
                                SuspectedRecovered_20N = reader["SuspectedRecovered_20N"],
                                SuspectedRecovered_10N = reader["SuspectedRecovered_10N"],
                                SuspectedRecovered_5N = reader["SuspectedRecovered_5N"],
                                SuspectedRecovered_2N = reader["SuspectedRecovered_2N"],
                                SuspectedRecovered_1N = reader["SuspectedRecovered_1N"],
                                SuspectedRecovered_20C = reader["SuspectedRecovered_20C"],
                                SuspectedRecovered_10C = reader["SuspectedRecovered_10C"],
                                SuspectedRecovered_5C = reader["SuspectedRecovered_5C"],
                                SuspectedRecovered_2C = reader["SuspectedRecovered_2C"],
                                SuspectedRecovered_1C = reader["SuspectedRecovered_1C"],
                                SuspectedRecovered_01C = reader["SuspectedRecovered_01C"],
                                SuspectedRecovered_Total = reader["SuspectedRecovered_Total"],

                                TransferToBranch_500N = reader["transfertobranch_500N"] ,
                                TransferToBranch_200N = reader["transfertobranch_200N"] ,
                                TransferToBranch_100N = reader["transfertobranch_100N"] ,
                                TransferToBranch_50N = reader["transfertobranch_50N"],
                                TransferToBranch_20N = reader["transfertobranch_20N"],
                                TransferToBranch_10N = reader["transfertobranch_10N"],
                                TransferToBranch_5N = reader["transfertobranch_5N"],
                                TransferToBranch_2N = reader["transfertobranch_2N"],
                                TransferToBranch_1N = reader["transfertobranch_1N"],
                                TransferToBranch_20C = reader["transfertobranch_20C"],
                                TransferToBranch_10C = reader["transfertobranch_10C"],
                                TransferToBranch_5C = reader["transfertobranch_5C"],
                                TransferToBranch_2C = reader["transfertobranch_2C"],
                                TransferToBranch_1C = reader["transfertobranch_1C"],
                                TransferToBranch_01C = reader["transfertobranch_01C"],
                                TransferToBranch_Total = reader["transfertobranch_Total"],

                                ClBalVault_500N = reader["ClBalburial_500N"],
                                ClBalVault_200N = reader["ClBalburial_200N"],
                                ClBalVault_100N = reader["ClBalburial_100N"],
                                ClBalVault_50N = reader["ClBalburial_50N"],
                                ClBalVault_20N = reader["ClBalburial_20N"],
                                ClBalVault_10N = reader["ClBalburial_10N"],
                                ClBalVault_5N = reader["ClBalburial_5N"],
                                ClBalVault_2N = reader["ClBalburial_2N"],
                                ClBalVault_1N = reader["ClBalburial_1N"],
                                ClBalVault_20C = reader["ClBalburial_20C"],
                                ClBalVault_10C = reader["ClBalburial_10C"],
                                ClBalVault_5C = reader["ClBalburial_5C"],
                                ClBalVault_2C = reader["ClBalburial_2C"],
                                ClBalVault_1C = reader["ClBalburial_1C"],
                                ClBalVault_01C = reader["ClBalburial_01C"],
                                ClBalVault_Total = reader["ClBalburial_Total"],


                                ClBalamtVault_500N = reader["ClBalamtburial_500N"],
                                ClBalamtVault_200N = reader["ClBalamtburial_200N"],
                                ClBalamtVault_100N = reader["ClBalamtburial_100N"],
                                ClBalamtVault_50N = reader["ClBalamtburial_50N"],
                                ClBalamtVault_20N = reader["ClBalamtburial_20N"],
                                ClBalamtVault_10N = reader["ClBalamtburial_10N"],
                                ClBalamtVault_5N = reader["ClBalamtburial_5N"],
                                ClBalamtVault_2N = reader["ClBalamtburial_2N"],
                                ClBalamtVault_1N = reader["ClBalamtburial_1N"],
                                ClBalamtVault_20C = reader["ClBalamtburial_20C"],
                                ClBalamtVault_10C = reader["ClBalamtburial_10C"],
                                ClBalamtVault_5C = reader["ClBalamtburial_5C"],
                                ClBalamtVault_2C = reader["ClBalamtburial_2C"],
                                ClBalamtVault_1C = reader["ClBalamtburial_1C"],
                                ClBalamtVault_01C = reader["ClBalamtburial_01C"],
                                ClBalamtVault_Total = reader["ClBalamtburial_Total"],
                                isOpBalUseNextVCB = reader["isOpBalUseNextVCB"]

                            });
                        }
                        conn.Close();
                        string status = retStatus.Value.ToString();
                        string message = retMessage.Value.ToString();

                        return Json(new { Status = status, Message = message, Data = result }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult GetPendingShortageAndSuspect(string branch, string billingCustomer, string runDate , string Action)
        {
            var result = new CombinedResultModel
            {
                Shortages = new List<ShortageSuspectViewModel>(),
                Suspect = new List<ShortageSuspectViewModel>()
            };

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("usp_GetPendingShortageSuspect", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@billtocustomerid", billingCustomer);
                cmd.Parameters.AddWithValue("@branchid", branch);
                cmd.Parameters.AddWithValue("@vaultdate", runDate);
                cmd.Parameters.AddWithValue("@action", Action);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                   
                    while (reader.Read())
                    {
                        result.Shortages.Add(new ShortageSuspectViewModel
                        {
                            Type = "Shortage",
                            Action = Action,
                            VaultDate = Convert.ToDateTime(reader["vaultdate"]).ToString("dd/MM/yyyy"),
                            Amount = Convert.ToDecimal(reader["shortages"]),
                            PendingAmount = Convert.ToDecimal(reader["RecoveredAmountShortage"]),
                            ShortageID = reader["ShortageID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["ShortageID"]),
                            VaultID = reader["burialvaultid_shortage"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["burialvaultid_shortage"]),
                            recoveryidShortage = reader["recoveryidShortage"] == DBNull.Value ? 0 : Convert.ToInt32(reader["recoveryidShortage"]),
                            Short_500N = reader["Short_500N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_500N"]),
                            Short_200N = reader["Short_200N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_200N"]),
                            Short_100N = reader["Short_100N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_100N"]),
                            Short_50N = reader["Short_50N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_50N"]),
                            Short_20N = reader["Short_20N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_20N"]),
                            Short_10N = reader["Short_10N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_10N"]),
                            Short_5N = reader["Short_5N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_5N"]),
                            Short_2N = reader["Short_2N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_2N"]),
                            Short_1N = reader["Short_1N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_1N"]),
                            Short_20C = reader["Short_20C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_20C"]),
                            Short_10C = reader["Short_10C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_10C"]),
                            Short_5C = reader["Short_5C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_5C"]),
                            Short_2C = reader["Short_2C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_2C"]),
                            Short_1C = reader["Short_1C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Short_1C"]),

                            ShortRec_500N = reader["TodaysRecoveredAmtShort_500N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_500N"]),
                            ShortRec_200N = reader["TodaysRecoveredAmtShort_200N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_200N"]),
                            ShortRec_100N = reader["TodaysRecoveredAmtShort_100N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_100N"]),
                            ShortRec_50N = reader["TodaysRecoveredAmtShort_50N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_50N"]),
                            ShortRec_20N = reader["TodaysRecoveredAmtShort_20N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_20N"]),
                            ShortRec_10N = reader["TodaysRecoveredAmtShort_10N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_10N"]),
                            ShortRec_5N = reader["TodaysRecoveredAmtShort_5N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_5N"]),
                            ShortRec_2N = reader["TodaysRecoveredAmtShort_2N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_2N"]),
                            ShortRec_1N = reader["TodaysRecoveredAmtShort_1N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_1N"]),
                            ShortRec_20C = reader["TodaysRecoveredAmtShort_20C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_20C"]),
                            ShortRec_10C = reader["TodaysRecoveredAmtShort_10C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_10C"]),
                            ShortRec_5C = reader["TodaysRecoveredAmtShort_5C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_5C"]),
                            ShortRec_2C = reader["TodaysRecoveredAmtShort_2C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_2C"]),
                            ShortRec_1C = reader["TodaysRecoveredAmtShort_1C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtShort_1C"]),
                            Remarks = reader["Remarks"].ToString(),


                        });
                    }

                   
                    if (reader.NextResult())
                    {
                        while (reader.Read())
                        {
                            result.Suspect.Add(new ShortageSuspectViewModel
                            {
                                Type = "Suspect",
                                Action = Action,
                                VaultDate = Convert.ToDateTime(reader["vaultdate"]).ToString("dd/MM/yyyy"),
                                Amount = Convert.ToDecimal(reader["suspect"]),
                                PendingAmount = Convert.ToDecimal(reader["RecoveredAmountSuspect"]),
                                SuspectID = reader["SuspectID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["SuspectID"]),
                                VaultID = reader["burialvaultid_suspect"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["burialvaultid_suspect"]),
                                recoveryidSuspect = reader["recoveryidSuspect"] == DBNull.Value ? 0 : Convert.ToInt32(reader["recoveryidSuspect"]),
                                Suspect_500N = reader["Suspect_500N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_500N"]),
                                Suspect_200N = reader["Suspect_200N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_200N"]),
                                Suspect_100N = reader["Suspect_100N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_100N"]),
                                Suspect_50N = reader["Suspect_50N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_50N"]),
                                Suspect_20N = reader["Suspect_20N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_20N"]),
                                Suspect_10N = reader["Suspect_10N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_10N"]),
                                Suspect_5N = reader["Suspect_5N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_5N"]),
                                Suspect_2N = reader["Suspect_2N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_2N"]),
                                Suspect_1N = reader["Suspect_1N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_1N"]),
                                Suspect_20C = reader["Suspect_20C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_20C"]),
                                Suspect_10C = reader["Suspect_10C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_10C"]),
                                Suspect_5C = reader["Suspect_5C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_5C"]),
                                Suspect_2C = reader["Suspect_2C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_2C"]),
                                Suspect_1C = reader["Suspect_1C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Suspect_1C"]),

                                SuspectRec_500N = reader["TodaysRecoveredAmtSuspect_500N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_500N"]),
                                SuspectRec_200N = reader["TodaysRecoveredAmtSuspect_200N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_200N"]),
                                SuspectRec_100N = reader["TodaysRecoveredAmtSuspect_100N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_100N"]),
                                SuspectRec_50N = reader["TodaysRecoveredAmtSuspect_50N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_50N"]),
                                SuspectRec_20N = reader["TodaysRecoveredAmtSuspect_20N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_20N"]),
                                SuspectRec_10N = reader["TodaysRecoveredAmtSuspect_10N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_10N"]),
                                SuspectRec_5N = reader["TodaysRecoveredAmtSuspect_5N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_5N"]),
                                SuspectRec_2N = reader["TodaysRecoveredAmtSuspect_2N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_2N"]),
                                SuspectRec_1N = reader["TodaysRecoveredAmtSuspect_1N"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_1N"]),
                                SuspectRec_20C = reader["TodaysRecoveredAmtSuspect_20C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_20C"]),
                                SuspectRec_10C = reader["TodaysRecoveredAmtSuspect_10C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_10C"]),
                                SuspectRec_5C = reader["TodaysRecoveredAmtSuspect_5C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_5C"]),
                                SuspectRec_2C = reader["TodaysRecoveredAmtSuspect_2C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_2C"]),
                                SuspectRec_1C = reader["TodaysRecoveredAmtSuspect_1C"] == DBNull.Value ? 0 : Convert.ToInt32(reader["TodaysRecoveredAmtSuspect_1C"]),
                                Remarks = reader["Remarks"].ToString(),

                            });

                        
                        }
                    }
                }
            }

            return Json(result);
        }

        [HttpPost]
        public JsonResult InsertDataVault(int billtocustomerid, int branchid, string vaultdate , int burialvaultid_last, int burialvaultid_Edit, string action, List<RecoveredModel> Shortage, List<RecoveredModel> Suspect,string Remarks, VaultDataModel VaultData)
        {
            try
            {
                Shortage = Shortage ?? new List<RecoveredModel>();
                Suspect = Suspect ?? new List<RecoveredModel>();
                VaultData = VaultData ?? new VaultDataModel();

                DataTable ShortageUdt = new DataTable();

                ShortageUdt.Columns.Add("ShortageID", typeof(int));
                ShortageUdt.Columns.Add("burialvaultid_recovered", typeof(int));
                ShortageUdt.Columns.Add("recoveryamount_shortage", typeof(int));
                ShortageUdt.Columns.Add("shortRec_500N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_200N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_100N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_50N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_20N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_10N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_5N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_2N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_1N", typeof(int));
                ShortageUdt.Columns.Add("shortRec_20C", typeof(int));
                ShortageUdt.Columns.Add("shortRec_10C", typeof(int));
                ShortageUdt.Columns.Add("shortRec_5C", typeof(int));
                ShortageUdt.Columns.Add("shortRec_2C", typeof(int));
                ShortageUdt.Columns.Add("shortRec_1C", typeof(int));
                ShortageUdt.Columns.Add("addedon", typeof(DateTime));
                ShortageUdt.Columns.Add("addedby", typeof(int));
                ShortageUdt.Columns.Add("editedon", typeof(DateTime));
                ShortageUdt.Columns.Add("editedby", typeof(int));
                ShortageUdt.Columns.Add("deletedon", typeof(DateTime));
                ShortageUdt.Columns.Add("deletedby", typeof(int));
                ShortageUdt.Columns.Add("isdeleted", typeof(bool));
                ShortageUdt.Columns.Add("Remarks", typeof(string));

                foreach (var item in Shortage)
                {
                    if (item != null)
                    {
                        ShortageUdt.Rows.Add(

                            item.ShortageID == 0 ? (object)DBNull.Value : Convert.ToInt32(item.ShortageID),
                            item.burialvaultid == 0 ? (object)DBNull.Value : Convert.ToInt32(item.burialvaultid),
                            Convert.ToInt32(item.recoveryamount_shortage), 
                            Convert.ToInt32(item.shortRec_500N),
                            Convert.ToInt32(item.shortRec_200N),
                            Convert.ToInt32(item.shortRec_100N),
                            Convert.ToInt32(item.shortRec_50N),
                            Convert.ToInt32(item.shortRec_20N),
                            Convert.ToInt32(item.shortRec_10N),
                            Convert.ToInt32(item.shortRec_5N),
                            Convert.ToInt32(item.shortRec_2N),
                            Convert.ToInt32(item.shortRec_1N),
                            Convert.ToInt32(item.shortRec_20C),
                            Convert.ToInt32(item.shortRec_10C),
                            Convert.ToInt32(item.shortRec_5C),
                            Convert.ToInt32(item.shortRec_2C),
                            Convert.ToInt32(item.shortRec_1C),
                            item.addedon ?? DateTime.Now,
                            item.addedby ?? 0,
                            item.editedon ?? (DateTime?)null,
                            item.editedby ?? (int?)null,
                            item.deletedon ?? (DateTime?)null,
                            item.deletedby ?? (int?)null,
                            item.isdeleted,
                            item.ShortageRemarks

                        );
                    }
                }

                DataTable SuspectUdt = new DataTable();

                SuspectUdt.Columns.Add("SuspectID", typeof(int));
                SuspectUdt.Columns.Add("burialvaultid_recovered", typeof(int));
                SuspectUdt.Columns.Add("recoveryamount_suspect", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_500N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_200N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_100N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_50N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_20N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_10N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_5N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_2N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_1N", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_20C", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_10C", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_5C", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_2C", typeof(int));
                SuspectUdt.Columns.Add("SuspectRec_1C", typeof(int));
                SuspectUdt.Columns.Add("addedon", typeof(DateTime));
                SuspectUdt.Columns.Add("addedby", typeof(int));
                SuspectUdt.Columns.Add("editedon", typeof(DateTime));
                SuspectUdt.Columns.Add("editedby", typeof(int));
                SuspectUdt.Columns.Add("deletedon", typeof(DateTime));
                SuspectUdt.Columns.Add("deletedby", typeof(int));
                SuspectUdt.Columns.Add("isdeleted", typeof(bool));
                SuspectUdt.Columns.Add("Remarks", typeof(string));

                foreach (var item in Suspect)
                {
                    if (item != null)
                    {
                        SuspectUdt.Rows.Add(

                            item.SuspectID == 0 ? (object)DBNull.Value : Convert.ToInt32(item.SuspectID),
                            item.burialvaultid == 0 ? (object)DBNull.Value : Convert.ToInt32(item.burialvaultid),
                            Convert.ToInt32(item.recoveryamount_Suspect),
                            Convert.ToInt32(item.SuspectRec_500N),
                            Convert.ToInt32(item.SuspectRec_200N),
                            Convert.ToInt32(item.SuspectRec_100N),
                            Convert.ToInt32(item.SuspectRec_50N),
                            Convert.ToInt32(item.SuspectRec_20N),
                            Convert.ToInt32(item.SuspectRec_10N),
                            Convert.ToInt32(item.SuspectRec_5N),
                            Convert.ToInt32(item.SuspectRec_2N),
                            Convert.ToInt32(item.SuspectRec_1N),
                            Convert.ToInt32(item.SuspectRec_20C),
                            Convert.ToInt32(item.SuspectRec_10C),
                            Convert.ToInt32(item.SuspectRec_5C),
                            Convert.ToInt32(item.SuspectRec_2C),
                            Convert.ToInt32(item.SuspectRec_1C),
                            item.addedon ?? DateTime.Now,
                            item.addedby ?? 0,
                            item.editedon ?? (DateTime?)null,
                            item.editedby ?? (int?)null,
                            item.deletedon ?? (DateTime?)null,
                            item.deletedby ?? (int?)null,
                            item.isdeleted,
                            item.SuspectRemarks
        
                        );
                    }
                }


                DateTime parsedDate;
                if (DateTime.TryParse(vaultdate, out parsedDate)) 
                {
                    vaultdate = parsedDate.ToString("yyyy-MM-dd");
                }

                string Username = SessionParam.UserID;
                string retStatus = string.Empty;
                string retMessage = string.Empty;

                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspInsertUpdateBurialVaultEntries_Burial", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                       

                        cmd.Parameters.AddWithValue("@burialvaultid_edit", burialvaultid_Edit);
                        cmd.Parameters.AddWithValue("@burialvaultid_last", burialvaultid_last);
                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@billtocustomerid", billtocustomerid);
                        cmd.Parameters.AddWithValue("@vaultdate", vaultdate);


                        if (VaultData != null)
                        {
                            cmd.Parameters.AddWithValue("@opbal_500N", VaultData.OpBal_500N);
                            cmd.Parameters.AddWithValue("@opbal_200N", VaultData.OpBal_200N);
                            cmd.Parameters.AddWithValue("@opbal_100N", VaultData.OpBal_100N);
                            cmd.Parameters.AddWithValue("@opbal_50N", VaultData.OpBal_50N);
                            cmd.Parameters.AddWithValue("@opbal_20N", VaultData.OpBal_20N);
                            cmd.Parameters.AddWithValue("@opbal_10N", VaultData.OpBal_10N);
                            cmd.Parameters.AddWithValue("@opbal_5N", VaultData.OpBal_5N);
                            cmd.Parameters.AddWithValue("@opbal_2N", VaultData.OpBal_2N);
                            cmd.Parameters.AddWithValue("@opbal_1N", VaultData.OpBal_1N);
                            cmd.Parameters.AddWithValue("@opbal_20C", VaultData.OpBal_20C);
                            cmd.Parameters.AddWithValue("@opbal_10C", VaultData.OpBal_10C);
                            cmd.Parameters.AddWithValue("@opbal_5C", VaultData.OpBal_5C);
                            cmd.Parameters.AddWithValue("@opbal_2C", VaultData.OpBal_2C);
                            cmd.Parameters.AddWithValue("@opbal_1C", VaultData.OpBal_1C);
                            cmd.Parameters.AddWithValue("@opbal_01C", VaultData.OpBal_01C);

                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_500N", VaultData.cashReceivedFromNonBurialVault_500N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_200N", VaultData.cashReceivedFromNonBurialVault_200N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_100N", VaultData.cashReceivedFromNonBurialVault_100N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_50N", VaultData.cashReceivedFromNonBurialVault_50N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_20N", VaultData.cashReceivedFromNonBurialVault_20N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_10N", VaultData.cashReceivedFromNonBurialVault_10N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_5N", VaultData.cashReceivedFromNonBurialVault_5N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_2N", VaultData.cashReceivedFromNonBurialVault_2N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_1N", VaultData.cashReceivedFromNonBurialVault_1N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_20C", VaultData.cashReceivedFromNonBurialVault_20C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_10C", VaultData.cashReceivedFromNonBurialVault_10C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_5C", VaultData.cashReceivedFromNonBurialVault_5C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_2C", VaultData.cashReceivedFromNonBurialVault_2C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_1C", VaultData.cashReceivedFromNonBurialVault_1C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromNonBurialVault_01C", VaultData.cashReceivedFromNonBurialVault_01C);

                            cmd.Parameters.AddWithValue("@cashpickup_500N", VaultData.Cashpickup_500N);
                            cmd.Parameters.AddWithValue("@cashpickup_200N", VaultData.Cashpickup_200N);
                            cmd.Parameters.AddWithValue("@cashpickup_100N", VaultData.Cashpickup_100N);
                            cmd.Parameters.AddWithValue("@cashpickup_50N", VaultData.Cashpickup_50N);
                            cmd.Parameters.AddWithValue("@cashpickup_20N", VaultData.Cashpickup_20N);
                            cmd.Parameters.AddWithValue("@cashpickup_10N", VaultData.Cashpickup_10N);
                            cmd.Parameters.AddWithValue("@cashpickup_5N", VaultData.Cashpickup_5N);
                            cmd.Parameters.AddWithValue("@cashpickup_2N", VaultData.Cashpickup_2N);
                            cmd.Parameters.AddWithValue("@cashpickup_1N", VaultData.Cashpickup_1N);
                            cmd.Parameters.AddWithValue("@cashpickup_20C", VaultData.Cashpickup_20C);
                            cmd.Parameters.AddWithValue("@cashpickup_10C", VaultData.Cashpickup_10C);
                            cmd.Parameters.AddWithValue("@cashpickup_5C", VaultData.Cashpickup_5C);
                            cmd.Parameters.AddWithValue("@cashpickup_2C", VaultData.Cashpickup_2C);
                            cmd.Parameters.AddWithValue("@cashpickup_1C", VaultData.Cashpickup_1C);
                            cmd.Parameters.AddWithValue("@cashpickup_01C", VaultData.Cashpickup_01C);

                            cmd.Parameters.AddWithValue("@OG_cashpickup_500N", VaultData.OG_cashpickup_500N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_200N", VaultData.OG_cashpickup_200N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_100N", VaultData.OG_cashpickup_100N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_50N", VaultData.OG_cashpickup_50N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_20N", VaultData.OG_cashpickup_20N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_10N", VaultData.OG_cashpickup_10N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_5N", VaultData.OG_cashpickup_5N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_2N", VaultData.OG_cashpickup_2N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_1N", VaultData.OG_cashpickup_1N);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_20C", VaultData.OG_cashpickup_20C);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_10C", VaultData.OG_cashpickup_10C);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_5C", VaultData.OG_cashpickup_5C);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_2C", VaultData.OG_cashpickup_2C);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_1C", VaultData.OG_cashpickup_1C);
                            cmd.Parameters.AddWithValue("@OG_cashpickup_01C", VaultData.OG_cashpickup_01C);


                            cmd.Parameters.AddWithValue("@Overage_500N", VaultData.Overage_500N);
                            cmd.Parameters.AddWithValue("@Overage_200N", VaultData.Overage_200N);
                            cmd.Parameters.AddWithValue("@Overage_100N", VaultData.Overage_100N);
                            cmd.Parameters.AddWithValue("@Overage_50N", VaultData.Overage_50N);
                            cmd.Parameters.AddWithValue("@Overage_20N", VaultData.Overage_20N);
                            cmd.Parameters.AddWithValue("@Overage_10N", VaultData.Overage_10N);
                            cmd.Parameters.AddWithValue("@Overage_5N", VaultData.Overage_5N);
                            cmd.Parameters.AddWithValue("@Overage_2N", VaultData.Overage_2N);
                            cmd.Parameters.AddWithValue("@Overage_1N", VaultData.Overage_1N);
                            cmd.Parameters.AddWithValue("@Overage_20C", VaultData.Overage_20C);
                            cmd.Parameters.AddWithValue("@Overage_10C", VaultData.Overage_10C);
                            cmd.Parameters.AddWithValue("@Overage_5C", VaultData.Overage_5C);
                            cmd.Parameters.AddWithValue("@Overage_2C", VaultData.Overage_2C);
                            cmd.Parameters.AddWithValue("@Overage_1C", VaultData.Overage_1C);
                            cmd.Parameters.AddWithValue("@Overage_01C", VaultData.Overage_01C);

                            cmd.Parameters.AddWithValue("@Shortage_500N", VaultData.Shortage_500N);
                            cmd.Parameters.AddWithValue("@Shortage_200N", VaultData.Shortage_200N);
                            cmd.Parameters.AddWithValue("@Shortage_100N", VaultData.Shortage_100N);
                            cmd.Parameters.AddWithValue("@Shortage_50N", VaultData.Shortage_50N);
                            cmd.Parameters.AddWithValue("@Shortage_20N", VaultData.Shortage_20N);
                            cmd.Parameters.AddWithValue("@Shortage_10N", VaultData.Shortage_10N);
                            cmd.Parameters.AddWithValue("@Shortage_5N", VaultData.Shortage_5N);
                            cmd.Parameters.AddWithValue("@Shortage_2N", VaultData.Shortage_2N);
                            cmd.Parameters.AddWithValue("@Shortage_1N", VaultData.Shortage_1N);
                            cmd.Parameters.AddWithValue("@Shortage_20C", VaultData.Shortage_20C);
                            cmd.Parameters.AddWithValue("@Shortage_10C", VaultData.Shortage_10C);
                            cmd.Parameters.AddWithValue("@Shortage_5C", VaultData.Shortage_5C);
                            cmd.Parameters.AddWithValue("@Shortage_2C", VaultData.Shortage_2C);
                            cmd.Parameters.AddWithValue("@Shortage_1C", VaultData.Shortage_1C);
                            cmd.Parameters.AddWithValue("@Shortage_01C", VaultData.Shortage_01C);

                            cmd.Parameters.AddWithValue("@Suspected_500N", VaultData.Suspected_500N);
                            cmd.Parameters.AddWithValue("@Suspected_200N", VaultData.Suspected_200N);
                            cmd.Parameters.AddWithValue("@Suspected_100N", VaultData.Suspected_100N);
                            cmd.Parameters.AddWithValue("@Suspected_50N", VaultData.Suspected_50N);
                            cmd.Parameters.AddWithValue("@Suspected_20N", VaultData.Suspected_20N);
                            cmd.Parameters.AddWithValue("@Suspected_10N", VaultData.Suspected_10N);
                            cmd.Parameters.AddWithValue("@Suspected_5N", VaultData.Suspected_5N);
                            cmd.Parameters.AddWithValue("@Suspected_2N", VaultData.Suspected_2N);
                            cmd.Parameters.AddWithValue("@Suspected_1N", VaultData.Suspected_1N);
                            cmd.Parameters.AddWithValue("@Suspected_20C", VaultData.Suspected_20C);
                            cmd.Parameters.AddWithValue("@Suspected_10C", VaultData.Suspected_10C);
                            cmd.Parameters.AddWithValue("@Suspected_5C", VaultData.Suspected_5C);
                            cmd.Parameters.AddWithValue("@Suspected_2C", VaultData.Suspected_2C);
                            cmd.Parameters.AddWithValue("@Suspected_1C", VaultData.Suspected_1C);
                            cmd.Parameters.AddWithValue("@Suspected_01C", VaultData.Suspected_01C);

                            cmd.Parameters.AddWithValue("@ShortRecovered_500N", VaultData.ShortRecovered_500N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_200N", VaultData.ShortRecovered_200N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_100N", VaultData.ShortRecovered_100N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_50N", VaultData.ShortRecovered_50N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_20N", VaultData.ShortRecovered_20N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_10N", VaultData.ShortRecovered_10N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_5N", VaultData.ShortRecovered_5N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_2N", VaultData.ShortRecovered_2N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_1N", VaultData.ShortRecovered_1N);
                            cmd.Parameters.AddWithValue("@ShortRecovered_20C", VaultData.ShortRecovered_20C);
                            cmd.Parameters.AddWithValue("@ShortRecovered_10C", VaultData.ShortRecovered_10C);
                            cmd.Parameters.AddWithValue("@ShortRecovered_5C", VaultData.ShortRecovered_5C);
                            cmd.Parameters.AddWithValue("@ShortRecovered_2C", VaultData.ShortRecovered_2C);
                            cmd.Parameters.AddWithValue("@ShortRecovered_1C", VaultData.ShortRecovered_1C);
                            cmd.Parameters.AddWithValue("@ShortRecovered_01C", VaultData.ShortRecovered_01C);

                            cmd.Parameters.AddWithValue("@SuspectedRecovered_500N", VaultData.SuspectedRecovered_500N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_200N", VaultData.SuspectedRecovered_200N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_100N", VaultData.SuspectedRecovered_100N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_50N", VaultData.SuspectedRecovered_50N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_20N", VaultData.SuspectedRecovered_20N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_10N", VaultData.SuspectedRecovered_10N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_5N", VaultData.SuspectedRecovered_5N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_2N", VaultData.SuspectedRecovered_2N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_1N", VaultData.SuspectedRecovered_1N);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_20C", VaultData.SuspectedRecovered_20C);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_10C", VaultData.SuspectedRecovered_10C);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_5C", VaultData.SuspectedRecovered_5C);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_2C", VaultData.SuspectedRecovered_2C);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_1C", VaultData.SuspectedRecovered_1C);
                            cmd.Parameters.AddWithValue("@SuspectedRecovered_01C", VaultData.SuspectedRecovered_01C);

                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_500N", VaultData.Shortage_NONCCV_500N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_200N", VaultData.Shortage_NONCCV_200N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_100N", VaultData.Shortage_NONCCV_100N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_50N", VaultData.Shortage_NONCCV_50N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_20N", VaultData.Shortage_NONCCV_20N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_10N", VaultData.Shortage_NONCCV_10N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_5N", VaultData.Shortage_NONCCV_5N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_2N", VaultData.Shortage_NONCCV_2N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_1N", VaultData.Shortage_NONCCV_1N);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_20C", VaultData.Shortage_NONCCV_20C);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_10C", VaultData.Shortage_NONCCV_10C);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_5C", VaultData.Shortage_NONCCV_5C);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_2C", VaultData.Shortage_NONCCV_2C);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_1C", VaultData.Shortage_NONCCV_1C);
                            cmd.Parameters.AddWithValue("@Shortage_NONCCV_01C", VaultData.Shortage_NONCCV_01C);

                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_500N", VaultData.Suspected_NONCCV_500N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_200N", VaultData.Suspected_NONCCV_200N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_100N", VaultData.Suspected_NONCCV_100N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_50N", VaultData.Suspected_NONCCV_50N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_20N", VaultData.Suspected_NONCCV_20N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_10N", VaultData.Suspected_NONCCV_10N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_5N", VaultData.Suspected_NONCCV_5N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_2N", VaultData.Suspected_NONCCV_2N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_1N", VaultData.Suspected_NONCCV_1N);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_20C", VaultData.Suspected_NONCCV_20C);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_10C", VaultData.Suspected_NONCCV_10C);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_5C", VaultData.Suspected_NONCCV_5C);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_2C", VaultData.Suspected_NONCCV_2C);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_1C", VaultData.Suspected_NONCCV_1C);
                            cmd.Parameters.AddWithValue("@Suspected_NONCCV_01C", VaultData.Suspected_NONCCV_01C);


                            cmd.Parameters.AddWithValue("@TransferToBranch_500N", VaultData.TransferToBranch_500N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_200N", VaultData.TransferToBranch_200N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_100N", VaultData.TransferToBranch_100N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_50N", VaultData.TransferToBranch_50N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_20N", VaultData.TransferToBranch_20N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_10N", VaultData.TransferToBranch_10N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_5N", VaultData.TransferToBranch_5N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_2N", VaultData.TransferToBranch_2N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_1N", VaultData.TransferToBranch_1N);
                            cmd.Parameters.AddWithValue("@TransferToBranch_20C", VaultData.TransferToBranch_20C);
                            cmd.Parameters.AddWithValue("@TransferToBranch_10C", VaultData.TransferToBranch_10C);
                            cmd.Parameters.AddWithValue("@TransferToBranch_5C", VaultData.TransferToBranch_5C);
                            cmd.Parameters.AddWithValue("@TransferToBranch_2C", VaultData.TransferToBranch_2C);
                            cmd.Parameters.AddWithValue("@TransferToBranch_1C", VaultData.TransferToBranch_1C);
                            cmd.Parameters.AddWithValue("@TransferToBranch_01C", VaultData.TransferToBranch_01C);

                            cmd.Parameters.AddWithValue("@clbal_500N", VaultData.ClBalvault_500N);
                            cmd.Parameters.AddWithValue("@clbal_200N", VaultData.ClBalvault_200N);
                            cmd.Parameters.AddWithValue("@clbal_100N", VaultData.ClBalvault_100N);
                            cmd.Parameters.AddWithValue("@clbal_50N", VaultData.ClBalvault_50N);
                            cmd.Parameters.AddWithValue("@clbal_20N", VaultData.ClBalvault_20N);
                            cmd.Parameters.AddWithValue("@clbal_10N", VaultData.ClBalvault_10N);
                            cmd.Parameters.AddWithValue("@clbal_5N", VaultData.ClBalvault_5N);
                            cmd.Parameters.AddWithValue("@clbal_2N", VaultData.ClBalvault_2N);
                            cmd.Parameters.AddWithValue("@clbal_1N", VaultData.ClBalvault_1N);
                            cmd.Parameters.AddWithValue("@clbal_20C", VaultData.ClBalvault_20C);
                            cmd.Parameters.AddWithValue("@clbal_10C", VaultData.ClBalvault_10C);
                            cmd.Parameters.AddWithValue("@clbal_5C", VaultData.ClBalvault_5C);
                            cmd.Parameters.AddWithValue("@clbal_2C", VaultData.ClBalvault_2C);
                            cmd.Parameters.AddWithValue("@clbal_1C", VaultData.ClBalvault_1C);
                            cmd.Parameters.AddWithValue("@clbal_01C", VaultData.ClBalvault_01C);



                        }



                        cmd.Parameters.AddWithValue("@remarks", Remarks);
                        cmd.Parameters.AddWithValue("@addedby", Username);
                        cmd.Parameters.AddWithValue("@approvedby", Username);
                        

                        SqlParameter param = cmd.Parameters.AddWithValue("@udtShortagerecovered_Burial", ShortageUdt); 
                        param.SqlDbType = SqlDbType.Structured;

                        SqlParameter param1 = cmd.Parameters.AddWithValue("@udtSuspectedrecovered_Burial", SuspectUdt);
                        param1.SqlDbType = SqlDbType.Structured;

                        cmd.Parameters.AddWithValue("@action", action);
                        cmd.Parameters.AddWithValue("@statusid", 0);
                       

                        SqlParameter outburialvaultid = new SqlParameter("@burialvaultid", SqlDbType.BigInt)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outburialvaultid);

                        SqlParameter outRetStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 10)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outRetStatus);

                        SqlParameter outRetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(outRetMessage);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        long burialVaultId = outburialvaultid.Value != DBNull.Value ? Convert.ToInt64(outburialvaultid.Value) : 0;
                        retStatus = cmd.Parameters["@retStatus"].Value.ToString();
                        retMessage = cmd.Parameters["@retMessage"].Value.ToString();

                        return Json(new { success = retStatus == "Success", message = retMessage }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult VaultEntryMainListing(int branchid, int billtocustomerid, string Fromdate, string Todate)
        {
            try
            {
                List<Vaultentry> vaultList = new List<Vaultentry>();
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetBurialVaultEntryMainListing_BURIAL", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        string Username = SessionParam.UserID;


                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@billtocustomerid", billtocustomerid);
                        cmd.Parameters.AddWithValue("@fromdate", Fromdate);
                        cmd.Parameters.AddWithValue("@todate", Todate);
                        cmd.Parameters.AddWithValue("@userid", Username);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                vaultList.Add(new Vaultentry
                                {
                                    burialvaultid = Convert.ToInt32(reader["burialvaultid"]),
                                    branchid = Convert.ToInt32(reader["branchid"]),
                                    billtocustomerid = Convert.ToInt32(reader["billtocustomerid"]),
                                    branchname = reader["branchname"].ToString(),
                                    billtocustomer = reader["billtocustomer"].ToString(),
                                    vaultdate = reader["vaultdate"] != DBNull.Value ? Convert.ToDateTime(reader["vaultdate"]) : DateTime.MinValue,
                                    OpeningBalance = reader["OpeningBalance"] != DBNull.Value ? Convert.ToInt32(reader["OpeningBalance"]) : 0,
                                    ClosingBalance = reader["ClosingBalance"] != DBNull.Value ? Convert.ToInt32(reader["ClosingBalance"]) : 0,
                                    isEditDeleteIconVisible = reader["isEditDeleteIconVisible"] != DBNull.Value ? Convert.ToInt32(reader["isEditDeleteIconVisible"]) : 0,
                                    isDeleteIconAllowed = reader["isDeleteIconAllowed"] != DBNull.Value ? Convert.ToInt32(reader["isDeleteIconAllowed"]) : 0
                                });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = vaultList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ViewBurialVaultDetail(int branchId, int billToCustomerId, string vaultDate , int burialvaultid)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspBurialVaultDetailForEdit_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@burialvaultid", burialvaultid);
                        cmd.Parameters.AddWithValue("@billtocustomerid", billToCustomerId);
                        cmd.Parameters.AddWithValue("@branchid", branchId);
                        cmd.Parameters.AddWithValue("@vaultdate", vaultDate);

                        conn.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        List<object> Griddata = new List<object>();

                        if (reader.Read())
                        {
                            Griddata.Add(new
                            {
                                burialvaultid = reader["burialvaultid"],
                                branchid = reader["branchid"],
                                billtocustomerid = reader["billtocustomerid"],
                                vaultdate = reader["vaultdate"],

                                OpBal_500N = reader["opbal_500N"],
                                OpBal_200N = reader["opbal_200N"],
                                OpBal_100N = reader["opbal_100N"],
                                OpBal_50N = reader["opbal_50N"],
                                OpBal_20N = reader["opbal_20N"],
                                OpBal_10N = reader["opbal_10N"],
                                OpBal_5N = reader["opbal_5N"],
                                OpBal_2N = reader["opbal_2N"],
                                OpBal_1N = reader["opbal_1N"],
                                OpBal_20C = reader["opbal_20C"],
                                OpBal_10C = reader["opbal_10C"],
                                OpBal_5C = reader["opbal_5C"],
                                OpBal_2C = reader["opbal_2C"],
                                OpBal_1C = reader["opbal_1C"],
                                OpBal_01C = reader["opbal_01C"],
                                OpBal_Total = reader["opbal_total"],

                                cashReceivedFromNonBurialVault_500N = reader["cashReceivedFromNonBurialVault_500N"],
                                cashReceivedFromNonBurialVault_200N = reader["cashReceivedFromNonBurialVault_200N"],
                                cashReceivedFromNonBurialVault_100N = reader["cashReceivedFromNonBurialVault_100N"],
                                cashReceivedFromNonBurialVault_50N = reader["cashReceivedFromNonBurialVault_50N"],
                                cashReceivedFromNonBurialVault_20N = reader["cashReceivedFromNonBurialVault_20N"],
                                cashReceivedFromNonBurialVault_10N = reader["cashReceivedFromNonBurialVault_10N"],
                                cashReceivedFromNonBurialVault_5N = reader["cashReceivedFromNonBurialVault_5N"],
                                cashReceivedFromNonBurialVault_2N = reader["cashReceivedFromNonBurialVault_2N"],
                                cashReceivedFromNonBurialVault_1N = reader["cashReceivedFromNonBurialVault_1N"],
                                cashReceivedFromNonBurialVault_20C = reader["cashReceivedFromNonBurialVault_20C"],
                                cashReceivedFromNonBurialVault_10C = reader["cashReceivedFromNonBurialVault_10C"],
                                cashReceivedFromNonBurialVault_5C = reader["cashReceivedFromNonBurialVault_5C"],
                                cashReceivedFromNonBurialVault_2C = reader["cashReceivedFromNonBurialVault_2C"],
                                cashReceivedFromNonBurialVault_1C = reader["cashReceivedFromNonBurialVault_1C"],
                                cashReceivedFromNonBurialVault_01C = reader["cashReceivedFromNonBurialVault_01C"],
                                cashReceivedFromNonBurialVault_Total = reader["cashReceivedFromNonBurialVault_Total"],

                                CashPickup_500N = reader["cashpickup_500N"],
                                CashPickup_200N = reader["cashpickup_200N"],
                                CashPickup_100N = reader["cashpickup_100N"],
                                CashPickup_50N = reader["cashpickup_50N"],
                                CashPickup_20N = reader["cashpickup_20N"],
                                CashPickup_10N = reader["cashpickup_10N"],
                                CashPickup_5N = reader["cashpickup_5N"],
                                CashPickup_2N = reader["cashpickup_2N"],
                                CashPickup_1N = reader["cashpickup_1N"],
                                CashPickup_20C = reader["cashpickup_20C"],
                                CashPickup_10C = reader["cashpickup_10C"],
                                CashPickup_5C = reader["cashpickup_5C"],
                                CashPickup_2C = reader["cashpickup_2C"],
                                CashPickup_1C = reader["cashpickup_1C"],
                                CashPickup_01C = reader["cashpickup_01C"],
                                CashPickup_Total = reader["cashpickup_Total"],

                                OldPickup_500N = reader["OG_cashpickup_500N"],
                                OldPickup_200N = reader["OG_cashpickup_200N"],
                                OldPickup_100N = reader["OG_cashpickup_100N"],
                                OldPickup_50N = reader ["OG_cashpickup_50N"],
                                OldPickup_20N = reader ["OG_cashpickup_20N"],
                                OldPickup_10N = reader ["OG_cashpickup_10N"],
                                OldPickup_5N = reader  ["OG_cashpickup_5N"],
                                OldPickup_2N = reader  ["OG_cashpickup_2N"],
                                OldPickup_1N = reader  ["OG_cashpickup_1N"],
                                OldPickup_20C = reader ["OG_cashpickup_20C"],
                                OldPickup_10C = reader ["OG_cashpickup_10C"],
                                OldPickup_5C = reader  ["OG_cashpickup_5C"],
                                OldPickup_2C = reader  ["OG_cashpickup_2C"],
                                OldPickup_1C = reader  ["OG_cashpickup_1C"],
                                OldPickup_01C = reader["OG_cashpickup_01C"],
                                OldPickup_Total = reader["OG_cashpickup_Total"],

                                Overage_500N = reader["Overage_500N"],
                                Overage_200N = reader["Overage_200N"],
                                Overage_100N = reader["Overage_100N"],
                                Overage_50N = reader["Overage_50N"],
                                Overage_20N = reader["Overage_20N"],
                                Overage_10N = reader["Overage_10N"],
                                Overage_5N = reader["Overage_5N"],
                                Overage_2N = reader["Overage_2N"],
                                Overage_1N = reader["Overage_1N"],
                                Overage_20C = reader["Overage_20C"],
                                Overage_10C = reader["Overage_10C"],
                                Overage_5C = reader["Overage_5C"],
                                Overage_2C = reader["Overage_2C"],
                                Overage_1C = reader["Overage_1C"],
                                Overage_Total = reader["Overage_Total"],

                                Shortage_500N = reader["Shortage_500N"],
                                Shortage_200N = reader["Shortage_200N"],
                                Shortage_100N = reader["Shortage_100N"],
                                Shortage_50N = reader["Shortage_50N"],
                                Shortage_20N = reader["Shortage_20N"],
                                Shortage_10N = reader["Shortage_10N"],
                                Shortage_5N = reader["Shortage_5N"],
                                Shortage_2N = reader["Shortage_2N"],
                                Shortage_1N = reader["Shortage_1N"],
                                Shortage_20C = reader["Shortage_20C"],
                                Shortage_10C = reader["Shortage_10C"],
                                Shortage_5C = reader["Shortage_5C"],
                                Shortage_2C = reader["Shortage_2C"],
                                Shortage_1C = reader["Shortage_1C"],
                                Shortage_Total = reader["Shortage_Total"],

                                Suspected_500N = reader["Suspected_500N"],
                                Suspected_200N = reader["Suspected_200N"],
                                Suspected_100N = reader["Suspected_100N"],
                                Suspected_50N = reader["Suspected_50N"],
                                Suspected_20N = reader["Suspected_20N"],
                                Suspected_10N = reader["Suspected_10N"],
                                Suspected_5N = reader["Suspected_5N"],
                                Suspected_2N = reader["Suspected_2N"],
                                Suspected_1N = reader["Suspected_1N"],
                                Suspected_20C = reader["Suspected_20C"],
                                Suspected_10C = reader["Suspected_10C"],
                                Suspected_5C = reader["Suspected_5C"],
                                Suspected_2C = reader["Suspected_2C"],
                                Suspected_1C = reader["Suspected_1C"],
                                Suspected_Total = reader["Suspected_Total"],

                                ShortRecovered_500N = reader["ShortRecovered_500N"],
                                ShortRecovered_200N = reader["ShortRecovered_200N"],
                                ShortRecovered_100N = reader["ShortRecovered_100N"],
                                ShortRecovered_50N = reader["ShortRecovered_50N"],
                                ShortRecovered_20N = reader["ShortRecovered_20N"],
                                ShortRecovered_10N = reader["ShortRecovered_10N"],
                                ShortRecovered_5N = reader["ShortRecovered_5N"],
                                ShortRecovered_2N = reader["ShortRecovered_2N"],
                                ShortRecovered_1N = reader["ShortRecovered_1N"],
                                ShortRecovered_20C = reader["ShortRecovered_20C"],
                                ShortRecovered_10C = reader["ShortRecovered_10C"],
                                ShortRecovered_5C = reader["ShortRecovered_5C"],
                                ShortRecovered_2C = reader["ShortRecovered_2C"],
                                ShortRecovered_1C = reader["ShortRecovered_1C"],
                                ShortRecovered_Total = reader["ShortRecovered_Total"],

                                SuspectedRecovered_500N = reader["SuspectedRecovered_500N"],
                                SuspectedRecovered_200N = reader["SuspectedRecovered_200N"],
                                SuspectedRecovered_100N = reader["SuspectedRecovered_100N"],
                                SuspectedRecovered_50N = reader["SuspectedRecovered_50N"],
                                SuspectedRecovered_20N = reader["SuspectedRecovered_20N"],
                                SuspectedRecovered_10N = reader["SuspectedRecovered_10N"],
                                SuspectedRecovered_5N = reader["SuspectedRecovered_5N"],
                                SuspectedRecovered_2N = reader["SuspectedRecovered_2N"],
                                SuspectedRecovered_1N = reader["SuspectedRecovered_1N"],
                                SuspectedRecovered_20C = reader["SuspectedRecovered_20C"],
                                SuspectedRecovered_10C = reader["SuspectedRecovered_10C"],
                                SuspectedRecovered_5C = reader["SuspectedRecovered_5C"],
                                SuspectedRecovered_2C = reader["SuspectedRecovered_2C"],
                                SuspectedRecovered_1C = reader["SuspectedRecovered_1C"],
                                SuspectedRecovered_Total = reader["SuspectedRecovered_Total"],

                                Shortage_NONCCV_500N = reader["Shortage_NONCCV_500N"],
                                Shortage_NONCCV_200N = reader["Shortage_NONCCV_200N"],
                                Shortage_NONCCV_100N = reader["Shortage_NONCCV_100N"],
                                Shortage_NONCCV_50N = reader["Shortage_NONCCV_50N"],
                                Shortage_NONCCV_20N = reader["Shortage_NONCCV_20N"],
                                Shortage_NONCCV_10N = reader["Shortage_NONCCV_10N"],
                                Shortage_NONCCV_5N = reader["Shortage_NONCCV_5N"],
                                Shortage_NONCCV_2N = reader["Shortage_NONCCV_2N"],
                                Shortage_NONCCV_1N = reader["Shortage_NONCCV_1N"],
                                Shortage_NONCCV_20C = reader["Shortage_NONCCV_20C"],
                                Shortage_NONCCV_10C = reader["Shortage_NONCCV_10C"],
                                Shortage_NONCCV_5C = reader["Shortage_NONCCV_5C"],
                                Shortage_NONCCV_2C = reader["Shortage_NONCCV_2C"],
                                Shortage_NONCCV_1C = reader["Shortage_NONCCV_1C"],
                                Shortage_NONCCV_Total = reader["Shortage_NONCCV_Total"],

                                Suspected_NONCCV_500N = reader["Suspected_NONCCV_500N"],
                                Suspected_NONCCV_200N = reader["Suspected_NONCCV_200N"],
                                Suspected_NONCCV_100N = reader["Suspected_NONCCV_100N"],
                                Suspected_NONCCV_50N = reader["Suspected_NONCCV_50N"],
                                Suspected_NONCCV_20N = reader["Suspected_NONCCV_20N"],
                                Suspected_NONCCV_10N = reader["Suspected_NONCCV_10N"],
                                Suspected_NONCCV_5N = reader["Suspected_NONCCV_5N"],
                                Suspected_NONCCV_2N = reader["Suspected_NONCCV_2N"],
                                Suspected_NONCCV_1N = reader["Suspected_NONCCV_1N"],
                                Suspected_NONCCV_20C = reader["Suspected_NONCCV_20C"],
                                Suspected_NONCCV_10C = reader["Suspected_NONCCV_10C"],
                                Suspected_NONCCV_5C = reader["Suspected_NONCCV_5C"],
                                Suspected_NONCCV_2C = reader["Suspected_NONCCV_2C"],
                                Suspected_NONCCV_1C = reader["Suspected_NONCCV_1C"],
                                Suspected_NONCCV_Total = reader["Suspected_NONCCV_Total"],

                                TransferToBranch_500N = reader["transfertobranch_500N"],
                                TransferToBranch_200N = reader["transfertobranch_200N"],
                                TransferToBranch_100N = reader["transfertobranch_100N"],
                                TransferToBranch_50N = reader["transfertobranch_50N"],
                                TransferToBranch_20N = reader["transfertobranch_20N"],
                                TransferToBranch_10N = reader["transfertobranch_10N"],
                                TransferToBranch_5N = reader["transfertobranch_5N"],
                                TransferToBranch_2N = reader["transfertobranch_2N"],
                                TransferToBranch_1N = reader["transfertobranch_1N"],
                                TransferToBranch_20C = reader["transfertobranch_20C"],
                                TransferToBranch_10C = reader["transfertobranch_10C"],
                                TransferToBranch_5C = reader["transfertobranch_5C"],
                                TransferToBranch_2C = reader["transfertobranch_2C"],
                                TransferToBranch_1C = reader["transfertobranch_1C"],
                                TransferToBranch_01C = reader["transfertobranch_01C"],
                                TransferToBranch_Total = reader["transfertobranch_Total"],

                                ClBalVault_500N = reader["clbal_500N"],
                                ClBalVault_200N = reader["clbal_200N"],
                                ClBalVault_100N = reader["clbal_100N"],
                                ClBalVault_50N = reader["clbal_50N"],
                                ClBalVault_20N = reader["clbal_20N"],
                                ClBalVault_10N = reader["clbal_10N"],
                                ClBalVault_5N = reader["clbal_5N"],
                                ClBalVault_2N = reader["clbal_2N"],
                                ClBalVault_1N = reader["clbal_1N"],
                                ClBalVault_20C = reader["clbal_20C"],
                                ClBalVault_10C = reader["clbal_10C"],
                                ClBalVault_5C = reader["clbal_5C"],
                                ClBalVault_2C = reader["clbal_2C"],
                                ClBalVault_1C = reader["clbal_1C"],
                                ClBalVault_01C = reader["clbal_01C"],
                                ClBalVault_Total = reader["clbal_Total"],

                                ClBalamtVault_500N = reader["clbalamt_500N"],
                                ClBalamtVault_200N = reader["clbalamt_200N"],
                                ClBalamtVault_100N = reader["clbalamt_100N"],
                                ClBalamtVault_50N = reader["clbalamt_50N"],
                                ClBalamtVault_20N = reader["clbalamt_20N"],
                                ClBalamtVault_10N = reader["clbalamt_10N"],
                                ClBalamtVault_5N = reader["clbalamt_5N"],
                                ClBalamtVault_2N = reader["clbalamt_2N"],
                                ClBalamtVault_1N = reader["clbalamt_1N"],
                                ClBalamtVault_20C = reader["clbalamt_20C"],
                                ClBalamtVault_10C = reader["clbalamt_10C"],
                                ClBalamtVault_5C = reader["clbalamt_5C"],
                                ClBalamtVault_2C = reader["clbalamt_2C"],
                                ClBalamtVault_1C = reader["clbalamt_1C"],
                                ClBalamtVault_01C = reader["clbalamt_01C"],
                                ClBalamtVault_Total = reader["clbalamt_Total"],


                                remarks = reader["remarks"],
                                addedon = reader["addedon"],
                                addedby = reader["addedby"],
                                approvedon = reader["approvedon"],
                                approvedby = reader["approvedby"],
                                statusid = reader["statusid"],
                                isdeleted = reader["isdeleted"],
                                deletedby = reader["deletedby"],
                                deletedon = reader["deletedon"],
                                modifiedby = reader["modifiedby"],
                                modifiedon = reader["modifiedon"],
                                burialvaultid_last = reader["burialvaultid_last"],
                                isThisLatestVaultEntry = reader["isThisLatestVaultEntry"]



                            });    
                        }

                       

                        conn.Close();

                        return Json(new { Griddata = Griddata } , JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteVaultlistmainEntry(int id,int branchId, int billToCustomerId, string vaultDate, string remarks)
        {
            try
            {
                string Username = SessionParam.UserID;
                DateTime parsedVaultDate = DateTime.ParseExact(vaultDate,"dd/MM/yyyy",CultureInfo.InvariantCulture);

                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspDeleteVaultMainList_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@BurialVaultTid", id);
                        cmd.Parameters.AddWithValue("@branchId", branchId);
                        cmd.Parameters.AddWithValue("@billToCustomerId", billToCustomerId);
                        cmd.Parameters.Add("@vaultDate", SqlDbType.Date).Value = parsedVaultDate;
                        cmd.Parameters.AddWithValue("@Deletedby", Username);
                        cmd.Parameters.AddWithValue("@Remarks", remarks);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        return Json(new { success = true });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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

        public ActionResult GetVaultReports(string branches, string billtocustomerid, string fromDate, string toDate)
        {

            string branchIds = string.IsNullOrEmpty(branches) || branches == "0" ? null : branches;
            string CustomerIds = string.IsNullOrEmpty(billtocustomerid) || billtocustomerid == "0" ? null : billtocustomerid;
            string inventoryFrom = null;
            string inventoryTo = null;

            DateTime dtFrom = DateTime.MinValue;
            DateTime dtTo = DateTime.MinValue;

            if (!string.IsNullOrEmpty(fromDate))
            {
                dtFrom = Convert.ToDateTime(fromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryFrom = dtFrom.ToString("MM/dd/yyyy");
            }

            if (!string.IsNullOrEmpty(toDate))
            {
                dtTo = Convert.ToDateTime(toDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryTo = dtTo.ToString("MM/dd/yyyy");
            }

            string reportPath;
            if (dtFrom.Date == dtTo.Date)
            {
                reportPath = "CustomerSamedayReport_Burial";
            }
            else
            {
                reportPath = "CustomerMultipleReport_Burial";
            }


            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Remote,
                SizeToReportContent = false,
                ZoomPercent = 50,
                Width = Unit.Pixel(1200),
                Height = Unit.Pixel(1000),
                AsyncRendering = false,
                ShowPrintButton = true,
                ShowParameterPrompts = false
            };



            string user = WebConfigurationManager.AppSettings["user"];
            string password = WebConfigurationManager.AppSettings["Password"];
            string domain = WebConfigurationManager.AppSettings["domain"];

            IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

            //string reportPath = string.IsNullOrEmpty(reportType) ? "rptConsigneeReport_CommonFormat" : reportType;
            rptViewer.ServerReport.ReportPath = "/" + reportPath;


            ReportParameter[] Param = new ReportParameter[4];
            Param[0] = new ReportParameter("branchid", branchIds);
            Param[1] = new ReportParameter("billtocustomerid", CustomerIds);
            Param[2] = new ReportParameter("Fromdate", inventoryFrom);
            Param[3] = new ReportParameter("Todate", inventoryTo);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();


            ViewBag.ReportViewer = rptViewer;
            return PartialView("_GetCustomerReports");
        }


        public ActionResult GetVaultClosingReports(string branches, string fromDate, string toDate)
        {

            string branchIds = string.IsNullOrEmpty(branches) || branches == "0" ? null : branches;
            string inventoryFrom = null;
            string inventoryTo = null;

            DateTime dtFrom = DateTime.MinValue;
            DateTime dtTo = DateTime.MinValue;

            if (!string.IsNullOrEmpty(fromDate))
            {
                dtFrom = Convert.ToDateTime(fromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryFrom = dtFrom.ToString("MM/dd/yyyy");
            }

            if (!string.IsNullOrEmpty(toDate))
            {
                dtTo = Convert.ToDateTime(toDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryTo = dtTo.ToString("MM/dd/yyyy");
            }


            string reportPath = "VaultClosingReport_Burial";
           

            Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer
            {
                ProcessingMode = ProcessingMode.Remote,
                SizeToReportContent = false,
                ZoomPercent = 50,
                Width = Unit.Pixel(1200),
                Height = Unit.Pixel(1000),
                AsyncRendering = false,
                ShowPrintButton = true,
                ShowParameterPrompts = false
            };



            string user = WebConfigurationManager.AppSettings["user"];
            string password = WebConfigurationManager.AppSettings["Password"];
            string domain = WebConfigurationManager.AppSettings["domain"];

            IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

            //string reportPath = string.IsNullOrEmpty(reportType) ? "rptConsigneeReport_CommonFormat" : reportType;
            rptViewer.ServerReport.ReportPath = "/" + reportPath;


            ReportParameter[] Param = new ReportParameter[3];
            Param[0] = new ReportParameter("branchid", branchIds);
            Param[1] = new ReportParameter("Fromdate", inventoryFrom);
            Param[2] = new ReportParameter("Todate", inventoryTo);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();


            ViewBag.ReportViewer = rptViewer;
            return PartialView("_GetvaultClosingReports");
        }


        [HttpGet]
        public JsonResult GetPickupDetailStopWise(int billToCustomerId, int branchId, string vaultDate)
        {
            var result = new List<PickupDetailStopWiseVM>();

            string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
            DateTime dt = Convert.ToDateTime(vaultDate);

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("uspGetPickupDetailStopWise_Burial", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@billtocustomerid", SqlDbType.Int).Value = billToCustomerId;
                cmd.Parameters.Add("@branchid", SqlDbType.Int).Value = branchId;
                cmd.Parameters.Add("@vaultdate", SqlDbType.VarChar, 10).Value = dt.ToString("dd/MM/yyyy"); ;

                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var row = new PickupDetailStopWiseVM
                        {
                            StopName = rdr["stopname"]?.ToString(),
                            StopDesc = rdr["stopdesc"]?.ToString(),
                            PickupDate = rdr["pickupdate"] == DBNull.Value ? DateTime.MinValue: Convert.ToDateTime(rdr["pickupdate"]),
                            DepSlipNo = rdr["depslipno"]?.ToString(),
                            ScratchCardNo = rdr["scratchcardno"]?.ToString(),
                            CustomerName = rdr["customername"]?.ToString(),
                            BranchName = rdr["branchname"]?.ToString(),
                            PickupAmount = rdr["pickup_amount"] == DBNull.Value ? 0: Convert.ToDecimal(rdr["pickup_amount"])
                        };

                        result.Add(row);
                    }
                }
            }

            return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
        }

        //Transfer Report 
        public ActionResult TransferReport()
        {
            string branch_ids = Convert.ToString(Session["User_BranchIDs"]);

            cdpStopBAL bal = new cdpStopBAL();

            TransferReport1 model = new TransferReport1();

            model.branchList = bal.getBranchListBAL(branch_ids);

            if (model.branchList == null)
            {
                model.branchList = new List<branch>();
            }

            return View("TransferReport", model);
        }
        [HttpPost]

        public ActionResult GetTransferReport(string fromDate, string toDate, int fromBranchId, int toBranchId)
        {
            try
            {
                Microsoft.Reporting.WebForms.ReportViewer rptViewer = new ReportViewer
                {
                    ProcessingMode = ProcessingMode.Remote,
                    SizeToReportContent = false,
                    ZoomPercent = 50,
                    Width = Unit.Pixel(1200),
                    Height = Unit.Pixel(1000),
                    AsyncRendering = false,
                    ShowPrintButton = true,
                    ShowParameterPrompts = false
                };

                string user = WebConfigurationManager.AppSettings["user"];
                string password = WebConfigurationManager.AppSettings["Password"];
                string domain = WebConfigurationManager.AppSettings["domain"];

                IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

                rptViewer.ServerReport.ReportServerCredentials = irsc;
                rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

                rptViewer.ServerReport.ReportPath = "/BurialTransferReport_BURIAL";

                if (fromBranchId == 0)
                {
                    fromBranchId = 0;
                }

                if (toBranchId == 0)
                {
                    toBranchId = 0;
                }

                ReportParameter[] Param = new ReportParameter[4];

                Param[0] = new ReportParameter("fromdate", fromDate);
                Param[1] = new ReportParameter("todate", toDate);
                Param[2] = new ReportParameter("frombranchid", fromBranchId.ToString());
                Param[3] = new ReportParameter("tobranchid", toBranchId.ToString());

                rptViewer.ServerReport.SetParameters(Param);
                rptViewer.ServerReport.Refresh();

                ViewBag.ReportViewer = rptViewer;

                return PartialView("_TransferReport");
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }

    }
}