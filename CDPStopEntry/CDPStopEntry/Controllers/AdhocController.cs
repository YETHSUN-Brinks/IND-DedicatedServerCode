using CDPStopEntry.CDP_BAL;
using CDPStopEntry.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Math;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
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
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;


//
namespace CDPStopEntry.Controllers
{

    public class AdhocController : Controller
    {
        // GET: Adhoc
        cdpStopBAL bal = new cdpStopBAL();
        public static string Connectionstring
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["connectionString"].ToString();
            }
        }
        public static SqlConnection getConnection()
        {
            return new SqlConnection(Connectionstring);
        }

        public ActionResult Index()
        {
            return View();
        }


        private async Task<PermissionsModel> GetPermissionsAsync(string pageName, int groupId)
        {
            using (SqlConnection sqlcon = getConnection())
            {
                await sqlcon.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("SP_AuthorizeNew", sqlcon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@pagename", SqlDbType.VarChar, 50) { Value = pageName });
                    cmd.Parameters.Add(new SqlParameter("@groupid", SqlDbType.Int) { Value = groupId });

                    var returnParam = new SqlParameter
                    {
                        Direction = ParameterDirection.ReturnValue,
                        SqlDbType = SqlDbType.Int
                    };
                    cmd.Parameters.Add(returnParam);

                    await cmd.ExecuteNonQueryAsync();

                    int retValue = (int)(returnParam.Value ?? 0);

                    return new PermissionsModel
                    {
                        IsViewAllowed = (retValue & 1) != 0,
                        IsAddAllowed = (retValue & 2) != 0,
                        IsEditAllowed = (retValue & 4) != 0,
                        IsDeleteAllowed = (retValue & 8) != 0,
                        IsBOApproved = (retValue & 4096) != 0,
                        IsHOApproved = (retValue & 8192) != 0
                    };
                }
            }
        }
        public async Task<ActionResult> Adhoc()
        {
            if (string.IsNullOrEmpty(SessionParam.UserID))
            {
                return Json(new { redirectToLogin = true });
            }

            int groupId = 0;
            if (Session["groupid"] != null)
            {
                int.TryParse(Session["groupid"].ToString(), out groupId);
            }

            if (groupId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            string pageName = "Adhoc";

            var permissions = await GetPermissionsAsync(pageName, groupId);


            ViewBag.Permissions = permissions;
            ViewBag.username = SessionParam.User_Name;
            ViewBag.GroupId = groupId;

            string branch_ids = Convert.ToString(Session["User_BranchIDs"]);
            cdpStopBAL bal = new cdpStopBAL();
            adhocPage page = new adhocPage();
            try
            {
                page.branchList = bal.getBranchListBAL(branch_ids);
                page.billingcustomerList = bal.getcustomerListBAL(branch_ids);
                page.cdpList = new List<cdpList>();
            }
            catch { }

            return View(page);
        }

        //public ActionResult Adhoc()
        //{
        //    if (string.IsNullOrEmpty(SessionParam.UserID))
        //    {
        //        return Json(new { redirectToLogin = true });
        //    }
        //    string branch_ids = Convert.ToString(Session["User_BranchIDs"]);
        //    cdpStopBAL bal = new cdpStopBAL();
        //    adhocPage page = new adhocPage();
        //    string currentDate = DateTime.Now.ToString("dd-mm-yy");
        //    ViewBag.username = SessionParam.User_Name;
        //    ViewBag.GroupId = Session["groupid"] ?? "0";
        //    try
        //    {
        //        page.branchList = bal.getBranchListBAL(branch_ids);
        //        page.billingcustomerList = bal.getcustomerListBAL(branch_ids);
        //        page.cdpList = new List<cdpList>();
        //    }
        //    catch { }
        //    return View(page);
        //}
        public ActionResult AdhocDataEntry(string stopId, string branch, string bank, string solId, string transitDate, string fromLoc, string toLoc, string dailyrunstopid, string cdpid, string stop, string AdhocId, string source, string typeValue, string adhoc_requestno, string adhoc_dailyrunid, string amount)
        {
            if (string.IsNullOrEmpty(SessionParam.UserID))
            {
                return Json(new { redirectToLogin = true });
            }
            ViewBag.username = SessionParam.User_Name;
            ViewBag.StopId = stopId;
            ViewBag.Branch = branch;
            ViewBag.Bank = bank;
            ViewBag.SolId = string.IsNullOrEmpty(solId) || solId == "undefined" ? "" : solId;
            ViewBag.TransitDate = transitDate;
            ViewBag.FromLoc = fromLoc;
            ViewBag.ToLoc = toLoc;
            ViewBag.dailyrunstopid = dailyrunstopid;
            ViewBag.cdpid = cdpid;
            ViewBag.stop = stop;
            ViewBag.AdhocId = AdhocId;
            ViewBag.source = source;
            ViewBag.GroupId = Session["groupid"] ?? "0";
            ViewBag.typeValue = typeValue;
            var ds = bal.GetGridDataByDailyRunStopId(dailyrunstopid, typeValue);
            ViewBag.PickupData = ds.Tables[0];
            ViewBag.adhoc_requestno = adhoc_requestno;
            ViewBag.amount = amount;
            ViewBag.adhoc_dailyrunid = adhoc_dailyrunid;
            return PartialView("AdhocDataEntry");
        }

        public ActionResult DataEntryRemittance(string stopId, string branch, string bank, string solId, string transitDate, string fromLoc, string toLoc, string dailyrunstopid, string cdpid, string stop, string AdhocId, string source, string typeValue, string adhoc_requestno, string adhoc_dailyrunid, string amount)
        {
            if (string.IsNullOrEmpty(SessionParam.UserID))
            {
                return Json(new { redirectToLogin = true });
            }
            ViewBag.username = SessionParam.User_Name;
            ViewBag.SolId = string.IsNullOrEmpty(solId) || solId == "undefined" ? "" : solId;
            ViewBag.Branch = branch;
            ViewBag.Bank = bank;
            ViewBag.StopId = stopId;
            // ViewBag.TransitDate = transitDate;
            ViewBag.FromLoc = fromLoc;
            ViewBag.ToLoc = toLoc;
            ViewBag.dailyrunstopid = dailyrunstopid;
            ViewBag.cdpid = cdpid;
            ViewBag.stop = stop;
            ViewBag.AdhocId = AdhocId;
            ViewBag.source = source;
            ViewBag.typeValue = typeValue;
            ViewBag.GroupId = Session["groupid"] ?? "0";
            var ds = bal.GetGridDataByDailyRunStopId(dailyrunstopid, typeValue);
            ViewBag.PickupData = ds.Tables[0];
            ViewBag.PickupTotal = ds.Tables[0].Rows[0]["Total"];
            ViewBag.adhoc_requestno = adhoc_requestno;
            ViewBag.amount = amount;
            ViewBag.adhoc_dailyrunid = adhoc_dailyrunid;

            DateTime dt;
            if (DateTime.TryParseExact(transitDate, "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out dt))
            {
                ViewBag.TransitDate = dt.ToString("yyyy-MM-dd");
            }
            else
            {
                ViewBag.TransitDate = string.Empty;
            }

            return View();

        }
        public JsonResult GetAdhocBillingData(string branchid, string billtocustomer, string stopname, string fromdate, string todate, string stoptype, string status)
        {
            try
            {
                var header = bal.GetAdhocBillingDataBAL(branchid, billtocustomer, stopname, fromdate, todate, stoptype, status);
                return Json(header, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //public bool SaveCharges(AdhocChargesModel model)
        //{
        //    return bal.SaveCharges(model);
        //}
        //public JsonResult SaveAdhocCharges(AdhocChargesModel model)
        //{
        //    try
        //    {
        //        cdpStopBAL bal = new cdpStopBAL();
        //        model = bal.SaveAdhocChargesBAL(model);
        //        return Json(model, JsonRequestBehavior.AllowGet);
        //        //var AdhocDataAtm = JsonConvert.SerializeObject(model);
        //        //return Json(AdhocDataAtm, JsonRequestBehavior.AllowGet);
        //    }
        //    catch (Exception ex)
        //    {
        //        errorLogging.logError("CDPStop SaveAdhocCharges Error : " + ex.Message);
        //        return Json(new { RetMessage = ex.Message, RetValue = "Error" }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        public JsonResult SaveAdhocCharges(AdhocChargesModel model)
        {
            var result = bal.SaveAdhocChargesBAL(model);

            bool success = string.Equals(result.RetValue, "SUCCESS", StringComparison.OrdinalIgnoreCase);
            return Json(new
            {
                success,
                message = result.RetMessage,
                dailyrunstopid = model.DailyRunStopId
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDailyRunsStopDetails(string AdhocId)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                var model = bal.GetDailyRunsStopDetailsBAL(AdhocId);

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult UploadFile(HttpPostedFileBase file, string dailyRunStopId)
        {
            if (file != null && file.ContentLength > 0)
            {
                // Only allow .eml files
                string extension = Path.GetExtension(file.FileName);
                if (extension.ToLower() != ".eml")
                {
                    return Json(new { success = false, message = "Only .eml files are allowed." });
                }

                // Create folder if not exists
                string uploadsFolder = Server.MapPath("~/UploadedEmail/");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Save as DailyRunStopId + filename
                string fileName = dailyRunStopId + "_" + Path.GetFileName(file.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                file.SaveAs(filePath);

                return Json(new { success = true, fileName = fileName });
            }

            return Json(new { success = false, message = "No file uploaded." });
        }

        //[HttpPost]
        //public JsonResult SubmitUploadedFiles(long dailyRunStopId, HttpPostedFileBase file)
        //{
        //    try
        //    {
        //        if (file != null && file.ContentLength > 0)
        //        {
        //            string originalFileName = Path.GetFileName(file.FileName);
        //            string savePath = Server.MapPath("~/UploadedExcel/");
        //            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

        //            string filePath = Path.Combine(savePath, originalFileName);
        //            file.SaveAs(filePath);

        //            int newFileId = bal.SaveFileUpload(
        //                file.FileName,
        //                originalFileName,
        //                "/UploadedExcel/" + originalFileName,
        //                dailyRunStopId
        //            );

        //            return Json(new { success = true, message = "File saved successfully", fileId = newFileId });
        //        }

        //        return Json(new { success = false, message = "No file uploaded" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}
        public JsonResult ApprovedAdhocCharges(AdhocChargesModel model)
        {
            var bal = new cdpStopBAL();
            var result = bal.ApprovedAdhocChargesBal(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });
        }
        //Remmidance

        public JsonResult SaveRemInterFixedCharges(AdhocBillingRemidance model)
        {
            var bal = new cdpStopBAL();
            var result = bal.SaveRemInterFixedChargesBAL(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });

        }

        public JsonResult GetDailyRunsStopRemittance(string AdhocId)
        {
            try
            {
                cdpStopBAL bal = new cdpStopBAL();
                var model = bal.GetDailyRunsStopRemittanceBAL(AdhocId);

                return Json(model, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult SubmitUploadedFiles(string dailyrunstopid)
        {
            try
            {
                var files = Request.Files;
                if (files.Count == 0)
                    return Json(new { success = false, message = "No file received." });

                string rootPath = ConfigurationManager.AppSettings["UploadFilePath"];

                string yearFolder = Path.Combine(rootPath, DateTime.Now.Year.ToString());
                if (!Directory.Exists(yearFolder))
                    Directory.CreateDirectory(yearFolder);

                string monthFolder = Path.Combine(yearFolder, DateTime.Now.ToString("MM"));
                if (!Directory.Exists(monthFolder))
                    Directory.CreateDirectory(monthFolder);

                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    if (file != null && file.ContentLength > 0)
                    {
                        string originalName = Path.GetFileName(file.FileName);
                        string extension = Path.GetExtension(file.FileName);


                        string timestamp = DateTime.Now.ToString("dd-MM-yyyy-HH-mm-ss");
                        string newFileName = $"{originalName}_{timestamp}{extension}";

                        string fullPath = Path.Combine(monthFolder, newFileName);
                        file.SaveAs(fullPath);

                        // Save full UNC path in DB
                        string uncPathForDB = $@"{rootPath}\{DateTime.Now.Year}\{DateTime.Now:MM}\{newFileName}";

                        using (SqlConnection sqlcon = getConnection())
                        {
                            sqlcon.Open();
                            using (SqlCommand cmd = new SqlCommand("usp_InsertFileUpload_AdhocBilling", sqlcon))
                            {
                                cmd.CommandType = CommandType.StoredProcedure;

                                cmd.Parameters.Add("@Filename", SqlDbType.NVarChar, 200).Value = newFileName;
                                cmd.Parameters.Add("@OriginalFileName", SqlDbType.NVarChar, 200).Value = originalName;
                                cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = uncPathForDB;

                                if (long.TryParse(dailyrunstopid, out long runStopId))
                                    cmd.Parameters.Add("@dailyrunstopid", SqlDbType.BigInt).Value = runStopId;
                                else
                                    cmd.Parameters.Add("@dailyrunstopid", SqlDbType.NVarChar, 50).Value = dailyrunstopid;

                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                return Json(new { success = true, message = "File(s) saved successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetUploadedFiles(long dailyrunstopid)
        {
            try
            {
                var files = bal.GetUploadedFilesbal(dailyrunstopid);
                return Json(new { success = true, data = files }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpGet]
        public JsonResult GetRejectedReasons()
        {
            List<SelectListItem> reasons = new List<SelectListItem>();

            SqlConnection sqlcon = getConnection();
            {
                using (SqlCommand cmd = new SqlCommand("usp_RejectedReason_ADHOCBILLING", sqlcon))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    sqlcon.Open();
                    SqlDataReader rdr = cmd.ExecuteReader();

                    while (rdr.Read())
                    {
                        reasons.Add(new SelectListItem
                        {
                            Value = rdr["rejectedreasonid"].ToString(),
                            Text = rdr["rejectedreason"].ToString()
                        });
                    }
                }
            }
            return Json(reasons, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ApprovedRemiddanceCharges(AdhocBillingRemidance model)
        {
            var bal = new cdpStopBAL();
            var result = bal.ApprovedRemidanceChargesBal(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });
        }
        public JsonResult SubmitRejection(RejectionModel model)
        {
            var bal = new cdpStopBAL();
            var result = bal.SubmitRejectionBal(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });
        }
        public JsonResult GetAuditTrail(int dailyrunstopid)
        {
            List<AuditTrailModel> list = new List<AuditTrailModel>();

            SqlConnection sqlcon = getConnection();
            using (SqlCommand cmd = new SqlCommand("usp_AuditTrail_ADHOCBILLING", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@dailyrunstopid", dailyrunstopid);

                sqlcon.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new AuditTrailModel
                        {
                            AdhocId = Convert.ToInt32(dr["adhocid"]),
                            Status = dr["status"].ToString(),
                            ApprovedBy = dr["ApprovedBy"].ToString(),
                            ApprovedOn = dr["Approvedon"].ToString()
                        });
                    }
                }
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CheckAllFilesDownloaded(long dailyrunstopid)
        {
            bool allDownloaded = false;

            try
            {
                using (SqlConnection sqlcon = getConnection())
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_CheckAllFilesDownloaded_AdhocBilling", sqlcon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DailyRunStopId", dailyrunstopid);

                        allDownloaded = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                    }
                }

                return Json(new { success = true, allDownloaded = allDownloaded }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateFileDownloadStatus(long fileId)
        {
            try
            {
                using (SqlConnection sqlcon = getConnection())
                {
                    sqlcon.Open();
                    SqlCommand cmd = new SqlCommand("usp_UpdateFileDownloadStatus_AdhocBilling", sqlcon);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult CheckAllFilesDownloaded_HO(long dailyrunstopid)
        {
            bool allDownloaded = false;

            try
            {
                using (SqlConnection sqlcon = getConnection())
                {
                    sqlcon.Open();
                    using (SqlCommand cmd = new SqlCommand("usp_CheckAllFilesDownloaded_HO_AdhocBilling", sqlcon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DailyRunStopId", dailyrunstopid);

                        allDownloaded = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                    }
                }

                return Json(new { success = true, allDownloaded = allDownloaded }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult UpdateFileDownloadStatus_HO(long fileId)
        {
            try
            {
                using (SqlConnection sqlcon = getConnection())
                {
                    sqlcon.Open();
                    SqlCommand cmd = new SqlCommand("usp_UpdateFileDownloadStatus_HO_AdhocBilling", sqlcon);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FileId", fileId);
                    cmd.ExecuteNonQuery();
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult DownloadFile(int fileId, long dailyrunstopid)
        {
            UploadedFile file = bal.GetUploadedFilesbal(dailyrunstopid)
                                   .FirstOrDefault(f => f.FileId == fileId);

            if (file == null || !System.IO.File.Exists(file.FilePath))
                return HttpNotFound("File not found.");

            string contentType = "application/octet-stream";
            string extension = Path.GetExtension(file.OriginalFileName)?.ToLower();

            switch (extension)
            {
                case ".pdf":
                    contentType = "application/pdf";
                    break;
                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;
                case ".png":
                    contentType = "image/png";
                    break;
                case ".msg":
                    contentType = "application/vnd.ms-outlook";
                    break;
                case ".eml":
                    contentType = "message/rfc822";
                    break;
                case ".txt":
                    contentType = "text/plain";
                    break;
                case ".doc":
                    contentType = "application/msword";
                    break;
                case ".docx":
                    contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case ".xls":
                    contentType = "application/vnd.ms-excel";
                    break;
                case ".xlsx":
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
            }

            return File(file.FilePath, contentType, file.OriginalFileName);
        }

        [HttpPost]
        public JsonResult DeleteFile(int fileId)
        {
            try
            {
                using (SqlConnection sqlcon = getConnection())
                {
                    sqlcon.Open();

                    SqlCommand cmd = new SqlCommand("SP_DeleteAdhocFile_AdhocBilling", sqlcon);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@FileId", fileId);

                    SqlDataReader dr = cmd.ExecuteReader();
                    bool success = false;
                    string message = "";

                    if (dr.Read())
                    {
                        success = Convert.ToBoolean(dr["Success"]);
                        message = dr["Message"].ToString();
                    }

                    return Json(new { success = success, message = message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public JsonResult GetStopDetails(string TransitDate, string StopId, string dailyrunid)
        {
            List<stopdetails> list = new List<stopdetails>();

            SqlConnection sqlcon = getConnection();
            using (SqlCommand cmd = new SqlCommand("usp_Getstopdetails_Adhocbilling", sqlcon))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@stopid", StopId);
                cmd.Parameters.AddWithValue("@rundate", TransitDate);
                cmd.Parameters.AddWithValue("@dailyrunid", dailyrunid);

                sqlcon.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new stopdetails
                        {
                            billtocustomer = dr["billtocustomer"].ToString(),
                            fromlacation = dr["fromlocation"].ToString(),
                            tolocation = dr["tolocation"].ToString(),
                            pickupamount = dr["pickupamount"].ToString(),
                            adhoc_requestno = dr["adhoc_requestno"].ToString(),
                        });
                    }
                }
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public ActionResult AdhocReport()
        {
            string branch_ids = Convert.ToString(Session["User_BranchIDs"]);

            cdpStopBAL bal = new cdpStopBAL();
            adhocReport page = new adhocReport();

            try
            {
                page.branchList = bal.getBranchListBAL(branch_ids);
                page.billingcustomerList = bal.getcustomerListBAL(branch_ids);
            }
            catch (Exception ex)
            {

            }

            return View(page);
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


        public ActionResult GetadhocReports(string fromDate, string toDate, string branchId, string billToCustomerId, string stopName)
        {
            try
            {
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


                IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

                rptViewer.ServerReport.ReportServerCredentials = irsc;
                rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

                rptViewer.ServerReport.ReportPath = "/RptAdhocRemittanceBilling";
                if (branchId == "" || branchId == "0")
                {
                    branchId = SessionParam.User_BranchIDs;
                }
                if (billToCustomerId == "" || branchId == "0")
                {
                    billToCustomerId = "0";
                }
                if (stopName == "" || stopName == "0")
                {
                    stopName = "0";
                }
                ReportParameter[] Param = new ReportParameter[5];
                Param[0] = new ReportParameter("Fromdate", inventoryFrom);
                Param[1] = new ReportParameter("Todate", inventoryTo);
                Param[2] = new ReportParameter("branchid", branchId);
                Param[3] = new ReportParameter("billtocustomerid", billToCustomerId);
                Param[4] = new ReportParameter("stopname", stopName);

                rptViewer.ServerReport.SetParameters(Param);
                rptViewer.ServerReport.Refresh();

                ViewBag.ReportViewer = rptViewer;
                return PartialView("_GetAdhocReport");
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }
        public ActionResult GetHomeBankingReports(string fromDate, string toDate, string branchId, string billToCustomerId, string stopName)
        {
            try
            {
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


                IReportServerCredentials irsc = new CustomReportCredentials(user, password, domain);

                rptViewer.ServerReport.ReportServerCredentials = irsc;
                rptViewer.ServerReport.ReportServerUrl = new Uri(WebConfigurationManager.AppSettings["ReportURLServer"]);

                rptViewer.ServerReport.ReportPath = "/rptAdhocHombankingBillingData_ADHOC";
                if (branchId == "" || branchId == "0")
                {
                    branchId = "0";
                }
                if (billToCustomerId == "" || billToCustomerId == "0")
                {
                    billToCustomerId = "0";
                }
                if (stopName == "" || stopName == "0")
                {
                    stopName = "";
                }
                ReportParameter[] Param = new ReportParameter[5];
                Param[0] = new ReportParameter("fromdate", inventoryFrom);
                Param[1] = new ReportParameter("todate", inventoryTo);
                Param[2] = new ReportParameter("BranchID", branchId);
                Param[3] = new ReportParameter("BillingCustomerID", billToCustomerId);
                Param[4] = new ReportParameter("stopname", stopName);

                rptViewer.ServerReport.SetParameters(Param);
                rptViewer.ServerReport.Refresh();

                ViewBag.ReportViewer = rptViewer;
                return PartialView("_GetAdhocReport");
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }

        public ActionResult GetPendingReports()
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
                rptViewer.ServerReport.ReportPath = "/rptPendingEntryPortal_ADHOCBILLING";

                rptViewer.ServerReport.Refresh();

                ViewBag.ReportViewer = rptViewer;

                return PartialView("_GetAdhocReport");
            }
            catch (Exception ex)
            {
                return Content("ERROR: " + ex.Message);
            }
        }
        public ActionResult PendingReport()
        {
            adhocReport page = new adhocReport();
            return View(page);
        }
        public JsonResult SaveNoCharges(NoChargePickup model)
        {
            var bal = new cdpStopBAL();
            var result = bal.SaveNoChargeBal(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });
        }

        public JsonResult GetReasonsNoCharge()
        {
            try
            {
                List<SelectListItem> reasons = new List<SelectListItem>();

                using (SqlConnection sqlcon = getConnection())
                {
                    using (SqlCommand cmd = new SqlCommand("usp_RejectedReason_ADHOCBILLING", sqlcon))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        sqlcon.Open();

                        using (SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                reasons.Add(new SelectListItem
                                {
                                    Value = rdr["rejectedreasonid"].ToString(),
                                    Text = rdr["rejectedreason"].ToString()
                                });
                            }
                        }
                    }
                }

                return Json(reasons, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ApprovedNOCharges(AdhocBillingRemidance model)
        {
            var bal = new cdpStopBAL();
            var result = bal.ApprovedNoChargesBal(model);

            return Json(new
            {
                message = result.RetMessage,
                status = result.RetValue
            });
        }
    }
}