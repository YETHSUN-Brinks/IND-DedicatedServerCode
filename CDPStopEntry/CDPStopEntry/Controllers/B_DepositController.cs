using CDPStopEntry.CDP_DAL;
using CDPStopEntry.Content.Authorization;
using CDPStopEntry.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.VariantTypes;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;




namespace CDPStopEntry.Controllers
{


    public class B_DepositController : Controller
    {

        [CustomAuthorizationAttribute]
        public ActionResult Index()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
        }

        [CustomAuthorizationAttribute]
        public ActionResult Reports()
        {
            ViewBag.username = SessionParam.User_Name;
            return View();
        }

        [CustomAuthorizationAttribute]
        public ActionResult AddDepositEntry()
        {
            ViewBag.username = SessionParam.User_Name;
            if (Request.IsAjaxRequest())
            {
                return PartialView("AddDepositEntry");
            }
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

        public JsonResult DDLBank()
        {
            List<object> bankData = new List<object>();

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_GetBank_DEP_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var bank = new
                                {
                                    BankName = reader["bankname"].ToString(),
                                    BurialBankId = reader["burialbankid"].ToString()
                                };

                                bankData.Add(bank);
                            }
                        }
                    }
                }

                return Json(new { success = true, data = bankData }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DDLAccNo(int bankId)
        {
            List<object> accounts = new List<object>();

            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("usp_GetAccNo_DEP_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Bankid", bankId);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                accounts.Add(new
                                {
                                    burialaccountid = reader["burialaccountid"].ToString(),
                                    accountnumber = reader["accountnumber"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = accounts }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult Gettodaydepositentry()
        {
            try
            {
                List<DepositEntry> todaydepositlist = new List<DepositEntry>();
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGettodaydepositListing_DEP_BURIAL", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;


                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                todaydepositlist.Add(new DepositEntry
                                {
                                    depositheaderid = reader["depositheaderid"].ToString(),
                                    branchname = reader["branchname"].ToString(),
                                    bankname = reader["bankname"].ToString(),
                                    accountnumber = reader["accountnumber"].ToString(),
                                    depslipno = reader["depslipno"].ToString(),
                                    depositamount = Convert.ToDecimal(reader["depositamount"]),
                                    depositdate = reader["depositdate"] != DBNull.Value ? Convert.ToDateTime(reader["depositdate"]).ToString("dd-MM-yyyy") : string.Empty,
                                    statusname = reader["statusname"].ToString(),
                                    statusid = reader["statusid"] != DBNull.Value ? Convert.ToInt32(reader["statusid"]) : 0,

                                });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = todaydepositlist }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DepositEntryMailListing(int branchid, string depositfromDate, string deposittoDate, int bankid, int statusid)
        {
            try
            {
                List<DepositEntry> depositList = new List<DepositEntry>();
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetDepositEntryMailListing_DEP_BURIAL", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@branchid", branchid);
                        cmd.Parameters.AddWithValue("@fromdate", depositfromDate);
                        cmd.Parameters.AddWithValue("@todate", deposittoDate);
                        cmd.Parameters.AddWithValue("@bankid", bankid);
                        cmd.Parameters.AddWithValue("@userid", userId);
                        cmd.Parameters.AddWithValue("@statusid", statusid);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                depositList.Add(new DepositEntry
                                {
                                    depositheaderid = reader["depositheaderid"].ToString(),
                                    branchname = reader["branchname"].ToString(),
                                    bankname = reader["bankname"].ToString(),
                                    accountnumber = reader["accountnumber"].ToString(),
                                    depslipno = reader["depslipno"].ToString(),
                                    depositamount = Convert.ToDecimal(reader["depositamount"]),
                                    depositdate = reader["depositdate"] != DBNull.Value ? Convert.ToDateTime(reader["depositdate"]).ToString("dd-MM-yyyy") : string.Empty,
                                    statusname = reader["statusname"].ToString(),
                                    statusid = reader["statusid"] != DBNull.Value ? Convert.ToInt32(reader["statusid"]) : 0,
                                    filePath = reader["filePath"].ToString(),

                                });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = depositList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult EditDepositEntryMailListing(int depositHeaderId)
        {
            try
            {
                List<DepositEntry> depositList = new List<DepositEntry>();
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("uspGetDepositEntryDeatilForEdit_DEP_BURIAL", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@depositheaderid", depositHeaderId);

                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                depositList.Add(new DepositEntry
                                {
                                    depositheaderid = reader["depositheaderid"].ToString(),
                                    depositdetailid = reader["depositdetailid"].ToString(),
                                    branchid = Convert.ToInt32(reader["branchid"]),
                                    bankid = Convert.ToInt32(reader["bankid"]),
                                    accountid = Convert.ToInt32(reader["accountid"]),
                                    depositamount = Convert.ToDecimal(reader["depositamount"]),
                                    depositdate = reader["depositdate"] != DBNull.Value ? Convert.ToDateTime(reader["depositdate"]).ToString("dd-MM-yyyy") : string.Empty,
                                    depslipno = reader["depslipno"].ToString(),
                                    remarks = reader["remarks"].ToString(),
                                    statusid = Convert.ToInt32(reader["statusid"]),
                                    Dep500N = Convert.ToInt32(reader["Dep500N"]),
                                    Dep200N = Convert.ToInt32(reader["Dep200N"]),
                                    Dep100N = Convert.ToInt32(reader["Dep100N"]),
                                    Dep50N = Convert.ToInt32(reader["Dep50N"]),
                                    Dep20N = Convert.ToInt32(reader["Dep20N"]),
                                    Dep10N = Convert.ToInt32(reader["Dep10N"]),
                                    Dep5N = Convert.ToInt32(reader["Dep5N"]),
                                    Dep2N = Convert.ToInt32(reader["Dep2N"]),
                                    Dep1N = Convert.ToInt32(reader["Dep1N"]),
                                    Dep20C = Convert.ToInt32(reader["Dep20C"]),
                                    Dep10C = Convert.ToInt32(reader["Dep10C"]),
                                    Dep5C = Convert.ToInt32(reader["Dep5C"]),
                                    Dep2C = Convert.ToInt32(reader["Dep2C"]),
                                    Dep1C = Convert.ToInt32(reader["Dep1C"]),
                                    Dep01C = Convert.ToDecimal(reader["Dep01C"]),
                                    filePath = reader["filePath"].ToString(),
                                    FileRemarks = reader["FileRemarks"].ToString()

                                });
                            }
                        }
                    }
                }

                return Json(new { success = true, data = depositList }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message, stackTrace = ex.StackTrace }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
       // public JsonResult DeleteDepositMianentry(int depositHeaderId)
        //{
        //    try
        //    {
        //        int userId = Convert.ToInt32(SessionParam.UserID);
        //        string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
        //        using (SqlConnection conn = new SqlConnection(connectionString))
        //        {
        //            conn.Open();
        //            using (SqlCommand cmd = new SqlCommand("DeletemainEntry_DEP_BURIAL", conn))
        //            {
        //                cmd.CommandType = CommandType.StoredProcedure;
        //                cmd.Parameters.AddWithValue("@depositHeaderId", depositHeaderId);
        //                cmd.Parameters.AddWithValue("@user", userId);


        //                int rowsAffected = cmd.ExecuteNonQuery();

        //                if (rowsAffected > 0)
        //                {
        //                    return Json(new { success = true, message = "Record deleted successfully." });
        //                }
        //                else
        //                {
        //                    return Json(new { success = false, message = "No record found to delete." });
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error: " + ex.Message });
        //    }
        //}

       public JsonResult DeleteDepositMianentry(int depositHeaderId)
        {
            try
            {
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand("DeletemainEntry_DEP_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@depositHeaderId", depositHeaderId);
                        cmd.Parameters.AddWithValue("@user", userId);

                        SqlParameter retStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 10);
                        retStatus.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(retStatus);

                        SqlParameter retMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 500);
                        retMessage.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(retMessage);

                        cmd.ExecuteNonQuery();

                        string status = Convert.ToString(cmd.Parameters["@retStatus"].Value);
                        string message = Convert.ToString(cmd.Parameters["@retMessage"].Value);

                        return Json(new
                        {
                            success = status,
                            message = message
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [HttpPost]
        public JsonResult ApproveDepositentry(int depositHeaderId)
        {
            try
            {
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("ApprovedEntry_DEP_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@depositHeaderId", depositHeaderId);
                        cmd.Parameters.AddWithValue("@user", userId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Json(new { success = true, message = "Record Approved successfully." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No record found to Approved." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult RejectDepositentry(int depositHeaderId, string Remarks, int Rejectedid)
        {
            try
            {
                int userId = Convert.ToInt32(SessionParam.UserID);
                string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("RejectEntry_DEP_BURIAL", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@depositHeaderId", depositHeaderId);
                        cmd.Parameters.AddWithValue("@user", userId);
                        cmd.Parameters.AddWithValue("@RejectedReason", Rejectedid);
                        cmd.Parameters.AddWithValue("@Remarks", Remarks);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Json(new { success = true, message = "Record rejected successfully." });
                        }
                        else
                        {
                            return Json(new { success = false, message = "No record found to reject." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public JsonResult GetRejectReasons()
        {
            var reasons = new List<SelectListItem>();

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GetRejectReasonsburial", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    reasons.Add(new SelectListItem
                    {
                        Value = reader["ReasonID"].ToString(),
                        Text = reader["ReasonText"].ToString()
                    });
                }
                conn.Close();
            }

            return Json(reasons, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult SubmitData(DataModel data, string UploadedFilesJson, string dulicateEntryAllowed)
        {
            int depositHeaderId = 0;
            string Username = SessionParam.UserID;
            string retStatus = string.Empty;
            string retMessage = string.Empty;
            string duplicateEntryFound = string.Empty;


            DataTable DepositFileUDT = new DataTable();
            DepositFileUDT.Columns.Add("filename", typeof(string));
            DepositFileUDT.Columns.Add("filepath", typeof(string));
            DepositFileUDT.Columns.Add("uploadedby", typeof(string));
            DepositFileUDT.Columns.Add("uploadedon", typeof(string));

            if (!string.IsNullOrEmpty(UploadedFilesJson))
            {
                try
                {
                    var uploadedFiles = JsonConvert.DeserializeObject<List<UploadedFile>>(UploadedFilesJson);
                    foreach (var file in uploadedFiles)
                    {
                        DepositFileUDT.Rows.Add(file.FileName, file.FilePath, Username);
                    }
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, retMessage = "Invalid file data: " + ex.Message });
                }
            }
            else
            {
                return Json(new { success = false, retMessage = "Please upload at least one file." });
            }


            string connectionString = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("uspSubmit_DEP_NEW_BURIAL", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@Dep500N", data.Dep500N ?? "0");
                        command.Parameters.AddWithValue("@Dep200N", data.Dep200N ?? "0");
                        command.Parameters.AddWithValue("@Dep100N", data.Dep100N ?? "0");
                        command.Parameters.AddWithValue("@Dep50N", data.Dep50N ?? "0");
                        command.Parameters.AddWithValue("@Dep20N", data.Dep20N ?? "0");
                        command.Parameters.AddWithValue("@Dep10N", data.Dep10N ?? "0");
                        command.Parameters.AddWithValue("@Dep5N", data.Dep5N ?? "0");
                        command.Parameters.AddWithValue("@Dep2N", data.Dep2N ?? "0");
                        command.Parameters.AddWithValue("@Dep1N", data.Dep1N ?? "0");

                        command.Parameters.AddWithValue("@Dep20C", data.Dep20C ?? "0");
                        command.Parameters.AddWithValue("@Dep10C", data.Dep10C ?? "0");
                        command.Parameters.AddWithValue("@Dep5C", data.Dep5C ?? "0");
                        command.Parameters.AddWithValue("@Dep2C", data.Dep2C ?? "0");
                        command.Parameters.AddWithValue("@Dep1C", data.Dep1C ?? "0");
                        command.Parameters.AddWithValue("@Dep01C", data.Dep01C );

                        command.Parameters.AddWithValue("@depositTotalAmt", data.depositTotalAmt ?? "0");
                        command.Parameters.AddWithValue("@depositheaderid_edit", data.DepositHeaderId);
                        command.Parameters.AddWithValue("@depositdetailid_edit", data.DepositDetailId);
                        command.Parameters.AddWithValue("@billtocustomerid", data.BillingCustomerId);
                        command.Parameters.AddWithValue("@depositdate", data.BillingDate);
                        command.Parameters.AddWithValue("@branchid", data.BranchId);
                        command.Parameters.AddWithValue("@bankid", data.BankId);
                        command.Parameters.AddWithValue("@accountid", data.Accountid);
                        command.Parameters.AddWithValue("@depslipno", data.DepSlipNo);
                        command.Parameters.AddWithValue("@depositAmount", data.DepositAmount);
                        command.Parameters.AddWithValue("@remarks", data.Remarks);
                        command.Parameters.AddWithValue("@addedby", Username);
                        command.Parameters.AddWithValue("@mode", data.Mode);
                        command.Parameters.AddWithValue("@FileRemarks", data.DepositRemarks);
                        command.Parameters.AddWithValue("@dulicateEntryAllowed", dulicateEntryAllowed);


                        SqlParameter tvpParam = command.Parameters.AddWithValue("@DepositPhotoBurialUDT", DepositFileUDT);
                        tvpParam.SqlDbType = SqlDbType.Structured;


                        SqlParameter outDepositHeaderId = new SqlParameter("@depositheaderid", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outDepositHeaderId);

                        SqlParameter outRetStatus = new SqlParameter("@retStatus", SqlDbType.VarChar, 10)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outRetStatus);

                        SqlParameter outRetMessage = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outRetMessage);
                        SqlParameter outduplicateEntryFound = new SqlParameter("@duplicateEntryFound", SqlDbType.VarChar, 1000)
                        {
                            Direction = ParameterDirection.Output
                        };
                        command.Parameters.Add(outduplicateEntryFound);

                        command.ExecuteNonQuery();

                        depositHeaderId = (int)command.Parameters["@depositheaderid"].Value;
                        retStatus = command.Parameters["@retStatus"].Value.ToString();
                        retMessage = command.Parameters["@retMessage"].Value.ToString();
                        duplicateEntryFound = command.Parameters["@duplicateEntryFound"].Value.ToString();
                    }

                    return Json(new { depositHeaderId, retStatus, retMessage, duplicateEntryFound }, JsonRequestBehavior.AllowGet);
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, retMessage = $"Server error: {ex.Message}" });
                }
            }
        }

        public class UploadedFile
        {
            public string FileName { get; set; }
            public string FilePath { get; set; }
        }



        [Route("B_Deposit/DownloadDepositFile")]
        public ActionResult DownloadDepositFile(string fileName)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return new HttpStatusCodeResult(400, "Invalid file name.");

                string baseFolder = ConfigurationManager.AppSettings["DepositFilePath"];
                fileName = Path.GetFileName(fileName);
                string fullPath = Path.Combine(baseFolder, fileName);

                if (!System.IO.File.Exists(fullPath))
                    return HttpNotFound();

                return File(fullPath, MimeMapping.GetMimeMapping(fileName), fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError($"Download error: {ex}");
                throw;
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

        public ActionResult GetdepositReports(string branches, string bank, string accNo, string fromDate, string toDate)
        {

            string branchIds = string.IsNullOrEmpty(branches) || branches == "0" ? null : branches;
            string bankId = string.IsNullOrEmpty(bank) || bank == "0" ? null : bank;
            string accountNo = string.IsNullOrEmpty(accNo) || accNo == "0" ? null : accNo;
            string inventoryFrom = null;
            string inventoryTo = null;
            string Username = SessionParam.UserID;

            if (!string.IsNullOrEmpty(fromDate))
            {
                DateTime dtFrom = Convert.ToDateTime(fromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryFrom = dtFrom.ToString("MM/dd/yyyy");
            }
            if (!string.IsNullOrEmpty(toDate))
            {
                DateTime dtTo = Convert.ToDateTime(toDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                inventoryTo = dtTo.ToString("MM/dd/yyyy");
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
            string reportPath = WebConfigurationManager.AppSettings["ReportPath"];

            IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

            rptViewer.ServerReport.ReportServerCredentials = irsc;
            rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

            rptViewer.ServerReport.ReportPath = "/" + reportPath;


            ReportParameter[] Param = new ReportParameter[6];
            Param[0] = new ReportParameter("Branches", branchIds);
            Param[1] = new ReportParameter("Bank", bankId);
            Param[2] = new ReportParameter("AccNo", accountNo);
            Param[3] = new ReportParameter("FromDate", inventoryFrom);
            Param[4] = new ReportParameter("ToDate", inventoryTo);
            Param[5] = new ReportParameter("UserId", Username);

            rptViewer.ServerReport.SetParameters(Param);
            rptViewer.ServerReport.Refresh();


            ViewBag.ReportViewer = rptViewer;
            return PartialView("_GetdepositReports");
        }

        public ActionResult UploadDepositFiles(DateTime runDate)
        {
            try
            {
                var files = Request.Files;

                if (files == null || files.Count == 0)
                    return Json(new { success = false, message = "No files were received." });

                string Username = SessionParam.UserID;
                string rootPath = ConfigurationManager.AppSettings["DepositFilePath"];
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
                            FilePath = Path.Combine(dateFolder, fileName).Replace("\\", "/")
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

        [HttpGet]
        public JsonResult GetDepositPhotos(int Depositheaderid)
        {
            List<OveragePhotoModel> photos = new List<OveragePhotoModel>();

            string connStr = ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UspGetDepositphoto_Burial", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@depositheaderid", Depositheaderid);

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


        [HttpGet]
        [Route("/B_Deposit/File/{date}/{filename}")]
        public ActionResult GetDepositPhotoFile(string filename, string date)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(date))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);


            string basePath = ConfigurationManager.AppSettings["DepositFilePath"];
            string filePath = Path.Combine(basePath, date, filename);

            if (!System.IO.File.Exists(filePath))
                return HttpNotFound();

            string contentType = MimeMapping.GetMimeMapping(filename);
            Response.AppendHeader("Content-Disposition", $"inline; filename=\"{filename}\"");

            return File(filePath, contentType);
        }

        [HttpPost]
        public JsonResult DeleteDepositFile(string filename)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filename))
                    return Json(new { success = false, message = "Invalid filename." });


                string rootPath = ConfigurationManager.AppSettings["FilePath"];
                string Username = SessionParam.UserID;


                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connectionString"].ConnectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("UspDeletedepositPhoto_Burial", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@filename", filename);
                        cmd.Parameters.AddWithValue("@deletedby", Username);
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






    }//controller

} //NamseSpace