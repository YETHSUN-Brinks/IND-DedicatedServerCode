using CDPStopEntry.CDP_DAL;
using CDPStopEntry.Content.Authorization;
using CDPStopEntry.Models;
using Microsoft.Ajax.Utilities;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;

namespace CDPStopEntry.Controllers
{
    public class BurialBranchEntryController : Controller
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

        public JsonResult DDLBranchtransfer()
        {
            try
            {
                BurialDal data = new BurialDal();
                var branchList = data.getBranchListTransfer();
                return Json(branchList.Select(c => new { BranchId = c.branchid, BranchName = c.branchname }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while fetching funding data: " + ex.Message);
                return Json("An error occurred while fetching funding data.");
            }
        }

        [HttpPost]
        public JsonResult GetBurialBranchDetail(string branch, string runDate)
        {
            try
            {
                string formattedDate = DateTime.ParseExact(runDate, "yyyy-MM-dd", CultureInfo.InvariantCulture)
                                       .ToString("dd/MM/yyyy");
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetBurialBranchVaultEntryDetail_AddMode_Burial", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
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
                                branch_OpBal_500N = reader["opbal_500N"],
                                branch_OpBal_200N = reader["opbal_200N"],
                                branch_OpBal_100N = reader["opbal_100N"],
                                branch_OpBal_50N = reader["opbal_50N"],
                                branch_OpBal_20N = reader["opbal_20N"],
                                branch_OpBal_10N = reader["opbal_10N"],
                                branch_OpBal_5N = reader["opbal_5N"],
                                branch_OpBal_2N = reader["opbal_2N"],
                                branch_OpBal_1N = reader["opbal_1N"],
                                branch_OpBal_20C = reader["opbal_20C"],
                                branch_OpBal_10C = reader["opbal_10C"],
                                branch_OpBal_5C = reader["opbal_5C"],
                                branch_OpBal_2C = reader["opbal_2C"],
                                branch_OpBal_1C = reader["opbal_1C"],
                                branch_OpBal_01C = reader["opbal_01C"],
                                branch_OpBal_Total = reader["opbal_total"],

                                cashReceivedFromBurialCustomerVault_500N = reader["cashReceivedFromBurialCustomerVault_500N"],
                                cashReceivedFromBurialCustomerVault_200N = reader["cashReceivedFromBurialCustomerVault_200N"],
                                cashReceivedFromBurialCustomerVault_100N = reader["cashReceivedFromBurialCustomerVault_100N"],
                                cashReceivedFromBurialCustomerVault_50N = reader["cashReceivedFromBurialCustomerVault_50N"],
                                cashReceivedFromBurialCustomerVault_20N = reader["cashReceivedFromBurialCustomerVault_20N"],
                                cashReceivedFromBurialCustomerVault_10N = reader["cashReceivedFromBurialCustomerVault_10N"],
                                cashReceivedFromBurialCustomerVault_5N = reader["cashReceivedFromBurialCustomerVault_5N"],
                                cashReceivedFromBurialCustomerVault_2N = reader["cashReceivedFromBurialCustomerVault_2N"],
                                cashReceivedFromBurialCustomerVault_1N = reader["cashReceivedFromBurialCustomerVault_1N"],
                                cashReceivedFromBurialCustomerVault_20C = reader["cashReceivedFromBurialCustomerVault_20C"],
                                cashReceivedFromBurialCustomerVault_10C = reader["cashReceivedFromBurialCustomerVault_10C"],
                                cashReceivedFromBurialCustomerVault_5C = reader["cashReceivedFromBurialCustomerVault_5C"],
                                cashReceivedFromBurialCustomerVault_2C = reader["cashReceivedFromBurialCustomerVault_2C"],
                                cashReceivedFromBurialCustomerVault_1C = reader["cashReceivedFromBurialCustomerVault_1C"],
                                cashReceivedFromBurialCustomerVault_01C = reader["cashReceivedFromBurialCustomerVault_01C"],
                                cashReceivedFromBurialCustomerVault_Total = reader["cashReceivedFromBurialCustomerVault_Total"],

                                Deposit_500N = reader["deposit_500N"],
                                Deposit_200N = reader["deposit_200N"],
                                Deposit_100N = reader["deposit_100N"],
                                Deposit_50N = reader["deposit_50N"],
                                Deposit_20N = reader["deposit_20N"],
                                Deposit_10N = reader["deposit_10N"],
                                Deposit_5N = reader["deposit_5N"],
                                Deposit_2N = reader["deposit_2N"],
                                Deposit_1N = reader["deposit_1N"],
                                Deposit_20C = reader["deposit_20C"],
                                Deposit_10C = reader["deposit_10C"],
                                Deposit_5C = reader["deposit_5C"],
                                Deposit_2C = reader["deposit_2C"],
                                Deposit_1C = reader["deposit_1C"],
                                Deposit_01C = reader["deposit_01C"],
                                Deposit_Total = reader["deposit_Total"],

                                branch_TransferToBranch_500N = reader["transfertobranch_500N"],
                                branch_TransferToBranch_200N = reader["transfertobranch_200N"],
                                branch_TransferToBranch_100N = reader["transfertobranch_100N"],
                                branch_TransferToBranch_50N = reader["transfertobranch_50N"],
                                branch_TransferToBranch_20N = reader["transfertobranch_20N"],
                                branch_TransferToBranch_10N = reader["transfertobranch_10N"],
                                branch_TransferToBranch_5N = reader["transfertobranch_5N"],
                                branch_TransferToBranch_2N = reader["transfertobranch_2N"],
                                branch_TransferToBranch_1N = reader["transfertobranch_1N"],
                                branch_TransferToBranch_20C = reader["transfertobranch_20C"],
                                branch_TransferToBranch_10C = reader["transfertobranch_10C"],
                                branch_TransferToBranch_5C = reader["transfertobranch_5C"],
                                branch_TransferToBranch_2C = reader["transfertobranch_2C"],
                                branch_TransferToBranch_1C = reader["transfertobranch_1C"],
                                branch_TransferToBranch_01C = reader["transfertobranch_01C"],
                                branch_TransferToBranch_Total = reader["transfertobranch_Total"],

                                ReceivedFromBranch_500N = reader["receivedfrombranch_500N"],
                                ReceivedFromBranch_200N = reader["receivedfrombranch_200N"],
                                ReceivedFromBranch_100N = reader["receivedfrombranch_100N"],
                                ReceivedFromBranch_50N = reader["receivedfrombranch_50N"],
                                ReceivedFromBranch_20N = reader["receivedfrombranch_20N"],
                                ReceivedFromBranch_10N = reader["receivedfrombranch_10N"],
                                ReceivedFromBranch_5N = reader["receivedfrombranch_5N"],
                                ReceivedFromBranch_2N = reader["receivedfrombranch_2N"],
                                ReceivedFromBranch_1N = reader["receivedfrombranch_1N"],
                                ReceivedFromBranch_20C = reader["receivedfrombranch_20C"],
                                ReceivedFromBranch_10C = reader["receivedfrombranch_10C"],
                                ReceivedFromBranch_5C = reader["receivedfrombranch_5C"],
                                ReceivedFromBranch_2C = reader["receivedfrombranch_2C"],
                                ReceivedFromBranch_1C = reader["receivedfrombranch_1C"],
                                ReceivedFromBranch_01C = reader["receivedfrombranch_01C"],
                                ReceivedFromBranch_Total = reader["receivedfrombranch_Total"],

                                ConversionOut_500N = reader["conversionOut_500N"],
                                ConversionOut_200N = reader["conversionOut_200N"],
                                ConversionOut_100N = reader["conversionOut_100N"],
                                ConversionOut_50N = reader["conversionOut_50N"],
                                ConversionOut_20N = reader["conversionOut_20N"],
                                ConversionOut_10N = reader["conversionOut_10N"],
                                ConversionOut_5N = reader["conversionOut_5N"],
                                ConversionOut_2N = reader["conversionOut_2N"],
                                ConversionOut_1N = reader["conversionOut_1N"],
                                ConversionOut_20C = reader["conversionOut_20C"],
                                ConversionOut_10C = reader["conversionOut_10C"],
                                ConversionOut_5C = reader["conversionOut_5C"],
                                ConversionOut_2C = reader["conversionOut_2C"],
                                ConversionOut_1C = reader["conversionOut_1C"],
                                ConversionOut_01C = reader["conversionOut_01C"],
                                ConversionOut_Total = reader["conversionOut_Total"]
,
                                ConversionIn_500N = reader["conversionIn_500N"],
                                ConversionIn_200N = reader["conversionIn_200N"],
                                ConversionIn_100N = reader["conversionIn_100N"],
                                ConversionIn_50N = reader["conversionIn_50N"],
                                ConversionIn_20N = reader["conversionIn_20N"],
                                ConversionIn_10N = reader["conversionIn_10N"],
                                ConversionIn_5N = reader["conversionIn_5N"],
                                ConversionIn_2N = reader["conversionIn_2N"],
                                ConversionIn_1N = reader["conversionIn_1N"],
                                ConversionIn_20C = reader["conversionIn_20C"],
                                ConversionIn_10C = reader["conversionIn_10C"],
                                ConversionIn_5C = reader["conversionIn_5C"],
                                ConversionIn_2C = reader["conversionIn_2C"],
                                ConversionIn_1C = reader["conversionIn_1C"],
                                ConversionIn_01C = reader["conversionIn_01C"],
                                ConversionIn_Total = reader["conversionIn_Total"],

                                ClosingBalTrfInTransit_500N = reader["closingBalTrfInTransit_500N"],
                                ClosingBalTrfInTransit_200N = reader["closingBalTrfInTransit_200N"],
                                ClosingBalTrfInTransit_100N = reader["closingBalTrfInTransit_100N"],
                                ClosingBalTrfInTransit_50N = reader["closingBalTrfInTransit_50N"],
                                ClosingBalTrfInTransit_20N = reader["closingBalTrfInTransit_20N"],
                                ClosingBalTrfInTransit_10N = reader["closingBalTrfInTransit_10N"],
                                ClosingBalTrfInTransit_5N = reader["closingBalTrfInTransit_5N"],
                                ClosingBalTrfInTransit_2N = reader["closingBalTrfInTransit_2N"],
                                ClosingBalTrfInTransit_1N = reader["closingBalTrfInTransit_1N"],
                                ClosingBalTrfInTransit_20C = reader["closingBalTrfInTransit_20C"],
                                ClosingBalTrfInTransit_10C = reader["closingBalTrfInTransit_10C"],
                                ClosingBalTrfInTransit_5C = reader["closingBalTrfInTransit_5C"],
                                ClosingBalTrfInTransit_2C = reader["closingBalTrfInTransit_2C"],
                                ClosingBalTrfInTransit_1C = reader["closingBalTrfInTransit_1C"],
                                ClosingBalTrfInTransit_01C = reader["closingBalTrfInTransit_01C"],
                                ClosingBalTrfInTransit_Total = reader["closingBalTrfInTransit_Total"],

                                Overagereturn_500N = reader["Overagereturn_500N"],
                                Overagereturn_200N = reader["Overagereturn_200N"],
                                Overagereturn_100N = reader["Overagereturn_100N"],
                                Overagereturn_50N = reader["Overagereturn_50N"],
                                Overagereturn_20N = reader["Overagereturn_20N"],
                                Overagereturn_10N = reader["Overagereturn_10N"],
                                Overagereturn_5N = reader["Overagereturn_5N"],
                                Overagereturn_2N = reader["Overagereturn_2N"],
                                Overagereturn_1N = reader["Overagereturn_1N"],
                                Overagereturn_20C = reader["Overagereturn_20C"],
                                Overagereturn_10C = reader["Overagereturn_10C"],
                                Overagereturn_5C = reader["Overagereturn_5C"],
                                Overagereturn_2C = reader["Overagereturn_2C"],
                                Overagereturn_1C = reader["Overagereturn_1C"],
                                Overagereturn_01C = reader["Overagereturn_01C"],
                                Overagereturn_Total = reader["Overagereturn_Total"],

                                branch_ClBal_500N = reader["clbal_500N"],
                                branch_ClBal_200N = reader["clbal_200N"],
                                branch_ClBal_100N = reader["clbal_100N"],
                                branch_ClBal_50N = reader["clbal_50N"],
                                branch_ClBal_20N = reader["clbal_20N"],
                                branch_ClBal_10N = reader["clbal_10N"],
                                branch_ClBal_5N = reader["clbal_5N"],
                                branch_ClBal_2N = reader["clbal_2N"],
                                branch_ClBal_1N = reader["clbal_1N"],
                                branch_ClBal_20C = reader["clbal_20C"],
                                branch_ClBal_10C = reader["clbal_10C"],
                                branch_ClBal_5C = reader["clbal_5C"],
                                branch_ClBal_2C = reader["clbal_2C"],
                                branch_ClBal_1C = reader["clbal_1C"],
                                branch_ClBal_01C = reader["clbal_01C"],
                                branch_ClBal_Total = reader["clbal_Total"],

                                branch_ClBalamt_500N = reader["clbalamt_500N"],
                                branch_ClBalamt_200N = reader["clbalamt_200N"],
                                branch_ClBalamt_100N = reader["clbalamt_100N"],
                                branch_ClBalamt_50N = reader["clbalamt_50N"],
                                branch_ClBalamt_20N = reader["clbalamt_20N"],
                                branch_ClBalamt_10N = reader["clbalamt_10N"],
                                branch_ClBalamt_5N = reader["clbalamt_5N"],
                                branch_ClBalamt_2N = reader["clbalamt_2N"],
                                branch_ClBalamt_1N = reader["clbalamt_1N"],
                                branch_ClBalamt_20C = reader["clbalamt_20C"],
                                branch_ClBalamt_10C = reader["clbalamt_10C"],
                                branch_ClBalamt_5C = reader["clbalamt_5C"],
                                branch_ClBalamt_2C = reader["clbalamt_2C"],
                                branch_ClBalamt_1C = reader["clbalamt_1C"],
                                branch_ClBalamt_01C = reader["clbalamt_01C"],
                                branch_ClBalamt_Total = reader["clbalamt_Total"]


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
        public JsonResult GetVaultTransferEntry(int branchid, string vaultdate,string mode)
        {
            DataTable dt = new DataTable();
            try
            {
                DateTime parsedDate;
                if (DateTime.TryParse(vaultdate, out parsedDate))
                {
                    vaultdate = parsedDate.ToString("dd/MM/yyyy");
                }

                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetVaultTransferEntry_Burial", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@vaultdate", vaultdate);
                        cmd.Parameters.AddWithValue("@mode", mode);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }


                var vaultEntries = dt.AsEnumerable().Select(row => new
                {
                    BurialVaultTransferId = row["burialvaulttransferid"],
                    TransferDate = row["TransferDate"],
                    TransferBranch = row["TransferBranch"],
                    TransferBranchid = row["TransferBranchid"],
                    Trf_500N = row["trf_500N"],
                    Trf_200N = row["trf_200N"],
                    Trf_100N = row["trf_100N"],
                    Trf_50N = row["trf_50N"],
                    Trf_20N = row["trf_20N"],
                    Trf_10N = row["trf_10N"],
                    Trf_5N = row["trf_5N"],
                    Trf_2N = row["trf_2N"],
                    Trf_1N = row["trf_1N"],
                    Trf_20C = row["trf_20C"],
                    Trf_10C = row["trf_10C"],
                    Trf_5C = row["trf_5C"],
                    Trf_2C = row["trf_2C"],
                    Trf_1C = row["trf_1C"],
                    IsDeletedIconVisible = row["isDeletedIconVisible"]
                }).ToList();

                return Json(vaultEntries, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteVaultTransferEntry(int id)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspDeleteVaultTransferEntry_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@BurialVaultTransferId", id);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Json(new { success = true });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No record found or could not delete." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteBranchlistmainEntry(int id,int branchId, string vaultDate, string remarks)
        {
            try
            {
                string Username = SessionParam.UserID;
                DateTime parsedVaultDate = DateTime.ParseExact(vaultDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspDeletebranchMainList_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@BurialVaultTid", id);
                        cmd.Parameters.AddWithValue("@branchId", branchId);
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

        //[HttpPost]
        //public JsonResult ShowAuditEntry(int id)
        //{
        //    try
        //    {
        //        string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        //        List<object> auditEntries = new List<object>();

        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            using (SqlCommand cmd = new SqlCommand("View_TransferEntry_Auditlog_Burial", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@burialvaultid", id);

        //                conn.Open();
        //                using (SqlDataReader reader = cmd.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        var entry = new
        //                        {
        //                            TransferFrom = reader["TransferFrom"]?.ToString(),
        //                            TransferTo = reader["TransferTo"]?.ToString(),
        //                            TransferOn = reader["TransferOn"] != DBNull.Value ? Convert.ToDateTime(reader["TransferOn"]).ToString("dd-MM-yyyy HH:mm:ss") : null,
        //                            TransferBy = reader["TransferBy"]?.ToString(),
        //                            DeletedOn = reader["DeletedOn"] != DBNull.Value ? Convert.ToDateTime(reader["DeletedOn"]).ToString("dd-MM-yyyy HH:mm:ss") : null,
        //                            DeletedBy = reader["DeletedBy"]?.ToString(),
        //                            Status = reader["Status"]?.ToString()
        //                        };

        //                        auditEntries.Add(entry);
        //                    }
        //                }
        //            }
        //        }

        //        return Json(new { success = true, data = auditEntries });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}


        [HttpPost]
        public JsonResult GetVaultinEntry(int branchid, string vaultdate , string action)
        {
            List<VaultEntryModel> vaultEntries = new List<VaultEntryModel>();

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetBurialConversionInOutData_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@vaultdate", Convert.ToDateTime(vaultdate)); 
                        cmd.Parameters.AddWithValue("@action", action);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                vaultEntries.Add(new VaultEntryModel
                                {
                                    conversionid = reader.IsDBNull(reader.GetOrdinal("conversionid")) ? 0 : Convert.ToInt32(reader["conversionid"]),
                                    burialvaultid_OUT = reader.IsDBNull(reader.GetOrdinal("burialvaultid_OUT")) ? 0 : Convert.ToInt32(reader["burialvaultid_OUT"]),
                                    VaultDate = reader["vaultDate"].ToString(),
                                    Remarks = reader["Remarks"].ToString(),
                                    ConversionOut_500N = Convert.ToInt32(reader["conversionOut_500N"]),
                                    ConversionOut_200N = Convert.ToInt32(reader["conversionOut_200N"]),
                                    ConversionOut_100N = Convert.ToInt32(reader["conversionOut_100N"]),
                                    ConversionOut_50N = Convert.ToInt32(reader["conversionOut_50N"]),
                                    ConversionOut_20N = Convert.ToInt32(reader["conversionOut_20N"]),
                                    ConversionOut_10N = Convert.ToInt32(reader["conversionOut_10N"]),
                                    ConversionOut_5N = Convert.ToInt32(reader["conversionOut_5N"]),
                                    ConversionOut_2N = Convert.ToInt32(reader["conversionOut_2N"]),
                                    ConversionOut_1N = Convert.ToInt32(reader["conversionOut_1N"]),
                                    ConversionOut_20C = Convert.ToInt32(reader["conversionOut_20C"]),
                                    ConversionOut_10C = Convert.ToInt32(reader["conversionOut_10C"]),
                                    ConversionOut_5C = Convert.ToInt32(reader["conversionOut_5C"]),
                                    ConversionOut_2C = Convert.ToInt32(reader["conversionOut_2C"]),
                                    ConversionOut_1C = Convert.ToInt32(reader["conversionOut_1C"]),
                                    ConversionOut_01C = Convert.ToInt32(reader["conversionOut_01C"]),

                                    ConversionIn_500N = Convert.ToInt32(reader["conversionIn_500N"]),
                                    ConversionIn_200N = Convert.ToInt32(reader["conversionIn_200N"]),
                                    ConversionIn_100N = Convert.ToInt32(reader["conversionIn_100N"]),
                                    ConversionIn_50N = Convert.ToInt32(reader["conversionIn_50N"]),
                                    ConversionIn_20N = Convert.ToInt32(reader["conversionIn_20N"]),
                                    ConversionIn_10N = Convert.ToInt32(reader["conversionIn_10N"]),
                                    ConversionIn_5N = Convert.ToInt32(reader["conversionIn_5N"]),
                                    ConversionIn_2N = Convert.ToInt32(reader["conversionIn_2N"]),
                                    ConversionIn_1N = Convert.ToInt32(reader["conversionIn_1N"]),
                                    ConversionIn_20C = Convert.ToInt32(reader["conversionIn_20C"]),
                                    ConversionIn_10C = Convert.ToInt32(reader["conversionIn_10C"]),
                                    ConversionIn_5C = Convert.ToInt32(reader["conversionIn_5C"]),
                                    ConversionIn_2C = Convert.ToInt32(reader["conversionIn_2C"]),
                                    ConversionIn_1C = Convert.ToInt32(reader["conversionIn_1C"]),
                                    ConversionIn_01C = Convert.ToInt32(reader["conversionIn_01C"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }

            return Json(vaultEntries, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetVaultreceivedEntry(int branchid, string vaultdate)
        {
            DataTable dt = new DataTable();
            try
            {
                DateTime parsedDate;
                if (DateTime.TryParse(vaultdate, out parsedDate))
                {
                    vaultdate = parsedDate.ToString("dd/MM/yyyy");
                }

                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetVaultBranchReceivedEntry_Burial", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@vaultdate", vaultdate);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }


                var vaultEntries = dt.AsEnumerable().Select(row => new
                {
                    BurialVaultTransferId = row["burialvaulttransferid"],
                    TransferDate = row["TransferDate"],
                    FromBranch = row["FromBranch"],
                    TransferReceived_500N = row["trf_500N"],
                    TransferReceived_200N = row["trf_200N"],
                    TransferReceived_100N = row["trf_100N"],
                    TransferReceived_50N = row["trf_50N"],
                    TransferReceived_20N = row["trf_20N"],
                    TransferReceived_10N = row["trf_10N"],
                    TransferReceived_5N = row["trf_5N"],
                    TransferReceived_2N = row["trf_2N"],
                    TransferReceived_1N = row["trf_1N"],
                    TransferReceived_20C = row["trf_20C"],
                    TransferReceived_10C = row["trf_10C"],
                    TransferReceived_5C = row["trf_5C"],
                    TransferReceived_2C = row["trf_2C"],
                    TransferReceived_1C = row["trf_1C"],
                }).ToList();

                return Json(vaultEntries, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult GetCustomerTransferData(int branchid, string vaultdate)
        {
            List<CustomerTransferDataViewModel> result = new List<CustomerTransferDataViewModel>();
           
            string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetCustomerTransferData_Burial", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@branchid", branchid);
                    cmd.Parameters.AddWithValue("@vaultdate", vaultdate);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        result.Add(new CustomerTransferDataViewModel
                        {
                            Customer = reader["billtocustomer"].ToString(),
                            Amount = Convert.ToDecimal(reader["total_amount"]),
                            CustomerData_500N = Convert.ToInt32(reader["customerdata_500N"]),
                            CustomerData_200N = Convert.ToInt32(reader["customerdata_200N"]),
                            CustomerData_100N = Convert.ToInt32(reader["customerdata_100N"]),
                            CustomerData_50N = Convert.ToInt32(reader["customerdata_50N"]),
                            CustomerData_20N = Convert.ToInt32(reader["customerdata_20N"]),
                            CustomerData_10N = Convert.ToInt32(reader["customerdata_10N"]),
                            CustomerData_5N = Convert.ToInt32(reader["customerdata_5N"]),
                            CustomerData_2N = Convert.ToInt32(reader["customerdata_2N"]),
                            CustomerData_1N = Convert.ToInt32(reader["customerdata_1N"]),

                            CustomerData_20C = Convert.ToInt32(reader["customerdata_20C"]),
                            CustomerData_10C = Convert.ToInt32(reader["customerdata_10C"]),
                            CustomerData_5C = Convert.ToInt32(reader["customerdata_5C"]),
                            CustomerData_2C = Convert.ToInt32(reader["customerdata_2C"]),
                            CustomerData_1C = Convert.ToInt32(reader["customerdata_1C"]),
                            CustomerData_01C = Convert.ToDecimal(reader["customerdata_01C"])
                        });
                    }
                }
            }

            return Json(result);
        }

        [HttpPost]
        public JsonResult GetDepositData(int branchid, string vaultdate)
        {
            List<CustomerTDepositDataViewModel> result = new List<CustomerTDepositDataViewModel>();

            string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("GetCustomerDepositData_Burial", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@branchid", branchid);
                    cmd.Parameters.AddWithValue("@vaultdate", vaultdate);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        result.Add(new CustomerTDepositDataViewModel
                        {
                            BankName = reader["bankname"].ToString(),
                            AccountNumber = reader["accountnumber"].ToString(),
                            DepositData_500N = Convert.ToInt32(reader["Depositdata_500N"]),
                            DepositData_200N = Convert.ToInt32(reader["Depositdata_200N"]),
                            DepositData_100N = Convert.ToInt32(reader["Depositdata_100N"]),
                            DepositData_50N =  Convert.ToInt32(reader["Depositdata_50N"]),
                            DepositData_20N =  Convert.ToInt32(reader["Depositdata_20N"]),
                            DepositData_10N =  Convert.ToInt32(reader["Depositdata_10N"]),
                            DepositData_5N =   Convert.ToInt32(reader["Depositdata_5N"]),
                            DepositData_2N =   Convert.ToInt32(reader["Depositdata_2N"]),
                            DepositData_1N =   Convert.ToInt32(reader["Depositdata_1N"]),
                           
                            DepositData_20C = Convert.ToInt32(reader["Depositdata_20C"]),
                            DepositData_10C = Convert.ToInt32(reader["Depositdata_10C"]),
                            DepositData_5C =  Convert.ToInt32(reader["Depositdata_5C"]),
                            DepositData_2C =  Convert.ToInt32(reader["Depositdata_2C"]),
                            DepositData_1C =  Convert.ToInt32(reader["Depositdata_1C"]),
                            DepositData_01C = Convert.ToDecimal(reader["Depositdata_01C"])
                        });
                    }
                }
            }

            return Json(result);
        }

        public JsonResult InsertDataBranch(int branchid, string vaultdate, int burialvaultid_last, string action, string BranchentryRemarks,string OveragereturnRemarks, 
                                           List<VaultTransferModel> TransferData, List<ConversionModel> ConversionData, BranchDataModel VaultData, string burialvaulttransferids, List<OveragePhotoModel> UploadedFiles)
        {
            try
            {
                TransferData = TransferData ?? new List<VaultTransferModel>();
                ConversionData = ConversionData ?? new List<ConversionModel>();
                VaultData = VaultData ?? new BranchDataModel();


                DataTable OverageFileUDT = new DataTable();
                OverageFileUDT.Columns.Add("filename", typeof(string));
                OverageFileUDT.Columns.Add("filepath", typeof(string));
                OverageFileUDT.Columns.Add("uploadedby", typeof(string));
                OverageFileUDT.Columns.Add("uploadedon", typeof(string));

                if (UploadedFiles != null)
                {
                    foreach (var file in UploadedFiles)
                    {
                        OverageFileUDT.Rows.Add(file.Filename, file.Filepath);
                    }
                }


                DataTable TransferUdt = new DataTable();
                TransferUdt.Columns.Add("burialvaulttransferid", typeof(int));
                TransferUdt.Columns.Add("transferfromBranchId", typeof(int));
                TransferUdt.Columns.Add("transfertoBranchId", typeof(int));
                TransferUdt.Columns.Add("trf_500N", typeof(int));
                TransferUdt.Columns.Add("trf_200N", typeof(int));
                TransferUdt.Columns.Add("trf_100N", typeof(int));
                TransferUdt.Columns.Add("trf_50N", typeof(int));
                TransferUdt.Columns.Add("trf_20N", typeof(int));
                TransferUdt.Columns.Add("trf_10N", typeof(int));
                TransferUdt.Columns.Add("trf_5N", typeof(int));
                TransferUdt.Columns.Add("trf_2N", typeof(int));
                TransferUdt.Columns.Add("trf_1N", typeof(int));
                TransferUdt.Columns.Add("trf_20C", typeof(int));
                TransferUdt.Columns.Add("trf_10C", typeof(int));
                TransferUdt.Columns.Add("trf_5C", typeof(int));
                TransferUdt.Columns.Add("trf_2C", typeof(int));
                TransferUdt.Columns.Add("trf_1C", typeof(int));

                foreach (var item in TransferData)
                {
                    if (item != null)
                    {
                        TransferUdt.Rows.Add(
                            Convert.ToInt32(item.BurialVaultTransferId),
                            Convert.ToInt32(item.Transferfrombranchid),
                            Convert.ToInt32(item.Transfertobranchid),
                            Convert.ToInt32(item.Trf_500N),
                            Convert.ToInt32(item.Trf_200N),
                            Convert.ToInt32(item.Trf_100N),
                            Convert.ToInt32(item.Trf_50N),
                            Convert.ToInt32(item.Trf_20N),
                            Convert.ToInt32(item.Trf_10N),
                            Convert.ToInt32(item.Trf_5N),
                            Convert.ToInt32(item.Trf_2N),
                            Convert.ToInt32(item.Trf_1N),
                            Convert.ToInt32(item.Trf_20C),
                            Convert.ToInt32(item.Trf_10C),
                            Convert.ToInt32(item.Trf_5C),
                            Convert.ToInt32(item.Trf_2C),
                            Convert.ToInt32(item.Trf_1C)
                        );
                    }
                }

                DataTable ConversionUdt = new DataTable();
                ConversionUdt.Columns.Add("conversionid", typeof(long));
                ConversionUdt.Columns.Add("burialvaultid_OUT", typeof(long));
                ConversionUdt.Columns.Add("vaultdate", typeof(DateTime));
                ConversionUdt.Columns.Add("Remarks",typeof(string));
                ConversionUdt.Columns.Add("conversionIN_500N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_200N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_100N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_50N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_20N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_10N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_5N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_2N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_1N", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_20C", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_10C", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_5C", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_2C", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_1C", typeof(int));
                ConversionUdt.Columns.Add("conversionIN_01C", typeof(int));

                foreach (var item in ConversionData)
                {
                    if (item != null)
                    {
                        ConversionUdt.Rows.Add(
                        Convert.ToInt64(item.ConversionId ?? 0),
                        Convert.ToInt64(item.BurialVaultIdOut ?? 0),
                        Convert.ToDateTime(item.vaultdate),
                        Convert.ToString(item.Remarks),
                        Convert.ToInt32(item.ConversionIN_500N ?? 0),
                        Convert.ToInt32(item.ConversionIN_200N ?? 0),
                        Convert.ToInt32(item.ConversionIN_100N ?? 0),
                        Convert.ToInt32(item.ConversionIN_50N ?? 0),
                        Convert.ToInt32(item.ConversionIN_20N ?? 0),
                        Convert.ToInt32(item.ConversionIN_10N ?? 0),
                        Convert.ToInt32(item.ConversionIN_5N ?? 0),
                        Convert.ToInt32(item.ConversionIN_2N ?? 0),
                        Convert.ToInt32(item.ConversionIN_1N ?? 0),
                        Convert.ToInt32(item.ConversionIN_20C ?? 0),
                        Convert.ToInt32(item.ConversionIN_10C ?? 0),
                        Convert.ToInt32(item.ConversionIN_5C ?? 0),
                        Convert.ToInt32(item.ConversionIN_2C ?? 0),
                        Convert.ToInt32(item.ConversionIN_1C ?? 0)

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
                    using (SqlCommand cmd = new SqlCommand("uspInsertUpdateBurialBranchVaultEntries_Burial", conn)) 
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@burialvaultid_edit", burialvaultid_last);
                        cmd.Parameters.AddWithValue("@burialvaultid_last", burialvaultid_last);
                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@vaultdate", vaultdate);


                        if (VaultData != null)
                        {

                            cmd.Parameters.AddWithValue("@opbal_500N", VaultData.branch_OpBal_500N);
                            cmd.Parameters.AddWithValue("@opbal_200N", VaultData.branch_OpBal_200N);
                            cmd.Parameters.AddWithValue("@opbal_100N", VaultData.branch_OpBal_100N);
                            cmd.Parameters.AddWithValue("@opbal_50N", VaultData. branch_OpBal_50N);
                            cmd.Parameters.AddWithValue("@opbal_20N", VaultData .branch_OpBal_20N);
                            cmd.Parameters.AddWithValue("@opbal_10N", VaultData. branch_OpBal_10N);
                            cmd.Parameters.AddWithValue("@opbal_5N", VaultData.  branch_OpBal_5N);
                            cmd.Parameters.AddWithValue("@opbal_2N", VaultData.  branch_OpBal_2N);
                            cmd.Parameters.AddWithValue("@opbal_1N", VaultData.  branch_OpBal_1N);
                            cmd.Parameters.AddWithValue("@opbal_20C", VaultData. branch_OpBal_20C);
                            cmd.Parameters.AddWithValue("@opbal_10C", VaultData. branch_OpBal_10C);
                            cmd.Parameters.AddWithValue("@opbal_5C", VaultData.  branch_OpBal_5C);
                            cmd.Parameters.AddWithValue("@opbal_2C", VaultData.  branch_OpBal_2C);
                            cmd.Parameters.AddWithValue("@opbal_1C", VaultData.branch_OpBal_1C);
                            cmd.Parameters.AddWithValue("@opbal_01C", VaultData.branch_OpBal_01C);

                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_500N", VaultData.cashReceivedFromBurialCustomerVault_500N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_200N", VaultData.cashReceivedFromBurialCustomerVault_200N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_100N", VaultData.cashReceivedFromBurialCustomerVault_100N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_50N", VaultData. cashReceivedFromBurialCustomerVault_50N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_20N", VaultData. cashReceivedFromBurialCustomerVault_20N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_10N", VaultData. cashReceivedFromBurialCustomerVault_10N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_5N", VaultData.  cashReceivedFromBurialCustomerVault_5N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_2N", VaultData.  cashReceivedFromBurialCustomerVault_2N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_1N", VaultData.  cashReceivedFromBurialCustomerVault_1N);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_20C", VaultData. cashReceivedFromBurialCustomerVault_20C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_10C", VaultData. cashReceivedFromBurialCustomerVault_10C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_5C", VaultData.  cashReceivedFromBurialCustomerVault_5C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_2C", VaultData.  cashReceivedFromBurialCustomerVault_2C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_1C", VaultData.cashReceivedFromBurialCustomerVault_1C);
                            cmd.Parameters.AddWithValue("@cashReceivedFromBurialCustomerVault_01C", VaultData.cashReceivedFromBurialCustomerVault_01C);

                            cmd.Parameters.AddWithValue("@deposit_500N", VaultData.Deposit_500N);
                            cmd.Parameters.AddWithValue("@deposit_200N", VaultData.Deposit_200N);
                            cmd.Parameters.AddWithValue("@deposit_100N", VaultData.Deposit_100N);
                            cmd.Parameters.AddWithValue("@deposit_50N", VaultData.Deposit_50N);
                            cmd.Parameters.AddWithValue("@deposit_20N", VaultData.Deposit_20N);
                            cmd.Parameters.AddWithValue("@deposit_10N", VaultData.Deposit_10N);
                            cmd.Parameters.AddWithValue("@deposit_5N", VaultData.Deposit_5N);
                            cmd.Parameters.AddWithValue("@deposit_2N", VaultData.Deposit_2N);
                            cmd.Parameters.AddWithValue("@deposit_1N", VaultData.Deposit_1N);
                            cmd.Parameters.AddWithValue("@deposit_20C", VaultData.Deposit_20C);
                            cmd.Parameters.AddWithValue("@deposit_10C", VaultData.Deposit_10C);
                            cmd.Parameters.AddWithValue("@deposit_5C", VaultData.Deposit_5C);
                            cmd.Parameters.AddWithValue("@deposit_2C", VaultData.Deposit_2C);
                            cmd.Parameters.AddWithValue("@deposit_1C", VaultData.Deposit_1C);
                            cmd.Parameters.AddWithValue("@deposit_01C", VaultData.Deposit_01C);

                            cmd.Parameters.AddWithValue("@transfertobranch_500N", VaultData.branch_TransferToBranch_500N);
                            cmd.Parameters.AddWithValue("@transfertobranch_200N", VaultData.branch_TransferToBranch_200N);
                            cmd.Parameters.AddWithValue("@transfertobranch_100N", VaultData.branch_TransferToBranch_100N);
                            cmd.Parameters.AddWithValue("@transfertobranch_50N", VaultData. branch_TransferToBranch_50N);
                            cmd.Parameters.AddWithValue("@transfertobranch_20N", VaultData. branch_TransferToBranch_20N);
                            cmd.Parameters.AddWithValue("@transfertobranch_10N", VaultData. branch_TransferToBranch_10N);
                            cmd.Parameters.AddWithValue("@transfertobranch_5N", VaultData.  branch_TransferToBranch_5N);
                            cmd.Parameters.AddWithValue("@transfertobranch_2N", VaultData.  branch_TransferToBranch_2N);
                            cmd.Parameters.AddWithValue("@transfertobranch_1N", VaultData.  branch_TransferToBranch_1N);
                            cmd.Parameters.AddWithValue("@transfertobranch_20C", VaultData. branch_TransferToBranch_20C);
                            cmd.Parameters.AddWithValue("@transfertobranch_10C", VaultData. branch_TransferToBranch_10C);
                            cmd.Parameters.AddWithValue("@transfertobranch_5C", VaultData.  branch_TransferToBranch_5C);
                            cmd.Parameters.AddWithValue("@transfertobranch_2C", VaultData.  branch_TransferToBranch_2C);
                            cmd.Parameters.AddWithValue("@transfertobranch_1C", VaultData.branch_TransferToBranch_1C);
                            cmd.Parameters.AddWithValue("@transfertobranch_01C", VaultData.branch_TransferToBranch_01C);

                            cmd.Parameters.AddWithValue("@receivedfrombranch_500N", VaultData.ReceivedFromBranch_500N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_200N", VaultData.ReceivedFromBranch_200N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_100N", VaultData.ReceivedFromBranch_100N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_50N", VaultData.ReceivedFromBranch_50N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_20N", VaultData.ReceivedFromBranch_20N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_10N", VaultData.ReceivedFromBranch_10N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_5N", VaultData.ReceivedFromBranch_5N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_2N", VaultData.ReceivedFromBranch_2N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_1N", VaultData.ReceivedFromBranch_1N);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_20C", VaultData.ReceivedFromBranch_20C);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_10C", VaultData.ReceivedFromBranch_10C);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_5C", VaultData.ReceivedFromBranch_5C);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_2C", VaultData.ReceivedFromBranch_2C);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_1C", VaultData.ReceivedFromBranch_1C);
                            cmd.Parameters.AddWithValue("@receivedfrombranch_01C", VaultData.ReceivedFromBranch_01C);

                            cmd.Parameters.AddWithValue("@conversionOut_500N", VaultData.ConversionOut_500N);
                            cmd.Parameters.AddWithValue("@conversionOut_200N", VaultData.ConversionOut_200N);
                            cmd.Parameters.AddWithValue("@conversionOut_100N", VaultData.ConversionOut_100N);
                            cmd.Parameters.AddWithValue("@conversionOut_50N", VaultData.ConversionOut_50N);
                            cmd.Parameters.AddWithValue("@conversionOut_20N", VaultData.ConversionOut_20N);
                            cmd.Parameters.AddWithValue("@conversionOut_10N", VaultData.ConversionOut_10N);
                            cmd.Parameters.AddWithValue("@conversionOut_5N", VaultData.ConversionOut_5N);
                            cmd.Parameters.AddWithValue("@conversionOut_2N", VaultData.ConversionOut_2N);
                            cmd.Parameters.AddWithValue("@conversionOut_1N", VaultData.ConversionOut_1N);
                            cmd.Parameters.AddWithValue("@conversionOut_20C", VaultData.ConversionOut_20C);
                            cmd.Parameters.AddWithValue("@conversionOut_10C", VaultData.ConversionOut_10C);
                            cmd.Parameters.AddWithValue("@conversionOut_5C", VaultData.ConversionOut_5C);
                            cmd.Parameters.AddWithValue("@conversionOut_2C", VaultData.ConversionOut_2C);
                            cmd.Parameters.AddWithValue("@conversionOut_1C", VaultData.ConversionOut_1C);
                            cmd.Parameters.AddWithValue("@conversionOut_01C", VaultData.ConversionOut_01C);

                            cmd.Parameters.AddWithValue("@conversionIn_500N", VaultData.ConversionIn_500N);
                            cmd.Parameters.AddWithValue("@conversionIn_200N", VaultData.ConversionIn_200N);
                            cmd.Parameters.AddWithValue("@conversionIn_100N", VaultData.ConversionIn_100N);
                            cmd.Parameters.AddWithValue("@conversionIn_50N", VaultData.ConversionIn_50N);
                            cmd.Parameters.AddWithValue("@conversionIn_20N", VaultData.ConversionIn_20N);
                            cmd.Parameters.AddWithValue("@conversionIn_10N", VaultData.ConversionIn_10N);
                            cmd.Parameters.AddWithValue("@conversionIn_5N", VaultData.ConversionIn_5N);
                            cmd.Parameters.AddWithValue("@conversionIn_2N", VaultData.ConversionIn_2N);
                            cmd.Parameters.AddWithValue("@conversionIn_1N", VaultData.ConversionIn_1N);
                            cmd.Parameters.AddWithValue("@conversionIn_20C", VaultData.ConversionIn_20C);
                            cmd.Parameters.AddWithValue("@conversionIn_10C", VaultData.ConversionIn_10C);
                            cmd.Parameters.AddWithValue("@conversionIn_5C", VaultData.ConversionIn_5C);
                            cmd.Parameters.AddWithValue("@conversionIn_2C", VaultData.ConversionIn_2C);
                            cmd.Parameters.AddWithValue("@conversionIn_1C", VaultData.ConversionIn_1C);
                            cmd.Parameters.AddWithValue("@conversionIn_01C", VaultData.ConversionIn_01C);

                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_500N", VaultData.ClosingBalTrfInTransit_500N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_200N", VaultData.ClosingBalTrfInTransit_200N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_100N", VaultData.ClosingBalTrfInTransit_100N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_50N", VaultData.ClosingBalTrfInTransit_50N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_20N", VaultData.ClosingBalTrfInTransit_20N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_10N", VaultData.ClosingBalTrfInTransit_10N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_5N", VaultData.ClosingBalTrfInTransit_5N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_2N", VaultData.ClosingBalTrfInTransit_2N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_1N", VaultData.ClosingBalTrfInTransit_1N);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_20C", VaultData.ClosingBalTrfInTransit_20C);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_10C", VaultData.ClosingBalTrfInTransit_10C);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_5C", VaultData.ClosingBalTrfInTransit_5C);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_2C", VaultData.ClosingBalTrfInTransit_2C);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_1C", VaultData.ClosingBalTrfInTransit_1C);
                            cmd.Parameters.AddWithValue("@closingBalTrfInTransit_01C", VaultData.ClosingBalTrfInTransit_01C);

                            cmd.Parameters.AddWithValue("@Overagereturn_500N", VaultData.Overagereturn_500N);
                            cmd.Parameters.AddWithValue("@Overagereturn_200N", VaultData.Overagereturn_200N);
                            cmd.Parameters.AddWithValue("@Overagereturn_100N", VaultData.Overagereturn_100N);
                            cmd.Parameters.AddWithValue("@Overagereturn_50N", VaultData.Overagereturn_50N);
                            cmd.Parameters.AddWithValue("@Overagereturn_20N", VaultData.Overagereturn_20N);
                            cmd.Parameters.AddWithValue("@Overagereturn_10N", VaultData.Overagereturn_10N);
                            cmd.Parameters.AddWithValue("@Overagereturn_5N", VaultData.Overagereturn_5N);
                            cmd.Parameters.AddWithValue("@Overagereturn_2N", VaultData.Overagereturn_2N);
                            cmd.Parameters.AddWithValue("@Overagereturn_1N", VaultData.Overagereturn_1N);
                            cmd.Parameters.AddWithValue("@Overagereturn_20C", VaultData.Overagereturn_20C);
                            cmd.Parameters.AddWithValue("@Overagereturn_10C", VaultData.Overagereturn_10C);
                            cmd.Parameters.AddWithValue("@Overagereturn_5C", VaultData.Overagereturn_5C);
                            cmd.Parameters.AddWithValue("@Overagereturn_2C", VaultData.Overagereturn_2C);
                            cmd.Parameters.AddWithValue("@Overagereturn_1C", VaultData.Overagereturn_1C);
                            cmd.Parameters.AddWithValue("@Overagereturn_01C", VaultData.Overagereturn_01C);

                            cmd.Parameters.AddWithValue("@clbal_500N", VaultData.branch_ClBal_500N);
                            cmd.Parameters.AddWithValue("@clbal_200N", VaultData.branch_ClBal_200N);
                            cmd.Parameters.AddWithValue("@clbal_100N", VaultData.branch_ClBal_100N);
                            cmd.Parameters.AddWithValue("@clbal_50N", VaultData.branch_ClBal_50N);
                            cmd.Parameters.AddWithValue("@clbal_20N", VaultData.branch_ClBal_20N);
                            cmd.Parameters.AddWithValue("@clbal_10N", VaultData.branch_ClBal_10N);
                            cmd.Parameters.AddWithValue("@clbal_5N", VaultData.branch_ClBal_5N);
                            cmd.Parameters.AddWithValue("@clbal_2N", VaultData.branch_ClBal_2N);
                            cmd.Parameters.AddWithValue("@clbal_1N", VaultData.branch_ClBal_1N);
                            cmd.Parameters.AddWithValue("@clbal_20C", VaultData.branch_ClBal_20C);
                            cmd.Parameters.AddWithValue("@clbal_10C", VaultData.branch_ClBal_10C);
                            cmd.Parameters.AddWithValue("@clbal_5C", VaultData.branch_ClBal_5C);
                            cmd.Parameters.AddWithValue("@clbal_2C", VaultData.branch_ClBal_2C);
                            cmd.Parameters.AddWithValue("@clbal_1C", VaultData.branch_ClBal_1C);
                            cmd.Parameters.AddWithValue("@clbal_01C", VaultData.branch_ClBal_01C);

                        }


                        cmd.Parameters.AddWithValue("@OveragereturnRemarks", OveragereturnRemarks);
                        cmd.Parameters.AddWithValue("@BranchentryRemarks", BranchentryRemarks);
                        cmd.Parameters.AddWithValue("@addedby", Username);
                        cmd.Parameters.AddWithValue("@approvedby", Username);
                       


                        SqlParameter param = cmd.Parameters.AddWithValue("@udtVaultTransfer_Burial", TransferUdt);
                        param.SqlDbType = SqlDbType.Structured;

                        SqlParameter param2 = cmd.Parameters.AddWithValue("@udtBurialVaultConversionIN_BURIAL", ConversionUdt);
                        param2.SqlDbType = SqlDbType.Structured;

                        SqlParameter param3 = cmd.Parameters.AddWithValue("@OverageReturnPhotoBurialUDT", OverageFileUDT);
                        param3.SqlDbType = SqlDbType.Structured;


                        cmd.Parameters.AddWithValue("@burialvaulttransferids", burialvaulttransferids);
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

                        return Json(new { success = retStatus == "Success", message = retMessage, burialvaultid = burialVaultId }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult BranchEntryMainListing(int branchid, string Fromdate, string Todate)
        {
            try
            {
                List<Vaultentry> BranchList = new List<Vaultentry>();
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetBurialBranchVaultEntryMainListing_BURIAL", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        string Username = SessionParam.UserID;

                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@fromdate", Fromdate);
                        cmd.Parameters.AddWithValue("@todate", Todate);
                        cmd.Parameters.AddWithValue("@userid", Username);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BranchList.Add(new Vaultentry
                                {
                                    burialvaultid = Convert.ToInt32(reader["burialvaultid"]),
                                    branchid = Convert.ToInt32(reader["branchid"]),
                                    branchname = reader["branchname"].ToString(),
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

                return Json(new { success = true, data = BranchList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult ViewBurialBranchDetail(int branchId,string vaultDate, int burialvaultid)
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspBurialBranchVaultDetailForEdit_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@burialvaultid", burialvaultid);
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
                                vaultdate = reader["vaultdate"],
                                BranchentryRemarks = reader["BranchentryRemarks"],
                                OveragereturnRemarks = reader["OveragereturnRemarks"],

                                branch_OpBal_500N = reader["opbal_500N"],
                                branch_OpBal_200N = reader["opbal_200N"],
                                branch_OpBal_100N = reader["opbal_100N"],
                                branch_OpBal_50N = reader["opbal_50N"],
                                branch_OpBal_20N = reader["opbal_20N"],
                                branch_OpBal_10N = reader["opbal_10N"],
                                branch_OpBal_5N = reader["opbal_5N"],
                                branch_OpBal_2N = reader["opbal_2N"],
                                branch_OpBal_1N = reader["opbal_1N"],
                                branch_OpBal_20C = reader["opbal_20C"],
                                branch_OpBal_10C = reader["opbal_10C"],
                                branch_OpBal_5C = reader["opbal_5C"],
                                branch_OpBal_2C = reader["opbal_2C"],
                                branch_OpBal_1C = reader["opbal_1C"],
                                branch_OpBal_01C = reader["opbal_01C"],
                                branch_OpBal_Total = reader["opbal_total"],

                                cashReceivedFromBurialCustomerVault_500N = reader["cashReceivedFromBurialCustomerVault_500N"],
                                cashReceivedFromBurialCustomerVault_200N = reader["cashReceivedFromBurialCustomerVault_200N"],
                                cashReceivedFromBurialCustomerVault_100N = reader["cashReceivedFromBurialCustomerVault_100N"],
                                cashReceivedFromBurialCustomerVault_50N = reader["cashReceivedFromBurialCustomerVault_50N"],
                                cashReceivedFromBurialCustomerVault_20N = reader["cashReceivedFromBurialCustomerVault_20N"],
                                cashReceivedFromBurialCustomerVault_10N = reader["cashReceivedFromBurialCustomerVault_10N"],
                                cashReceivedFromBurialCustomerVault_5N = reader["cashReceivedFromBurialCustomerVault_5N"],
                                cashReceivedFromBurialCustomerVault_2N = reader["cashReceivedFromBurialCustomerVault_2N"],
                                cashReceivedFromBurialCustomerVault_1N = reader["cashReceivedFromBurialCustomerVault_1N"],
                                cashReceivedFromBurialCustomerVault_20C = reader["cashReceivedFromBurialCustomerVault_20C"],
                                cashReceivedFromBurialCustomerVault_10C = reader["cashReceivedFromBurialCustomerVault_10C"],
                                cashReceivedFromBurialCustomerVault_5C = reader["cashReceivedFromBurialCustomerVault_5C"],
                                cashReceivedFromBurialCustomerVault_2C = reader["cashReceivedFromBurialCustomerVault_2C"],
                                cashReceivedFromBurialCustomerVault_1C = reader["cashReceivedFromBurialCustomerVault_1C"],
                                cashReceivedFromBurialCustomerVault_01C = reader["cashReceivedFromBurialCustomerVault_01C"],
                                cashReceivedFromBurialCustomerVault_Total = reader["cashReceivedFromBurialCustomerVault_Total"],

                                Deposit_500N = reader["deposit_500N"],
                                Deposit_200N = reader["deposit_200N"],
                                Deposit_100N = reader["deposit_100N"],
                                Deposit_50N = reader["deposit_50N"],
                                Deposit_20N = reader["deposit_20N"],
                                Deposit_10N = reader["deposit_10N"],
                                Deposit_5N = reader["deposit_5N"],
                                Deposit_2N = reader["deposit_2N"],
                                Deposit_1N = reader["deposit_1N"],
                                Deposit_20C = reader["deposit_20C"],
                                Deposit_10C = reader["deposit_10C"],
                                Deposit_5C = reader["deposit_5C"],
                                Deposit_2C = reader["deposit_2C"],
                                Deposit_1C = reader["deposit_1C"],
                                Deposit_01C = reader["deposit_01C"],
                                Deposit_Total = reader["deposit_Total"],

                                branch_TransferToBranch_500N = reader["transfertobranch_500N"],
                                branch_TransferToBranch_200N = reader["transfertobranch_200N"],
                                branch_TransferToBranch_100N = reader["transfertobranch_100N"],
                                branch_TransferToBranch_50N = reader["transfertobranch_50N"],
                                branch_TransferToBranch_20N = reader["transfertobranch_20N"],
                                branch_TransferToBranch_10N = reader["transfertobranch_10N"],
                                branch_TransferToBranch_5N = reader["transfertobranch_5N"],
                                branch_TransferToBranch_2N = reader["transfertobranch_2N"],
                                branch_TransferToBranch_1N = reader["transfertobranch_1N"],
                                branch_TransferToBranch_20C = reader["transfertobranch_20C"],
                                branch_TransferToBranch_10C = reader["transfertobranch_10C"],
                                branch_TransferToBranch_5C = reader["transfertobranch_5C"],
                                branch_TransferToBranch_2C = reader["transfertobranch_2C"],
                                branch_TransferToBranch_1C = reader["transfertobranch_1C"],
                                branch_TransferToBranch_Total = reader["transfertobranch_Total"],

                                ReceivedFromBranch_500N = reader["receivedfrombranch_500N"],
                                ReceivedFromBranch_200N = reader["receivedfrombranch_200N"],
                                ReceivedFromBranch_100N = reader["receivedfrombranch_100N"],
                                ReceivedFromBranch_50N = reader["receivedfrombranch_50N"],
                                ReceivedFromBranch_20N = reader["receivedfrombranch_20N"],
                                ReceivedFromBranch_10N = reader["receivedfrombranch_10N"],
                                ReceivedFromBranch_5N = reader["receivedfrombranch_5N"],
                                ReceivedFromBranch_2N = reader["receivedfrombranch_2N"],
                                ReceivedFromBranch_1N = reader["receivedfrombranch_1N"],
                                ReceivedFromBranch_20C = reader["receivedfrombranch_20C"],
                                ReceivedFromBranch_10C = reader["receivedfrombranch_10C"],
                                ReceivedFromBranch_5C = reader["receivedfrombranch_5C"],
                                ReceivedFromBranch_2C = reader["receivedfrombranch_2C"],
                                ReceivedFromBranch_1C = reader["receivedfrombranch_1C"],
                                ReceivedFromBranch_Total = reader["receivedfrombranch_Total"],

                                ConversionOut_500N = reader["conversionOut_500N"],
                                ConversionOut_200N = reader["conversionOut_200N"],
                                ConversionOut_100N = reader["conversionOut_100N"],
                                ConversionOut_50N = reader["conversionOut_50N"],
                                ConversionOut_20N = reader["conversionOut_20N"],
                                ConversionOut_10N = reader["conversionOut_10N"],
                                ConversionOut_5N = reader["conversionOut_5N"],
                                ConversionOut_2N = reader["conversionOut_2N"],
                                ConversionOut_1N = reader["conversionOut_1N"],
                                ConversionOut_20C = reader["conversionOut_20C"],
                                ConversionOut_10C = reader["conversionOut_10C"],
                                ConversionOut_5C = reader["conversionOut_5C"],
                                ConversionOut_2C = reader["conversionOut_2C"],
                                ConversionOut_1C = reader["conversionOut_1C"],
                                ConversionOut_01C = reader["conversionOut_01C"],
                                ConversionOut_Total = reader["conversionOut_Total"]
,
                                ConversionIn_500N = reader["conversionIn_500N"],
                                ConversionIn_200N = reader["conversionIn_200N"],
                                ConversionIn_100N = reader["conversionIn_100N"],
                                ConversionIn_50N = reader["conversionIn_50N"],
                                ConversionIn_20N = reader["conversionIn_20N"],
                                ConversionIn_10N = reader["conversionIn_10N"],
                                ConversionIn_5N = reader["conversionIn_5N"],
                                ConversionIn_2N = reader["conversionIn_2N"],
                                ConversionIn_1N = reader["conversionIn_1N"],
                                ConversionIn_20C = reader["conversionIn_20C"],
                                ConversionIn_10C = reader["conversionIn_10C"],
                                ConversionIn_5C = reader["conversionIn_5C"],
                                ConversionIn_2C = reader["conversionIn_2C"],
                                ConversionIn_1C = reader["conversionIn_1C"],
                                ConversionIn_01C = reader["conversionIn_01C"],
                                ConversionIn_Total = reader["conversionIn_Total"],

                                ClosingBalTrfInTransit_500N = reader["closingBalTrfInTransit_500N"],
                                ClosingBalTrfInTransit_200N = reader["closingBalTrfInTransit_200N"],
                                ClosingBalTrfInTransit_100N = reader["closingBalTrfInTransit_100N"],
                                ClosingBalTrfInTransit_50N = reader["closingBalTrfInTransit_50N"],
                                ClosingBalTrfInTransit_20N = reader["closingBalTrfInTransit_20N"],
                                ClosingBalTrfInTransit_10N = reader["closingBalTrfInTransit_10N"],
                                ClosingBalTrfInTransit_5N = reader["closingBalTrfInTransit_5N"],
                                ClosingBalTrfInTransit_2N = reader["closingBalTrfInTransit_2N"],
                                ClosingBalTrfInTransit_1N = reader["closingBalTrfInTransit_1N"],
                                ClosingBalTrfInTransit_20C = reader["closingBalTrfInTransit_20C"],
                                ClosingBalTrfInTransit_10C = reader["closingBalTrfInTransit_10C"],
                                ClosingBalTrfInTransit_5C = reader["closingBalTrfInTransit_5C"],
                                ClosingBalTrfInTransit_2C = reader["closingBalTrfInTransit_2C"],
                                ClosingBalTrfInTransit_1C = reader["closingBalTrfInTransit_1C"],
                                ClosingBalTrfInTransit_01C = reader["closingBalTrfInTransit_01C"],
                                ClosingBalTrfInTransit_Total = reader["closingBalTrfInTransit_Total"],

                                Overagereturn_500N = reader["Overagereturn_500N"],
                                Overagereturn_200N = reader["Overagereturn_200N"],
                                Overagereturn_100N = reader["Overagereturn_100N"],
                                Overagereturn_50N = reader["Overagereturn_50N"],
                                Overagereturn_20N = reader["Overagereturn_20N"],
                                Overagereturn_10N = reader["Overagereturn_10N"],
                                Overagereturn_5N = reader["Overagereturn_5N"],
                                Overagereturn_2N = reader["Overagereturn_2N"],
                                Overagereturn_1N = reader["Overagereturn_1N"],
                                Overagereturn_20C = reader["Overagereturn_20C"],
                                Overagereturn_10C = reader["Overagereturn_10C"],
                                Overagereturn_5C = reader["Overagereturn_5C"],
                                Overagereturn_2C = reader["Overagereturn_2C"],
                                Overagereturn_1C = reader["Overagereturn_1C"],
                                Overagereturn_Total = reader["Overagereturn_Total"],

                                branch_ClBal_500N = reader["clbal_500N"],
                                branch_ClBal_200N = reader["clbal_200N"],
                                branch_ClBal_100N = reader["clbal_100N"],
                                branch_ClBal_50N = reader["clbal_50N"],
                                branch_ClBal_20N = reader["clbal_20N"],
                                branch_ClBal_10N = reader["clbal_10N"],
                                branch_ClBal_5N = reader["clbal_5N"],
                                branch_ClBal_2N = reader["clbal_2N"],
                                branch_ClBal_1N = reader["clbal_1N"],
                                branch_ClBal_20C = reader["clbal_20C"],
                                branch_ClBal_10C = reader["clbal_10C"],
                                branch_ClBal_5C = reader["clbal_5C"],
                                branch_ClBal_2C = reader["clbal_2C"],
                                branch_ClBal_1C = reader["clbal_1C"],
                                branch_ClBal_01C = reader["clbal_01C"],
                                branch_ClBal_Total = reader["clbal_Total"],

                                branch_ClBalamt_500N = reader["clbalamt_500N"],
                                branch_ClBalamt_200N = reader["clbalamt_200N"],
                                branch_ClBalamt_100N = reader["clbalamt_100N"],
                                branch_ClBalamt_50N = reader["clbalamt_50N"],
                                branch_ClBalamt_20N = reader["clbalamt_20N"],
                                branch_ClBalamt_10N = reader["clbalamt_10N"],
                                branch_ClBalamt_5N = reader["clbalamt_5N"],
                                branch_ClBalamt_2N = reader["clbalamt_2N"],
                                branch_ClBalamt_1N = reader["clbalamt_1N"],
                                branch_ClBalamt_20C = reader["clbalamt_20C"],
                                branch_ClBalamt_10C = reader["clbalamt_10C"],
                                branch_ClBalamt_5C = reader["clbalamt_5C"],
                                branch_ClBalamt_2C = reader["clbalamt_2C"],
                                branch_ClBalamt_1C = reader["clbalamt_1C"],
                                branch_ClBalamt_01C = reader["clbalamt_01C"],
                                branch_ClBalamt_Total = reader["clbalamt_Total"],
                                Remarks = reader["remarks"]//added by priyanka om 09/10/2026



                            });
                        }



                        conn.Close();

                        return Json(new { Griddata = Griddata }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetOverageReturnPhotos(int burialvaultid)
        {
            List<OveragePhotoModel> photos = new List<OveragePhotoModel>();

            string connStr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UspGetOveragereturnphoto_Burial", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@burialvaultid", burialvaultid);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        photos.Add(new OveragePhotoModel
                        {
                            Filename = reader["filename"].ToString(),
                            Filepath = reader["filepath"].ToString()
                        });
                    }
                }
            }

            return Json(photos, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteOverageFile(string filename)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filename))
                    return Json(new { success = false, message = "Invalid filename." });

               
                string rootPath = ConfigurationManager.AppSettings["FilePath"]; 
                string fullPath = Directory.GetFiles(rootPath, filename, SearchOption.AllDirectories)
                                           .FirstOrDefault();

                if (!string.IsNullOrEmpty(fullPath) && System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }

                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("UspDeleteOveragereturnPhoto_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@filename", filename);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }


                return Json(new { success = true, message = "File deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error deleting file: " + ex.Message });
            }
        }

        public ActionResult UploadOverageFiles(DateTime runDate)
        {
            try
            {
                var files = Request.Files;

                if (files == null || files.Count == 0)
                    return Json(new { success = false, message = "No files were received." });

                string Username = SessionParam.UserID;
                string rootPath = ConfigurationManager.AppSettings["FilePath"];
                string dateFolder = runDate.ToString("dd-MM-yyyy");
                string fullPath = Path.Combine(rootPath, dateFolder);

                if (!Directory.Exists(fullPath))
                    Directory.CreateDirectory(fullPath);

                var uploadedFiles = new List<object>();

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file != null && file.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(file.FileName);
                        string savedPath = Path.Combine(fullPath, fileName);
                        file.SaveAs(savedPath);

                        uploadedFiles.Add(new
                        {
                            FileName = fileName,
                            FilePath = savedPath
                        });

                    }
                }

                return Json(new { success = true, message = "Files uploaded successfully.", uploadedFiles = uploadedFiles });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Server Error: " + ex.Message });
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

        public ActionResult GetBranchReports(string branches, string fromDate, string toDate)
        {

            string branchIds = string.IsNullOrEmpty(branches) || branches == "0" ? null : branches;
            string inventoryFrom = null;
            string inventoryTo = null;
            string Username = SessionParam.UserID;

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
                reportPath = "BranchSamedayReport_Burial";
            }
            else
            {
                reportPath = "BranchMultipleReport_Burial";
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


            ReportParameter[] Param = new ReportParameter[3];
            Param[0] = new ReportParameter("branchid", branchIds);
            Param[1] = new ReportParameter("Fromdate", inventoryFrom);
            Param[2] = new ReportParameter("Todate", inventoryTo);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();


            ViewBag.ReportViewer = rptViewer;
            return PartialView("_GetBranchReports");
        }


    }
}