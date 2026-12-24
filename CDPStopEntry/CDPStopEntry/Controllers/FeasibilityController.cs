using CDPStopEntry.BAL;
using CDPStopEntry.DAL;
using CDPStopEntry.Models;
using ClosedXML.Excel;
using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Xml;

namespace CDPStopEntry.Controllers
{
    public class FeasibilityController : Controller
    {


        private FeasibilityBAL feasibilityBAL = new FeasibilityBAL();

        public ActionResult Create(string api, string dateRangeFrom, string dateRangeTo, string shopId, string feasible, string uniqueId, string status, int? topN)
        {
            if (!string.IsNullOrEmpty(api) && !string.IsNullOrEmpty(dateRangeFrom) && !string.IsNullOrEmpty(dateRangeTo))
            {
                DateTime fromDateValue = DateTime.ParseExact(dateRangeFrom, "d-M-yyyy", CultureInfo.InvariantCulture);
                DateTime toDateValue = DateTime.ParseExact(dateRangeTo, "d-M-yyyy", CultureInfo.InvariantCulture);

                List<FeasibilityModel> model = feasibilityBAL.GetFeasibilityModelsByApi(api, fromDateValue, toDateValue, shopId, feasible, uniqueId, status, topN);

                if (!string.IsNullOrEmpty(shopId) && !model.Any(m => m.ShopId == shopId))
                {
                    TempData["ErrorMessage"] = $"ShopId '{shopId}' does not exist or has no data for the selected date range.";
                    ModelState.AddModelError("ShopId", TempData["ErrorMessage"].ToString());
                }

                if (!string.IsNullOrEmpty(uniqueId) && !model.Any(m => m.UniqueLeadId == uniqueId))
                {
                    TempData["ErrorMessage"] = $"UniqueId '{uniqueId}' does not exist or has no data for the selected date range.";
                    ModelState.AddModelError("UniqueId", TempData["ErrorMessage"].ToString());
                }

                TempData["Api"] = api;

                if (Request.IsAjaxRequest())
                {
                    ViewBag.Api = api;
                    return PartialView("Details", model);
                }
                return View(model);
            }
            return View();
        }


        [HttpGet]
        public ActionResult GetAuditTrialDetails(string uniqueLeadId, string apicode)
        {
            var auditTrialDetails = feasibilityBAL.GetAuditTrialDetails(uniqueLeadId, apicode);
            return Json(auditTrialDetails, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        [HttpPost]
        public ActionResult UpdateRecord(FeasibilityExcel updatedData)
        {
            if (updatedData == null)
            {
                return Json(new { success = true, errorMessage = "No data received." });
            }

            try
            {
                FeasibilityDAL feasibilityDALB = new FeasibilityDAL();
                bool canUpdate = feasibilityDALB.CanUpdateFeasibility(updatedData.UniqueLeadId , updatedData.ApiCode);

                if (!canUpdate)
                {
                    TempData["ErrorMessage"] = $"Cannot make changes for this APICode {updatedData.ApiCode} and UniqueLeadId {updatedData.UniqueLeadId} because a response has already been sent.";
                    return Json(new { success = true });
                }
                var feasibilityExcel = new FeasibilityExcel
                {
                    FeasibilityID = updatedData.FeasibilityID,
                    PickUpDate = updatedData.PickUpDate ?? SqlDateTime.MinValue.Value,
                    AvgPickupDeliveryCashLimit = updatedData.AvgPickupDeliveryCashLimit,
                    CountNVerificationRequired = updatedData.CountNVerificationRequired ?? string.Empty,
                    HolidayPickupRequired = updatedData.HolidayPickupRequired ?? string.Empty,
                    RequestUUId = updatedData.RequestUUId ?? string.Empty,
                    ResponseDateAndTime = updatedData.ResponseDateAndTime ?? SqlDateTime.MinValue.Value,
                    Feasible = updatedData.Feasible ?? string.Empty,
                    AgencyCashPickupCharges = updatedData.AgencyCashPickupCharges ?? string.Empty,
                    AgencyCountingNVerificationLimit = updatedData.AgencyCountingNVerificationLimit ?? string.Empty,
                    AgencyCountingNVerificationRate = updatedData.AgencyCountingNVerificationRate ?? string.Empty,
                    AgencyCashExceededLimit = updatedData.AgencyCashExceededLimit ?? string.Empty,
                    AgencyCashExceededRate = updatedData.AgencyCashExceededRate ?? string.Empty,
                    HolidayPickupCharges = updatedData.HolidayPickupCharges ?? string.Empty,
                    VaultingCharges = updatedData.VaultingCharges ?? string.Empty,
                    StationeryindentNo = updatedData.StationeryindentNo,
                    PickupPointCode = updatedData.PickupPointCode ?? string.Empty,
                    PickupLocationCode = updatedData.PickupLocationCode ?? string.Empty,
                    DepositSlipNo = updatedData.DepositSlipNo ?? string.Empty,
                    HclSlipNo = updatedData.HclSlipNo ?? string.Empty,
                    PickupAmtDepositSlipWise = updatedData.PickupAmtDepositSlipWise,
                    PickupAmtBillingWise = updatedData.PickupAmtBillingWise,
                    BeatCharge = updatedData.BeatCharge,
                    OnCallCharge = updatedData.OnCallCharge,
                    TotalPickupCharge = updatedData.TotalPickupCharge,
                    ExtraLimitCharge = updatedData.ExtraLimitCharge,
                    CountingCharge = updatedData.CountingCharge,
                    HolidayCharge = updatedData.HolidayCharge,
                    BurialCharge = updatedData.BurialCharge,
                    InsuranceCharge = updatedData.InsuranceCharge,
                    TotalCharge = updatedData.TotalCharge,
                    GstCharge = updatedData.GstCharge,
                    GrandTotalIncludingGST = updatedData.GrandTotalIncludingGST,
                    NoOfTrips = updatedData.NoOfTrips,
                    VaultingServiceRequired = updatedData.VaultingServiceRequired ?? string.Empty,
                    InsuranceRequired = updatedData.InsuranceRequired ?? string.Empty,
                    PickupTimingSlot = updatedData.PickupTimingSlot ?? string.Empty,
                    Mha = updatedData.Mha ?? string.Empty,
                    ShopId = updatedData.ShopId ?? string.Empty,
                    UniqueLeadId = updatedData.UniqueLeadId ?? string.Empty,
                    BusinessUnit = updatedData.BusinessUnit ?? string.Empty,
                    RequestType = updatedData.RequestType ?? string.Empty,
                    ClOrBCL = updatedData.ClOrBCL ?? string.Empty,
                    AgencyName = updatedData.AgencyName ?? string.Empty,
                    AgencyCode = updatedData.AgencyCode ?? string.Empty,
                    ApiCode = updatedData.ApiCode ?? string.Empty,
                };

                var feasibilityList = new List<FeasibilityExcel> { feasibilityExcel };
                FeasibilityDAL feasibilityDAL = new FeasibilityDAL();
                feasibilityDAL.SaveFeasibilityData(feasibilityList);
                TempData["SuccessMessage"] = "Response Successfully Updated";
                return Json(new { success = true });

            }
            catch (Exception ex)
            {

                TempData["ErrorMessage"] = "Error updating data: " + ex.Message;
                return Json(new { success = true, errorMessage = ex.Message });
            }
        }



        [HttpPost]
        public ActionResult UploadFile()
        {
            if (Request.Files["uploadFile"] != null)
            {
                var file = Request.Files["uploadFile"];
                if (file != null && file.ContentLength > 0)
                {
                    string folderPath = ConfigurationManager.AppSettings["excel_path"];
                    string currentDateFolder = DateTime.Now.ToString("ddMMyyyy");
                    string uploadFolderPath = Path.Combine(folderPath, currentDateFolder);
                    if (!Directory.Exists(uploadFolderPath))
                    {
                        Directory.CreateDirectory(uploadFolderPath);
                    }
                    string fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    string fileExtension = Path.GetExtension(file.FileName);
                    string uniqueFileName = $"{fileName}_{DateTime.Now.ToString("yyyyMMddHHmmss")}{fileExtension}";
                    string filePathToSave = Path.Combine(uploadFolderPath, uniqueFileName);
                    file.SaveAs(filePathToSave); Stream stream = file.InputStream;
                    IExcelDataReader reader = null;

                    if (file.FileName.EndsWith(".xls"))
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else if (file.FileName.EndsWith(".xlsx"))
                    {
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }

                    var conf = new ExcelDataSetConfiguration
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet result = reader.AsDataSet(conf);
                    reader.Close();

                    DataTable dt = result.Tables[0];

                    var expectedHeaders = new List<string>
{
                      "FeasibilityID", "Api", "ApiCode", "RequestUUId", "RequestDateAndTime", "BankName", "BusinessUnit",
                      "RequestType", "ExistingCustomer", "AccountNo", "ClientCode", "MisCode", "State", "City", "Location",
                      "Pincode", "CustomerName", "CompleteAddress", "TypeOfService", "Frequency", "DaysOfWeek",
                      "AvgPickupDeliveryCashLimit", "UniqueLeadId", "CountNVerificationRequired", "HolidayPickupRequired",
                      "VaultingServiceRequired", "ClOrBCL", "InsuranceRequired", "PickupDate", "PickupTimingSlot",
                      "AgencyName", "AgencyCode", "CorporationCode", "ProductType", "SeniorCitizen", "BranchCode",
                      "BranchName", "CustomerContactPersonName", "AddressPickup", "AddressDelivery", "Region", "Constitution",
                      "CustomerContactNo", "CashDepositBranchType", "CashDepositBranchCode", "CashDepositBranchName",
                      "RmBMBackupName", "BranchAddress", "CashDepostiBranchApproval", "CashDepositLocationCity",
                      "CashDeliveryBranchCode", "CashDeliveryBranchName", "BranchManagerName", "BmEmployeeId", "BmContactNumber",
                      "BackupBranchManager", "TrialRunDate", "ServiceCommencementDate", "MaximumLimitAssigned",
                      "StationeryindentNo", "TypeOfCustomer", "AccountantName", "AccountantContactNo", "AccountantEmailId",
                      "CustomerEmailId", "ChargeWaiver", "DsbDocumentInPlace", "ManagedCategory", "PickupPointCode",
                      "PickupLocationCode", "ShopId", "TariffType", "PickupPointLocationDescription", "AlternateContactNo",
                      "BurialCharges", "Mha", "Remarks", "LoiPDF", "Status", "AddField1", "AddField2", "AddField3",
                      "AddField4", "AddField5", "AddField6", "AddField7", "AddField8", "AddField9", "AddField10",
                      "AddField11", "AddField12", "AddField13", "AddField14", "AddField15", "ResponseSentHDFC",
                      "AddedOn", "ResponseDateAndTime", "Feasible", "AgencyCashPickupCharges", "AgencyCountingNVerificationLimit",
                      "AgencyCountingNVerificationRate", "AgencyCashExceededLimit", "AgencyCashExceededRate",
                      "HolidayPickupCharges", "VaultingCharges", "DepositSlipNo", "HclSlipNo", "PickupAmtDepositSlipWise",
                      "PickupAmtBillingWise", "BeatCharge", "OnCallCharge", "TotalPickupCharge", "ExtraLimitCharge",
                      "CountingCharge", "HolidayCharge", "BurialCharge", "InsuranceCharge", "TotalCharge", "GstCharge",
                      "GrandTotalIncludingGST", "NoOfTrips","loiconfirm","APIStatus","APIResponseMessage"
};
                    var fileHeaders = dt.Columns.Cast<DataColumn>().Select(col => col.ColumnName).ToList();

                    if (!expectedHeaders.SequenceEqual(fileHeaders))
                    {
                        TempData["ErrorMessage"] = "Your uploaded file was incorrect. Please check the headers and re-upload the Excel file.";
                        return RedirectToAction("Create");
                    }

                    List<FeasibilityExcel> feasibilityData = new List<FeasibilityExcel>();
                    HashSet<long> feasibilityIds = new HashSet<long>();
                    List<long> duplicateFeasibilityIds = new List<long>();

                    FeasibilityDAL feasibilityDAL = new FeasibilityDAL();
                    HashSet<long> existingFeasibilityIds = new HashSet<long>(feasibilityDAL.GetExistingFeasibilityIDs());
                    Dictionary<long, List<string>> invalidFieldsByFeasibilityId = new Dictionary<long, List<string>>();

                    foreach (DataRow row in dt.Rows)
                    {
                        long feasibilityIDs = row["FeasibilityID"] != DBNull.Value && long.TryParse(row["FeasibilityID"].ToString(), out feasibilityIDs) ? feasibilityIDs : 0;
                        List<string> invalidFields = new List<string>();
                        FeasibilityExcel feasibilityExcel = new FeasibilityExcel
                        {
                            FeasibilityID = row["FeasibilityID"] != DBNull.Value && long.TryParse(row["FeasibilityID"].ToString(), out long feasibilityID) ? feasibilityID : 0,
                            PickUpDate = row["pickUpDate"] != DBNull.Value && DateTime.TryParse(row["pickUpDate"].ToString(), out DateTime pickUpDate) ? pickUpDate : SqlDateTime.MinValue.Value,
                            AvgPickupDeliveryCashLimit = row["avgPickupDeliveryCashLimit"] != DBNull.Value && decimal.TryParse(row["avgPickupDeliveryCashLimit"].ToString(), out decimal avgPickupDeliveryCashLimit) ? avgPickupDeliveryCashLimit : 0,
                            CountNVerificationRequired = NormalizeYesNo(row["countNVerificationRequired"]),
                            HolidayPickupRequired = NormalizeYesNo(row["holidayPickupRequired"]),
                            RequestUUId = row["requestUUId"] != DBNull.Value ? row["requestUUId"].ToString() : string.Empty,
                            ResponseDateAndTime = row["responseDateAndTime"] != DBNull.Value && DateTime.TryParse(row["responseDateAndTime"].ToString(), out DateTime responseDateAndTime) ? responseDateAndTime : SqlDateTime.MinValue.Value,
                            Feasible = NormalizeYesNo(row["feasible"]),
                            AgencyCashPickupCharges = ValidateNumeric(row["agencyCashPickupCharges"], "AgencyCashPickupCharges", invalidFields),
                            AgencyCountingNVerificationLimit = ValidateNumeric(row["AgencyCountingNVerificationLimit"], "AgencyCountingNVerificationLimit", invalidFields),
                            AgencyCountingNVerificationRate = ValidateNumeric(row["agencyCountingNVerificationRate"], "AgencyCountingNVerificationRate", invalidFields),
                            AgencyCashExceededLimit = ValidateNumeric(row["agencyCashExceededLimit"], "AgencyCashExceededLimit", invalidFields),
                            AgencyCashExceededRate = ValidateNumeric(row["agencyCashExceededRate"], "AgencyCashExceededRate", invalidFields),
                            HolidayPickupCharges = ValidateNumeric(row["HolidayPickupCharges"], "HolidayPickupCharges", invalidFields),
                            VaultingCharges = ValidateNumeric(row["vaultingCharges"], "VaultingCharges", invalidFields),
                            StationeryindentNo = row["stationeryindentNo"] != DBNull.Value && int.TryParse(row["stationeryindentNo"].ToString(), out int stationeryindentNo) ? stationeryindentNo : 0,
                            PickupPointCode = row["pickupPointCode"] != DBNull.Value ? row["pickupPointCode"].ToString() : string.Empty,
                            PickupLocationCode = row["pickupLocationCode"] != DBNull.Value ? row["pickupLocationCode"].ToString() : string.Empty,
                            DepositSlipNo = row["depositSlipNo"] != DBNull.Value ? row["depositSlipNo"].ToString() : string.Empty,
                            HclSlipNo = row["hclSlipNo"] != DBNull.Value ? row["hclSlipNo"].ToString() : string.Empty,
                            PickupAmtDepositSlipWise = row["pickupAmtDepositSlipWise"] != DBNull.Value && decimal.TryParse(row["pickupAmtDepositSlipWise"].ToString(), out decimal pickupAmtDepositSlipWise) ? pickupAmtDepositSlipWise : 0,
                            PickupAmtBillingWise = row["pickupAmtBillingWise"] != DBNull.Value && decimal.TryParse(row["pickupAmtBillingWise"].ToString(), out decimal pickupAmtBillingWise) ? pickupAmtBillingWise : 0,
                            BeatCharge = row["beatCharge"] != DBNull.Value && decimal.TryParse(row["beatCharge"].ToString(), out decimal beatCharge) ? beatCharge : 0,
                            OnCallCharge = row["onCallCharge"] != DBNull.Value && decimal.TryParse(row["onCallCharge"].ToString(), out decimal onCallCharge) ? onCallCharge : 0,
                            TotalPickupCharge = row["totalPickupCharge"] != DBNull.Value && decimal.TryParse(row["totalPickupCharge"].ToString(), out decimal totalPickupCharge) ? totalPickupCharge : 0,
                            ExtraLimitCharge = row["extraLimitCharge"] != DBNull.Value && decimal.TryParse(row["extraLimitCharge"].ToString(), out decimal extraLimitCharge) ? extraLimitCharge : 0,
                            CountingCharge = row["countingCharge"] != DBNull.Value && decimal.TryParse(row["countingCharge"].ToString(), out decimal countingCharge) ? countingCharge : 0,
                            HolidayCharge = row["holidayCharge"] != DBNull.Value && decimal.TryParse(row["holidayCharge"].ToString(), out decimal holidayCharge) ? holidayCharge : 0,
                            BurialCharge = row["burialCharge"] != DBNull.Value && decimal.TryParse(row["burialCharge"].ToString(), out decimal burialCharge) ? burialCharge : 0,
                            InsuranceCharge = row["insuranceCharge"] != DBNull.Value && decimal.TryParse(row["insuranceCharge"].ToString(), out decimal insuranceCharge) ? insuranceCharge : 0,
                            TotalCharge = row["totalCharge"] != DBNull.Value && decimal.TryParse(row["totalCharge"].ToString(), out decimal totalCharge) ? totalCharge : 0,
                            GstCharge = row["gstCharge"] != DBNull.Value && decimal.TryParse(row["gstCharge"].ToString(), out decimal gstCharge) ? gstCharge : 0,
                            GrandTotalIncludingGST = row["grandTotalIncludingGST"] != DBNull.Value && decimal.TryParse(row["grandTotalIncludingGST"].ToString(), out decimal grandTotalIncludingGST) ? grandTotalIncludingGST : 0,
                            NoOfTrips = row["noOfTrips"] != DBNull.Value && int.TryParse(row["noOfTrips"].ToString(), out int noOfTrips) ? noOfTrips : 0,
                            VaultingServiceRequired = NormalizeYesNo(row["vaultingServiceRequired"]),
                            InsuranceRequired = NormalizeYesNo(row["insuranceRequired"]),
                            PickupTimingSlot = row["pickupTimingSlot"] != DBNull.Value ? row["pickupTimingSlot"].ToString() : string.Empty,
                            Mha = NormalizeYesNo(row["mha"]),
                            ShopId = row["shopId"] != DBNull.Value ? row["shopId"].ToString() : string.Empty,
                            UniqueLeadId = row["uniqueLeadId"] != DBNull.Value ? row["uniqueLeadId"].ToString() : string.Empty,
                            BusinessUnit = row["businessUnit"] != DBNull.Value ? row["businessUnit"].ToString() : string.Empty,
                            RequestType = row["requestType"] != DBNull.Value ? row["requestType"].ToString() : string.Empty,
                            ClOrBCL = row["clOrBCL"] != DBNull.Value ? row["clOrBCL"].ToString().ToUpper() : string.Empty,
                            AgencyName = row["agencyName"] != DBNull.Value ? row["agencyName"].ToString() : string.Empty,
                            AgencyCode = row["agencyCode"] != DBNull.Value ? row["agencyCode"].ToString() : string.Empty,
                            ApiCode = row["apiCode"] != DBNull.Value ? row["apiCode"].ToString() : string.Empty,
                            loiconfirm = NormalizeYesNo(row["loiconfirm"]),
                        };
                        if (invalidFields.Any())
                        {
                            invalidFieldsByFeasibilityId[feasibilityIDs] = invalidFields;
                        }

                        feasibilityData.Add(feasibilityExcel);

               }
                    if (invalidFieldsByFeasibilityId.Any())
                    {
                        string errorMessages = string.Join("<br>", invalidFieldsByFeasibilityId.Select(kvp => $"Cannot make changes for FeasibilityID: {kvp.Key} for fields: {string.Join(", ", kvp.Value)} because they contain invalid values. Please check and update again."));
                        TempData["ErrorMessage"] = errorMessages;
                        return RedirectToAction("Create");
                    }

                    HashSet<long> sameFeasibilityIds = new HashSet<long>(feasibilityDAL.GetSameFeasibilityIDs());

                    List<long> conflictingFeasibilityIds = new List<long>();

                    foreach (var data in feasibilityData)
                    {
                        var datas = feasibilityData.Where(x => !sameFeasibilityIds.Contains(data.FeasibilityID)).ToList();
                        if (datas.Count > 0)
                        {
                            conflictingFeasibilityIds.Add(data.FeasibilityID);
                        }
                    }
                    List<string> cannotUpdateIds = new List<string>();
                    List<string> cannotUpdateapi = new List<string>();

                    foreach (var data in feasibilityData)
                    {
                        if (!feasibilityDAL.CanUpdateFeasibility(data.UniqueLeadId , data.ApiCode))
                        {
                            cannotUpdateIds.Add(data.UniqueLeadId);
                            cannotUpdateapi.Add(data.ApiCode);
                        }
                    }

                    if (cannotUpdateIds.Any() || cannotUpdateapi.Any())
                    {
                        string ids = string.Join(", ", cannotUpdateIds);
                        string codes = string.Join(", ", cannotUpdateapi);
                        TempData["ErrorMessage"] = $"Cannot make changes for the following ApiCodes:{codes} and  UniqueLeadIds: {ids} because a response has already been sent.";
                        return RedirectToAction("Create");
                    }
                    var dataToSave = feasibilityData.Where(data => sameFeasibilityIds.Contains(data.FeasibilityID)).ToList();

                    if (dataToSave.Count > 0)
                    {
                        try
                        {
                            feasibilityDAL.SaveFeasibilityData(dataToSave);
                            TempData["SuccessMessage"] = "Response Successfully Updated";
                        }
                        catch (Exception)
                        {
                            TempData["ErrorMessage"] = "There was an error updating the response. Please try again.";
                        }
                    }

                    if (conflictingFeasibilityIds.Count > 0)
                    {
                        string errorMessage = "Feasibility data cannot be saved due to conflicting FeasibilityIds: " +
                                              string.Join(", ", conflictingFeasibilityIds);
                        TempData["ErrorMessage"] = errorMessage;
                    }
                    return RedirectToAction("Create");
                }
                else
                {
                    return RedirectToAction("Create");
                }
            }
            return View("Error");
        }
        private string NormalizeYesNo(object value)
        {
            if (value != DBNull.Value)
            {
                string val = value.ToString().Trim().ToLower();
                if (val == "yes" || val == "no")
                {
                    return char.ToUpper(val[0]) + val.Substring(1); 
                }
            }
            return string.Empty;
        }

        private string ValidateNumeric(object value, string fieldName, List<string> invalidFields)
        {
            if (value == null || value == DBNull.Value)
            {
                return string.Empty;
            }
            string val = value.ToString().Trim();
            if (decimal.TryParse(val, out _) || int.TryParse(val, out _))
            {
                return val;
            }
            invalidFields.Add(fieldName);
            return string.Empty;
        }

        [HttpPost]
        public FileResult DownloadExcel(List<Dictionary<string, string>> selectedRows)
        {
            try
            {
                var api = TempData["Api"]?.ToString();
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Feasibility Data");
                    if (selectedRows.Count > 0)
                    {
                        var columnNames = selectedRows[0].Keys.ToList();
                        int columnsCount = columnNames.Count;
                        int startIndex, skipCount;

                        if (api == "LOI")
                        {
                            startIndex = 4;
                            skipCount = 5;
                        }
                        else
                        {
                            startIndex = 3;
                            skipCount = 4;
                        }
                        for (int colIndex = startIndex; colIndex < columnsCount - 1; colIndex++)
                        {
                            var cell = worksheet.Cell(1, colIndex - (startIndex - 1));
                            cell.Value = columnNames[colIndex];
                        }

                        ApplyYellowBackground(worksheet, columnNames.Skip(startIndex).Take(columnsCount - skipCount).ToList());
                        SetColumnWidths(worksheet, columnNames.Skip(startIndex).Take(columnsCount - skipCount).ToList());

                        for (int rowIndex = 0; rowIndex < selectedRows.Count; rowIndex++)
                        {
                            for (int colIndex = startIndex; colIndex < columnsCount - 1; colIndex++)
                            {
                                worksheet.Cell(rowIndex + 2, colIndex - (startIndex - 1)).Value = selectedRows[rowIndex][columnNames[colIndex]];
                            }
                        }
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        var fileContent = stream.ToArray();
                        var fileName = $"{DateTime.Now:dd-MM-yyyy HH-mm}.xlsx";

                        return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    }
                }
            }
            catch (Exception)
            {
                Response.StatusCode = 500;
                return null;
            }
        }

        private void ApplyYellowBackground(IXLWorksheet worksheet, List<string> columnNames)
        {
            List<string> columnsToHighlight = new List<string>
    {
        "PickupDate", "AvgPickupDeliveryCashLimit", "CountNVerificationRequired", "HolidayPickupRequired",
        "VaultingServiceRequired", "InsuranceRequired", "PickupTimingSlot", "StationeryindentNo",
        "PickupPointCode", "PickupLocationCode", "Mha", "Feasible", "AgencyCashPickupCharges",
        "AgencyCountingNVerificationLimit", "AgencyCountingNVerificationRate", "AgencyCashExceededLimit",
        "AgencyCashExceededRate", "HolidayPickupCharges", "VaultingCharges", "DepositSlipNo", "HclSlipNo",
        "PickupAmtDepositSlipWise", "PickupAmtBillingWise", "BeatCharge", "OnCallCharge", "TotalPickupCharge",
        "ExtraLimitCharge", "CountingCharge", "HolidayCharge", "BurialCharge", "InsuranceCharge", "TotalCharge",
        "GstCharge", "GrandTotalIncludingGST", "NoOfTrips", "ResponseSentBy", "ShopId", "ResponseUpdatedOn",
        "BusinessUnit", "RequestType", "ClOrBCL", "AgencyName", "AgencyCode","loiconfirm"
    };

            int startRow = 1;
            for (int colIndex = 0; colIndex < columnNames.Count; colIndex++)
            {
                if (columnsToHighlight.Contains(columnNames[colIndex]))
                {
                    worksheet.Cell(startRow, colIndex + 1).Style.Fill.BackgroundColor = XLColor.Yellow;
                }
            }
        }

        private void SetColumnWidths(IXLWorksheet worksheet, List<string> columnNames)
        {
            for (int colIndex = 0; colIndex < columnNames.Count; colIndex++)
            {
                int columnWidth = columnNames[colIndex].Length + 5;
                worksheet.Column(colIndex + 1).Width = columnWidth;
            }
        }

        [HttpGet]
        public ActionResult GetPdf(int id)
        {
            var pdfHex = feasibilityBAL.GetPdfHexById(id);

            if (!string.IsNullOrEmpty(pdfHex))
            {
                byte[] pdfBytes = HexStringToByteArray(pdfHex);

                if (pdfBytes != null && pdfBytes.Length > 0)
                {
                    return File(pdfBytes, "application/pdf");
                }
            }

            return new HttpNotFoundResult("File not found");
        }

        private byte[] HexStringToByteArray(string hexString)
        {
            if (hexString == null)
                return null;

            int NumberChars = hexString.Length;
            byte[] bytes = new byte[NumberChars / 2];
            for (int i = 0; i < NumberChars; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }
            return bytes;
        }
        [HttpPost]
        public JsonResult ConfirmResponse(int feasibilityId, string apiRef)
        {
            try
            {
                FeasibilityDAL feasibilityDAL = new FeasibilityDAL();
                bool result = feasibilityDAL.UpdateLoiConfirm(feasibilityId, apiRef);
                return Json(new { success = result });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ConfirmResponse action: " + ex.Message);
                return Json(new { success = true, error = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult ConfirmLoi(List<long> feasibilityIds)
        {
            try
            {
                if (feasibilityIds == null || feasibilityIds.Count == 0)
                {
                    return Json(new { success = true, errorMessage = "No feasibility IDs provided." });
                }

                FeasibilityDAL feasibilityDAL = new FeasibilityDAL();
                var success = feasibilityDAL.UpdateLoiconfirm(feasibilityIds);
                TempData["SuccessMessage"] = "LOI confirmation successfully updated for selected rows.";
                return Json(new { success = true });

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in ConfirmLoi action: " + ex.Message);
                return Json(new { success = true, error = ex.Message });
            }
        }



    }



}


