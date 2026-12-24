using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using log4net;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using OfficeOpenXml;
using ShipmentBAL;
using ShipmentModel;
using ShipmentModel.ShipDetailModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using WMS.Models;

namespace WMS.Controllers
{
    [SessionExpire]
    public class RichemontShipmentController : Controller
    {
        // GET: RichemontShipment
        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult ShipmentCustomerCreation(string deliveryorder_Guid)
        {
            return View();
        }
        public ActionResult GetDropdownData()
        {
            ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
            DynamicdropdownDOM obj = new DynamicdropdownDOM();
            var dropdownData = new
            {
                shipmentControllers = obj.Tblshipmentcontrollerss.ToList()
            };
            ViewBag.commodity = _shipmentmodel.GetCommodityGroup();
            ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
            ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            ViewBag.Currency = _shipmentmodel.GetCurrencyList();
            ViewBag.Branch = _shipmentmodel.GetBranchIdsList();

            return Json(dropdownData, JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShipmentCreationRechemont()
        {
            TempData["Shipmentstatusid"] = ShipmentModel.Enum.ShipmentStatus.Open;
            var res = GetTableCount();
            if (res != null)
            {
                ViewBag.Shipcount = Convert.ToInt32(res.Tables[0].Rows[0]["ShipmentCount"]);
                ViewBag.ROcount = Convert.ToInt32(res.Tables[1].Rows[0]["ReleaseCount"]);
                ViewBag.DOcount = Convert.ToInt32(res.Tables[2].Rows[0]["DeliveryCount"]);
                ViewBag.DOutcount = Convert.ToInt32(res.Tables[3].Rows[0]["DeliveryOutCount"]);
                ViewBag.VTcount = Convert.ToInt32(res.Tables[4].Rows[0]["VaultTransferCount"]);
                ViewBag.OTcount = Convert.ToInt32(res.Tables[5].Rows[0]["OwnershipTransferCount"]);
            }
            var lst = _shipmentmodel.getServiceType();
            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            return View();
        }
        public ActionResult ShipmentCurrency()
        {
            ViewBag.CurrencyList = new List<SelectListItem>
            {
                new SelectListItem { Text = "INR", Value = "INR" },
                new SelectListItem { Text = "USD", Value = "USD" },
                new SelectListItem { Text = "EUR", Value = "EUR" }
            };
            return View();
        }

        public DataSet GetTableCount()
        {
            DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();
            var res = _deliverymodel.GetTableCount();
            return res;
        }
        //public ActionResult RichemontShipment(string id)
        //{
        //    try
        //    {
        //        ViewBag.response = id;
        //        ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
        //        DynamicdropdownDOM obj = new DynamicdropdownDOM();

        //        obj.Tblshipmentcontrollers = obj.Tblshipmentcontrollerss.ToList();

        //        ViewBag.commodity = _shipmentmodel.GetCommodityGroup();
        //        ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
        //        ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
        //        ViewBag.Currency = _shipmentmodel.GetCurrencyList();
        //        ViewBag.Branch = _shipmentmodel.GetBranchIdsList();

        //        if (string.IsNullOrEmpty(id))
        //        {
        //            ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse("00000000-0000-0000-0000-000000000000"));
        //            ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
        //        }
        //        else
        //        {
        //            ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(id));
        //            ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
        //        }

        //        return View(obj);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Content("Error: " + ex.Message + " | Stack: " + ex.StackTrace);
        //    }
        //}
        public FileResult ShipExcelkDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/DomesticInvoiceList.xlsx"));
            string fileName = "DomesticInvoiceList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public ActionResult packingListInvoiceUpload()
        {
            return PartialView("_packingListInvoiceUpload");
        }
        public ActionResult GetCurrency()
        {
            var currencies = _shipmentmodel.GetCurrencyList();

            var result = currencies.Select(x => new
            {
                Id = x.ID,
                guid = x.Guid,
                currencycode = x.Code,
            }).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult UploadShipmentDocument()
        {
            var files = Request.Files;
            if (files.Count == 0)
                return Json(new { success = false, message = "No files received" });

            string uploadPath = ConfigurationManager.AppSettings["UploadFilePath"];
            var uploadedFiles = new List<object>();

            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];

                string originalName = Path.GetFileName(file.FileName);
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                string savedName = $"{timestamp}_{originalName}";

                string fullPath = Path.Combine(uploadPath, savedName);
                file.SaveAs(fullPath);

                uploadedFiles.Add(new
                {
                    originalName = originalName,
                    savedName = savedName
                });
            }

            return Json(new { success = true, files = uploadedFiles });
        }
        public FileResult PODDownloadForDeliveryOut(string filename)
        {
            string basePath = ConfigurationManager.AppSettings["UploadFilePath"];

            string fullPath = Path.Combine(basePath, filename);

            if (!System.IO.File.Exists(fullPath))
            {
                throw new FileNotFoundException("File not found.");
            }

            byte[] fileBytes = System.IO.File.ReadAllBytes(fullPath);

            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, filename);
        }
        public FileResult Ship_DcoDownload(string filename)
        {
            string path = ConfigurationManager.AppSettings["UploadFilePath"];
            string fullPath = Path.Combine(path, filename);

            if (!System.IO.File.Exists(fullPath))
                throw new FileNotFoundException("File not found");

            string originalName = filename.Substring(filename.IndexOf('_') + 1);

            return File(fullPath, "application/octet-stream", originalName);
        }
        //[HttpPost]
        //public JsonResult UploadInvoiceExcel()
        //{
        //    try
        //    {
        //        if (Request.Files.Count == 0)
        //            return Json(new { success = false, message = "No file uploaded." });

        //        var file = Request.Files[0];
        //        if (file == null || file.ContentLength == 0)
        //            return Json(new { success = false, message = "Empty file." });

        //        string ext = Path.GetExtension(file.FileName).ToLower();
        //        if (ext != ".xls" && ext != ".xlsx")
        //            return Json(new { success = false, message = "Only Excel files allowed." });

        //        string uploadPath = ConfigurationManager.AppSettings["UploadFilePath"];
        //        if (!Directory.Exists(uploadPath))
        //            Directory.CreateDirectory(uploadPath);

        //        string fullPath = Path.Combine(
        //            uploadPath,
        //            Path.GetFileNameWithoutExtension(file.FileName) + "_" +
        //            DateTime.Now.ToString("ddMMyyyyHHmmss") + ext);

        //        file.SaveAs(fullPath);

        //        string connString =
        //            "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fullPath +
        //            ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";

        //        DataTable dt = new DataTable();
        //        using (var da = new OleDbDataAdapter("SELECT * FROM [Invoice List$]", connString))
        //        {
        //            da.Fill(dt);
        //        }

        //        if (dt.Rows.Count == 0)
        //            return Json(new { success = false, message = "No rows found in Excel." });

        //        string[] expectedColumns =
        //        {
        //            "INVOICE#","INVOICE VALUE","COMMODITY","NET WEIGHT","QUANTITY",
        //            "MERGE BOX NO","BRAND","NAME OF CONSIGNEE","DELIVERY ADDRESS","DELIVERY CUSTOMER NAME",
        //            "TYPE OF DELIVERY","DELIVERY BRANCH","VAULTIN BRANCH","REMARKS"
        //        };

        //        for (int i = 0; i < expectedColumns.Length; i++)
        //        {
        //            if (dt.Columns[i].ColumnName.Trim().ToUpper() != expectedColumns[i])
        //                return Json(new { success = false, message = $"Column {i + 1} must be '{expectedColumns[i]}'" });
        //        }

        //        var branchList = _shipmentmodel.GetBranchIdsList();
        //        var validBranchSet = new HashSet<string>(
        //            branchList.Select(x => x.branchname.Trim()),
        //            StringComparer.OrdinalIgnoreCase
        //        );

        //        bool IsValidInvoice(string v) => Regex.IsMatch(v, @"^[A-Za-z0-9\/\-]+$");
        //        bool IsOnlyNumeric(string v) => Regex.IsMatch(v, @"^\d+(\.\d+)?$");
        //        bool IsValidText(string v) => Regex.IsMatch(v, @"^[A-Za-z0-9\s\-]+$");
        //        bool IsValidConsignee(string v) => Regex.IsMatch(v, @"^[A-Za-z0-9\s\-,\.]+$");
        //        string N(string v) => v?.Trim() ?? "";

        //        var gridData = new List<InvoiceUploadVM>();

        //        foreach (DataRow row in dt.Rows)
        //        {
        //            var vm = new InvoiceUploadVM();
        //            var errors = new List<string>();

        //            vm.InvoiceNo = N(row["Invoice#"].ToString());
        //            if (string.IsNullOrEmpty(vm.InvoiceNo))
        //                errors.Add("Invoice# does not exist");

        //            if (!decimal.TryParse(row["Invoice Value"].ToString(), out decimal inv))
        //            {
        //                errors.Add("Invoice Value must be numeric");
        //            }
        //            else if (inv <= 0)
        //            {
        //                errors.Add("Invoice Value must be greater than 0");
        //            }
        //            else
        //            {
        //                vm.InvoiceValue = inv;
        //            }

        //            vm.Commodity = N(row["Commodity"].ToString());
        //            if (string.IsNullOrEmpty(vm.Commodity))
        //                errors.Add("Commodity missing");

        //            if (!string.IsNullOrWhiteSpace(row["Net Weight"].ToString()))
        //            {
        //                if (!decimal.TryParse(row["Net Weight"].ToString(), out decimal nw))
        //                    errors.Add("Net Weight must be numeric");
        //                else vm.NetWeight = nw;
        //            }

        //            vm.MergeBoxNo = N(row["Merge Box No"].ToString());
        //            if (!string.IsNullOrEmpty(vm.MergeBoxNo) && !IsOnlyNumeric(vm.MergeBoxNo))
        //                errors.Add("Merge Box No must be numeric");

        //            if (!int.TryParse(row["Quantity"].ToString(), out int q))
        //            {
        //                errors.Add("Quantity must be numeric");
        //            }
        //            else
        //            {
        //                if (!string.IsNullOrWhiteSpace(vm.MergeBoxNo))
        //                {
        //                    if (q < 0)
        //                        errors.Add("Quantity cannot be less than 0");
        //                }
        //                else
        //                {
        //                    if (q <= 0)
        //                        errors.Add("Quantity must be greater than 0");
        //                }

        //                vm.Quantity = q;
        //            }

        //            vm.Brand = N(row["Brand"].ToString());
        //            if (!string.IsNullOrEmpty(vm.Brand) && !IsValidText(vm.Brand))
        //                errors.Add("Brand invalid");

        //            vm.NameOfConsignee = N(row["Name of Consignee"].ToString());
        //            if (string.IsNullOrEmpty(vm.NameOfConsignee) || vm.NameOfConsignee.Length > 200 || !IsValidConsignee(vm.NameOfConsignee))
        //                errors.Add("Name of Consignee invalid");

        //            vm.DeliveryCustomer = N(row["Delivery Customer Name"].ToString());

        //            vm.DeliveryAddress = N(row["Delivery Address"].ToString());
        //            if (string.IsNullOrEmpty(vm.DeliveryAddress) || vm.DeliveryAddress.Length > 200 || !IsValidConsignee(vm.DeliveryAddress))
        //                errors.Add("Delivery Address invalid");

        //            vm.TypeOfDelivery = N(row["Type of Delivery"].ToString());

        //            if (!IsValidTypeOfDelivery(vm.TypeOfDelivery))
        //            {
        //                errors.Add("Invalid Type of Delivery");
        //            }
        //            else
        //            {
        //                vm.DeliveryBranch = N(row["Delivery Branch"].ToString());
        //                vm.VaultInBranch = N(row["VaultIn Branch"].ToString());

        //                if (vm.TypeOfDelivery.Equals("Vault", StringComparison.OrdinalIgnoreCase))
        //                {
        //                    if (string.IsNullOrEmpty(vm.VaultInBranch) || !validBranchSet.Contains(vm.VaultInBranch))
        //                        errors.Add("Invalid VaultIn Branch");
        //                }
        //                else
        //                {
        //                    //if (string.IsNullOrEmpty(vm.DeliveryBranch) || !validBranchSet.Contains(vm.DeliveryBranch))
        //                    //    errors.Add("Invalid Delivery Branch");
        //                }
        //            }

        //            vm.Remarks = N(row["Remarks"].ToString());
        //            if (vm.Remarks.Length > 100)
        //                errors.Add("Remarks max 100 characters");

        //            vm.ErrorMessage = string.Join(" | ", errors);
        //            gridData.Add(vm);
        //        }


        //        var duplicateInvoices = gridData
        //                    .Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNo))
        //                    .GroupBy(x => x.InvoiceNo.Trim(), StringComparer.OrdinalIgnoreCase)
        //                    .Where(g => g.Count() > 1)
        //                    .Select(g => g.Key)
        //                    .ToList();

        //        if (duplicateInvoices.Any())
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                message = "Duplicate Invoice(s) found: " + string.Join(", ", duplicateInvoices)
        //            });
        //        }

        //        var validRows = gridData.Where(x => string.IsNullOrEmpty(x.ErrorMessage)).ToList();

        //        if (validRows.Any())
        //        {
        //            var dbResult = _shipmentmodel.ValidateInvoiceExcel(validRows);

        //            var gridLookup = gridData
        //                .Where(x => !string.IsNullOrEmpty(x.InvoiceNo))
        //                .ToLookup(x => x.InvoiceNo.Trim(), StringComparer.OrdinalIgnoreCase);

        //            foreach (DataRow dr in dbResult.Rows)
        //            {
        //                string invoiceNo = dr["InvoiceNo"]?.ToString()?.Trim();
        //                string dbError = dr["Problem"]?.ToString();

        //                Guid commodityId1 = Guid.Empty;
        //                var commodityRaw = dr["CommodityID1"]?.ToString()?.Trim();

        //                if (!string.IsNullOrEmpty(commodityRaw) &&
        //                    Guid.TryParse(commodityRaw, out var parsedGuid))
        //                {
        //                    commodityId1 = parsedGuid;
        //                }

        //                var vaultBranch = dr["VaultingBranchId"]?.ToString();
        //                var deliveryBranch = dr["DeliverybranchId"]?.ToString();

        //                string branchId = !string.IsNullOrWhiteSpace(vaultBranch)
        //                    ? vaultBranch
        //                    : deliveryBranch;

        //                dbError = FormatError(dbError);
        //                var matchedRows = gridLookup[invoiceNo];

        //                if (!matchedRows.Any())
        //                {
        //                    Console.WriteLine($"No match for InvoiceNo: '{invoiceNo}'");
        //                    continue;
        //                }

        //                foreach (var row in matchedRows)
        //                {
        //                    if (!string.IsNullOrEmpty(dbError))
        //                    {
        //                        row.ErrorMessage = string.IsNullOrEmpty(row.ErrorMessage)
        //                            ? dbError
        //                            : row.ErrorMessage + " | " + dbError;
        //                    }

        //                    row.BranchID = branchId;
        //                    row.CommodityID = commodityId1;
        //                    row.NameOfConsignee = dr["ConsigneeName"]?.ToString();
        //                    row.DeliveryAddress = dr["DeliveryAddress"]?.ToString();
        //                    row.VaultInBranch = dr["VaultInBranch"]?.ToString();
        //                    row.Commodity = dr["Commodity"]?.ToString();
        //                    string vaultBranchId = dr["VaultingBranchId"]?.ToString();
        //                    string deliveryBranchId = dr["DeliverybranchId"]?.ToString();

        //                    bool isVault = row.TypeOfDelivery.Equals("Vault", StringComparison.OrdinalIgnoreCase);
        //                    row.VaultInBranchId = isVault && !string.IsNullOrWhiteSpace(vaultBranchId)
        //                        ? vaultBranchId
        //                        : null;

        //                    row.DeliveryBranchId = !isVault && !string.IsNullOrWhiteSpace(deliveryBranchId)
        //                        ? deliveryBranchId
        //                        : null;

        //                    row.BranchID = row.VaultInBranchId ?? row.DeliveryBranchId;
        //                }
        //            }
        //        }

        //        int totalCount = gridData.Count;
        //        int problematicCount = gridData.Count(x => !string.IsNullOrEmpty(x.ErrorMessage));
        //        int nonProblematicCount = totalCount - problematicCount;

        //        var shipmentGridList = new List<ShipmentModel.DomesticMultipleInvoiceviewmodel>();

        //        if (problematicCount == 0)
        //        {
        //            foreach (var x in gridData.Where(x => string.IsNullOrEmpty(x.ErrorMessage)))
        //            {
        //                shipmentGridList.Add(new ShipmentModel.DomesticMultipleInvoiceviewmodel
        //                {
        //                    shipmentinvoiceid = Guid.NewGuid(),
        //                    invoiceno = x.InvoiceNo,
        //                    invoicevalue = x.InvoiceValue,
        //                    noofqty = x.Quantity,
        //                    netweight = x.NetWeight,
        //                    Typeofdelivery = x.TypeOfDelivery,
        //                    delivery_customer_name = x.NameOfConsignee,
        //                    customername = x.DeliveryCustomer,
        //                    delivery_Address = x.DeliveryAddress,
        //                    VaultInBranch = x.VaultInBranch,
        //                    Brand = x.Brand,
        //                    MergeBoxNo = x.MergeBoxNo,
        //                    commodity = x.Commodity,
        //                    DeliveryBranch = x.DeliveryBranch,
        //                    shipmentInvocecommodityid = x.CommodityID,
        //                    action = x.ErrorMessage,
        //                    branchid = x.BranchID,
        //                    VaultInBranchId = x.TypeOfDelivery.Equals("Vault", StringComparison.OrdinalIgnoreCase)
        //                    ? x.BranchID
        //                    : null,

        //                    DeliveryBranchId = !x.TypeOfDelivery.Equals("Vault", StringComparison.OrdinalIgnoreCase)
        //                    ? x.BranchID
        //                    : null,
        //                    commoditytypied = x.CommodityID
        //                });
        //            }
        //        }

        //        Session["InvoiceExcelData"] = shipmentGridList;

        //        return Json(new
        //        {
        //            success = true,
        //            message = "File processed successfully.",
        //            totalCount,
        //            nonProblematicCount,
        //            problematicCount,
        //            gridData
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = ex.Message });
        //    }
        //}
        [HttpPost]
        public JsonResult UploadInvoiceExcel()
        {
            try
            {
                if (Request.Files.Count == 0)
                    return Json(new { success = false, message = "No file uploaded." });

                var file = Request.Files[0];

                if (file == null || file.ContentLength == 0)
                    return Json(new { success = false, message = "Empty file." });

                string ext = Path.GetExtension(file.FileName).ToLower();

                if (ext != ".xls" && ext != ".xlsx")
                    return Json(new { success = false, message = "Only Excel files allowed." });

                string uploadPath = ConfigurationManager.AppSettings["UploadFilePath"];

                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                string fullPath = Path.Combine(
                    uploadPath,
                    Path.GetFileNameWithoutExtension(file.FileName) + "_" +
                    DateTime.Now.ToString("ddMMyyyyHHmmss") + ext);

                file.SaveAs(fullPath);

                ExcelPackage.License.SetNonCommercialPersonal("WMS");

                DataTable dt = new DataTable();

                using (var package = new ExcelPackage(new FileInfo(fullPath)))
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets["Invoice List"];

                    if (ws == null)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Worksheet 'Invoice List' not found."
                        });
                    }

                    int colCount = ws.Dimension.End.Column;
                    int rowCount = ws.Dimension.End.Row;

                    // Create Columns
                    for (int col = 1; col <= colCount; col++)
                    {
                        dt.Columns.Add(ws.Cells[1, col].Text.Trim());
                    }

                    // Add Rows
                    for (int row = 2; row <= rowCount; row++)
                    {
                        DataRow dr = dt.NewRow();

                        for (int col = 1; col <= colCount; col++)
                        {
                            dr[col - 1] = ws.Cells[row, col].Text.Trim();
                        }

                        dt.Rows.Add(dr);
                    }
                }

                if (dt.Rows.Count == 0)
                    return Json(new { success = false, message = "No rows found in Excel." });

                string[] expectedColumns =
                {
            "INVOICE#","INVOICE VALUE","COMMODITY","NET WEIGHT","QUANTITY",
            "MERGE BOX NO","BRAND","NAME OF CONSIGNEE","DELIVERY ADDRESS","DELIVERY CUSTOMER NAME",
            "TYPE OF DELIVERY","DELIVERY BRANCH","VAULTIN BRANCH","REMARKS"
        };

                if (dt.Columns.Count < expectedColumns.Length)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Some columns are missing in Excel."
                    });
                }

                for (int i = 0; i < expectedColumns.Length; i++)
                {
                    string actualColumn = dt.Columns[i].ColumnName.Trim().ToUpper();

                    if (actualColumn != expectedColumns[i])
                    {
                        return Json(new
                        {
                            success = false,
                            message = $"Column {i + 1} must be '{expectedColumns[i]}'"
                        });
                    }
                }

                var branchList = _shipmentmodel.GetBranchIdsList();

                var validBranchSet = new HashSet<string>(
                    branchList.Select(x => x.branchname.Trim()),
                    StringComparer.OrdinalIgnoreCase
                );

                bool IsValidInvoice(string v) =>
                    Regex.IsMatch(v, @"^[A-Za-z0-9\/\-]+$");

                bool IsOnlyNumeric(string v) =>
                    Regex.IsMatch(v, @"^\d+(\.\d+)?$");

                bool IsValidText(string v) =>
                    Regex.IsMatch(v, @"^[A-Za-z0-9\s\-]+$");

                bool IsValidConsignee(string v) =>
                    Regex.IsMatch(v, @"^[A-Za-z0-9\s\-,\.]+$");

                string N(object v)
                {
                    return v == null || v == DBNull.Value
                        ? ""
                        : v.ToString().Trim();
                }

                var gridData = new List<InvoiceUploadVM>();

                int excelRowNo = 1;

                foreach (DataRow row in dt.Rows)
                {
                    excelRowNo++;

                    try
                    {
                        var vm = new InvoiceUploadVM();
                        var errors = new List<string>();

                        vm.InvoiceNo = N(row["Invoice#"]);

                        if (string.IsNullOrWhiteSpace(vm.InvoiceNo))
                        {
                            errors.Add("Invalid Invoice#");
                        }

                        if (!decimal.TryParse(N(row["Invoice Value"]), out decimal inv))
                        {
                            errors.Add("Invoice Value must be numeric");
                        }
                        else if (inv <= 0)
                        {
                            errors.Add("Invoice Value must be greater than 0");
                        }
                        else
                        {
                            vm.InvoiceValue = inv;
                        }

                        vm.Commodity = N(row["Commodity"]);

                        if (string.IsNullOrEmpty(vm.Commodity))
                            errors.Add("Commodity missing");

                        if (!string.IsNullOrWhiteSpace(N(row["Net Weight"])))
                        {
                            if (!decimal.TryParse(N(row["Net Weight"]), out decimal nw))
                                errors.Add("Net Weight must be numeric");
                            else
                                vm.NetWeight = nw;
                        }

                        vm.MergeBoxNo = N(row["Merge Box No"]);

                        if (!string.IsNullOrEmpty(vm.MergeBoxNo) &&
                            !IsOnlyNumeric(vm.MergeBoxNo))
                        {
                            errors.Add("Merge Box No must be numeric");
                        }

                        if (!int.TryParse(N(row["Quantity"]), out int q))
                        {
                            errors.Add("Quantity must be numeric");
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(vm.MergeBoxNo))
                            {
                                if (q < 0)
                                    errors.Add("Quantity cannot be less than 0");
                            }
                            else
                            {
                                if (q <= 0)
                                    errors.Add("Quantity must be greater than 0");
                            }

                            vm.Quantity = q;
                        }

                        vm.Brand = N(row["Brand"]);

                        if (!string.IsNullOrEmpty(vm.Brand) &&
                            !IsValidText(vm.Brand))
                        {
                            errors.Add("Brand invalid");
                        }

                        vm.NameOfConsignee = N(row["Name of Consignee"]);

                        if (string.IsNullOrEmpty(vm.NameOfConsignee))
                        {
                            errors.Add("Name of Consignee invalid");
                        }

                        vm.DeliveryCustomer = N(row["Delivery Customer Name"]);

                        vm.DeliveryAddress = N(row["Delivery Address"]);

                        if (string.IsNullOrEmpty(vm.DeliveryAddress))
                        {
                            errors.Add("Delivery Address invalid");
                        }

                        vm.TypeOfDelivery = N(row["Type of Delivery"]);

                        if (!IsValidTypeOfDelivery(vm.TypeOfDelivery))
                        {
                            errors.Add("Invalid Type of Delivery");
                        }
                        else
                        {
                            vm.DeliveryBranch = N(row["Delivery Branch"]);
                            vm.VaultInBranch = N(row["VaultIn Branch"]);

                            if (vm.TypeOfDelivery.Equals("Vault",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                if (string.IsNullOrEmpty(vm.VaultInBranch) ||
                                    !validBranchSet.Contains(vm.VaultInBranch))
                                {
                                    errors.Add("Invalid VaultIn Branch");
                                }
                            }
                        }

                        vm.Remarks = N(row["Remarks"]);

                        if (vm.Remarks.Length > 100)
                            errors.Add("Remarks max 100 characters");

                        vm.ErrorMessage = string.Join(" | ", errors);

                        if (!string.IsNullOrEmpty(vm.ErrorMessage))
                        {
                            vm.ErrorMessage =
                                "Row " + excelRowNo + " : " + vm.ErrorMessage;
                        }

                        gridData.Add(vm);
                    }
                    catch (Exception ex)
                    {
                        gridData.Add(new InvoiceUploadVM
                        {
                            ErrorMessage =
                                "Row " + excelRowNo + " : " + ex.Message
                        });
                    }
                }

                var duplicateInvoices = gridData
                    .Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNo))
                    .GroupBy(x => x.InvoiceNo.Trim(),
                        StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

                if (duplicateInvoices.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Duplicate Invoice(s) found: " +
                                  string.Join(", ", duplicateInvoices)
                    });
                }

                var validRows = gridData
                    .Where(x => string.IsNullOrEmpty(x.ErrorMessage))
                    .ToList();

                if (validRows.Any())
                {
                    var dbResult = _shipmentmodel.ValidateInvoiceExcel(validRows);

                    var gridLookup = gridData
                        .Where(x => !string.IsNullOrEmpty(x.InvoiceNo))
                        .ToLookup(x => x.InvoiceNo.Trim(),
                            StringComparer.OrdinalIgnoreCase);

                    foreach (DataRow dr in dbResult.Rows)
                    {
                        string invoiceNo = dr["InvoiceNo"]?.ToString()?.Trim();
                        string dbError = dr["Problem"]?.ToString();

                        Guid commodityId1 = Guid.Empty;

                        var commodityRaw = dr["CommodityID1"]?.ToString()?.Trim();

                        if (!string.IsNullOrEmpty(commodityRaw) &&
                            Guid.TryParse(commodityRaw, out var parsedGuid))
                        {
                            commodityId1 = parsedGuid;
                        }

                        var vaultBranch = dr["VaultingBranchId"]?.ToString();
                        var deliveryBranch = dr["DeliverybranchId"]?.ToString();

                        string branchId = !string.IsNullOrWhiteSpace(vaultBranch)
                            ? vaultBranch
                            : deliveryBranch;

                        dbError = FormatError(dbError);

                        var matchedRows = gridLookup[invoiceNo];

                        foreach (var row in matchedRows)
                        {
                            if (!string.IsNullOrEmpty(dbError))
                            {
                                row.ErrorMessage =
                                    string.IsNullOrEmpty(row.ErrorMessage)
                                    ? dbError
                                    : row.ErrorMessage + " | " + dbError;
                            }

                            row.BranchID = branchId;
                            row.CommodityID = commodityId1;
                            row.NameOfConsignee = dr["ConsigneeName"]?.ToString();
                            row.DeliveryAddress = dr["DeliveryAddress"]?.ToString();
                            row.VaultInBranch = dr["VaultInBranch"]?.ToString();
                            row.Commodity = dr["Commodity"]?.ToString();
                            row.MergeBoxNo = dr["MergeBoxNo"]?.ToString();
                            string vaultBranchId =
                                dr["VaultingBranchId"]?.ToString();

                            string deliveryBranchId =
                                dr["DeliverybranchId"]?.ToString();

                            bool isVault = row.TypeOfDelivery.Equals(
                                "Vault",
                                StringComparison.OrdinalIgnoreCase);

                            row.VaultInBranchId =
                                isVault && !string.IsNullOrWhiteSpace(vaultBranchId)
                                ? vaultBranchId
                                : null;

                            row.DeliveryBranchId =
                                !isVault && !string.IsNullOrWhiteSpace(deliveryBranchId)
                                ? deliveryBranchId
                                : null;

                            row.BranchID =
                                row.VaultInBranchId ?? row.DeliveryBranchId;
                        }
                    }
                }

                int totalCount = gridData.Count;

                int problematicCount = gridData.Count(x =>
                    !string.IsNullOrEmpty(x.ErrorMessage));

                int nonProblematicCount =
                    totalCount - problematicCount;

                var shipmentGridList =
                    new List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>();

                if (problematicCount == 0)
                {
                    foreach (var x in gridData.Where(x =>
                        string.IsNullOrEmpty(x.ErrorMessage)))
                    {
                        shipmentGridList.Add(
                            new ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel
                            {
                                shipmentinvoiceid = Guid.NewGuid(),
                                invoiceno = x.InvoiceNo,
                                invoicevalue = x.InvoiceValue,
                                noofqty = x.Quantity,
                                netweight = x.NetWeight,
                                Typeofdelivery = x.TypeOfDelivery,
                                delivery_customer_name = x.NameOfConsignee,
                                customername = x.DeliveryCustomer,
                                delivery_Address = x.DeliveryAddress,
                                MergeBoxNo = x.MergeBoxNo,
                                VaultInBranch = x.VaultInBranch,
                                Brand = x.Brand,
                                commodity = x.Commodity,
                                DeliveryBranch = x.DeliveryBranch,
                                shipmentInvocecommodityid = x.CommodityID,
                                action = x.ErrorMessage,
                                branchid = x.BranchID,
                                VaultInBranchId =
                                    x.TypeOfDelivery.Equals("Vault",
                                    StringComparison.OrdinalIgnoreCase)
                                    ? x.BranchID
                                    : null,

                                DeliveryBranchId =
                                    !x.TypeOfDelivery.Equals("Vault",
                                    StringComparison.OrdinalIgnoreCase)
                                    ? x.BranchID
                                    : null,

                                commoditytypied = x.CommodityID
                            });
                    }
                }

                Session["InvoiceExcelData"] = shipmentGridList;

                return Json(new
                {
                    success = true,
                    message = "File processed successfully.",
                    totalCount,
                    nonProblematicCount,
                    problematicCount,
                    gridData
                });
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

        public JsonResult GetRichemontShipmentCommodityGroup()
        {
            var coGroup = _shipmentmodel.GetRichemontCommodityGroup();

            return Json(coGroup.Select(c => new { guid = c.guid, description = c.name }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);
        }
        public ActionResult RichemontShipment(string id, string statusId, string Statusname)
        {
            ViewBag.response = id;
            ViewBag.StatusId = statusId;
            ViewBag.StatusName = Statusname;
            ShipmentModel.ShipDetailModel.ShipmentViewmodel md = new ShipmentModel.ShipDetailModel.ShipmentViewmodel();
            DynamicdropdownDOM obj = new DynamicdropdownDOM();


            obj.Tblshipmentcontrollers = obj.Tblshipmentcontrollerss.ToList();
            obj.Tblcarriers = obj.Tblcarrierss.ToList();
            obj.Tblshipmentypes = obj.Tblshipmentypess.ToList();
            obj.ModeTransfers = obj.ModeTransferss.ToList();

            ViewBag.ServiceType = _shipmentmodel.getServiceType();
            ViewBag.Transport = _shipmentmodel.TransportType();
            ViewBag.commodity = GetRichemontShipmentCommodityGroup();
            ViewBag.NetWeightType = _shipmentmodel.GetUnitList();
            ViewBag.RealeseType = _shipmentmodel.GetRealeseOrderType();
            ViewBag.BarType = _shipmentmodel.GetBarList();
            ViewBag.Consignee = _shipmentmodel.GetCustomerList("");
            ViewBag.Currency = _shipmentmodel.GetCurrencyList();
            ViewBag.Finness = _shipmentmodel.GetFinnessList();
            ViewBag.Branch = _shipmentmodel.GetBranchIdsList();
            if (id == "" || id == null)
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse("00000000-0000-0000-0000-000000000000"));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }
            else
            {
                ViewBag.InvoiceListPackingList = _shipmentmodel.GetInvoiceListOfShipment(Guid.Parse(id));
                ViewBag.CommodityListPackingList = _shipmentmodel.GetCommodityListOfShipmentInvoice("", id);
            }

            GetNEWCascadCommodityGroup(null);
            return View(obj);
        }
        public JsonResult GetNEWCascadCommodityGroup(string commoditygroup_Guid)
        {

            if (commoditygroup_Guid != "" && commoditygroup_Guid != null)
            {
                var coGroup = _shipmentmodel.GetNewCommodityType(commoditygroup_Guid).ToList();
                ViewBag.SubCommodityType = coGroup;
                return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }).OrderBy(c => c.description), JsonRequestBehavior.AllowGet);
            }
            else
            {
                var coGroup = _shipmentmodel.GetNEW_CommodityDefault().ToList();
                ViewBag.SubCommodityType = coGroup;
                return Json(coGroup.Select(c => new { guid = c.guid, description = c.description }), JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult MyMultipleInvoicelist_Create([DataSourceRequest] DataSourceRequest request, MultipleInvoiceviewmodel obj)
        {
            return Json(new[] { obj }.ToDataSourceResult(request, ModelState));
        }
        [HttpPost]
        public ActionResult getShipmentRichemontDetailsDOM(string shipmentID)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _shipmentmodel.GetShipmentRichemontDetailForEDITDOM(shipmentID);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                //JsonResult jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                //jsonResult.MaxJsonLength = 8675309;
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult MyMultipleInvoiceGrid_ReadDOM([DataSourceRequest] DataSourceRequest request, string shipmentId)
        {
            var jsonResult = Json(MyInvoicelistDOM(shipmentId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public IEnumerable<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel> MyInvoicelistDOM(string shipmentId)
        {
            var data = _shipmentmodel.getRichemontInvoiceListDataDOM(shipmentId);
            return data;
        }
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        [HttpGet]
        public JsonResult GetRichemontBillingCustomers()
        {
            DataTable dt = _shipmentmodel.GetRichemontBillingCustomers();

            var data = dt.AsEnumerable().Select(r => new
            {
                GUID = r.Field<Guid>("GUID"),
                Customer_Group_Name = r.Field<string>("Customer_Group_Name")
            }).ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult SearchShipmentRichemont(string statusearch, string mawbno, string FromDate, string Todate, string datetype, string branchname, string customername, string docketno, [DataSourceRequest] DataSourceRequest request)
        {
            string branchIds = SessionParam.User_BranchIDs;

            var data = _shipmentmodel.SearchShipmentRichemont(statusearch, mawbno, branchIds, FromDate, Todate, datetype, branchname, customername, docketno);

            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SaveRichemontShipment(ShipmentVM dto)
        {
            bool isAdd = dto.Shipmentid_Guid == Guid.Empty;

            if (dto == null)
            {
                return Json(new
                {
                    retStatus = "Fail",
                    retMessage = "Invalid shipment data."
                });
            }

            List<InvoiceRowDTO> invoiceRows = new List<InvoiceRowDTO>();

            if (dto.InvoiceTable != null && dto.InvoiceTable.Any())
            {
                invoiceRows = dto.InvoiceTable.Select(x => new InvoiceRowDTO
                {
                    shipmentinvoiceid = x.shipmentinvoiceid == Guid.Empty
                        ? Guid.NewGuid()
                        : x.shipmentinvoiceid,
                    InvoiceNo = x.InvoiceNo,
                    InvoiceValue = x.InvoiceValue,
                    noofqty = x.noofqty,
                    NetWeight = x.NetWeight,
                    Commodity = x.Commodity,
                    ConsigneeName = x.ConsigneeName,
                    DeliveryAddress = x.DeliveryAddress,
                    DeliveryCustomer = x.DeliveryCustomer,
                    Typeofdelivery = x.Typeofdelivery,
                    VaultInBranch = x.VaultInBranchId,
                    DeliveryBranch = x.DeliveryBranchId,
                    shipmentInvocecommodityid = x.shipmentInvocecommodityid,
                    CommodityId = x.CommodityId,
                    Brand = x.Brand,
                    MergeBoxNo = x.MergeBoxNo,
                    BranchId = x.BranchId,
                    action = string.IsNullOrEmpty(x.action)
                                ? (isAdd ? "ADD" : "UPDATE")
                                : x.action
                }).ToList();
            }

            else if (Session["InvoiceExcelData"] != null)
            {
                var sessionInvoiceData =
                    Session["InvoiceExcelData"] as List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>;

                if (sessionInvoiceData == null || !sessionInvoiceData.Any())
                {
                    return Json(new
                    {
                        retStatus = "Fail",
                        retMessage = "Invoice data not found. Please upload Excel again."
                    });
                }

                invoiceRows = sessionInvoiceData.Select(x => new InvoiceRowDTO
                {
                    shipmentinvoiceid = x.shipmentinvoiceid == Guid.Empty
                        ? Guid.NewGuid()
                        : x.shipmentinvoiceid,
                    InvoiceNo = x.invoiceno,
                    InvoiceValue = x.invoicevalue,
                    noofqty = x.noofqty,
                    NetWeight = x.netweight,
                    Commodity = x.commodity,
                    DeliveryCustomer = x.customername,
                    ConsigneeName = x.delivery_customer_name,
                    DeliveryAddress = x.delivery_Address,
                    Typeofdelivery = x.Typeofdelivery,
                    VaultInBranch = x.VaultInBranchId,
                    DeliveryBranch = x.DeliveryBranchId,
                    CommodityId = x.commoditytypied,
                    Brand = x.Brand,
                    MergeBoxNo = x.MergeBoxNo,
                    shipmentInvocecommodityid = x.shipmentInvocecommodityid,
                    BranchId = x.branchid,
                    action = "ADD"
                }).ToList();
            }
            else
            {
                return Json(new
                {
                    retStatus = "Fail",
                    retMessage = "No invoice data found."
                });
            }

            ShipmentVM model = new ShipmentVM
            {
                Shipmentid_Guid = dto.Shipmentid_Guid,
                branchid = dto.branchid,
                InvoiceDate = dto.InvoiceDate,
                DateOfReq = dto.DateOfReq,
                Pickup_Address = dto.Pickup_Address,
                pickupdate = dto.pickupdate,
                status = dto.status,
                addedby = dto.addedby,
                remarks = dto.remarks,
                pickupdocketno = dto.pickupdocketno,
                noOfPallets = dto.noOfPallets,
                InvoiceTable = invoiceRows,
                BillToCustomer_Guid = dto.BillToCustomer_Guid,
                invoicetype = dto.invoicetype,
                liablitycoverdby = dto.liablitycoverdby,
                pickupby = dto.pickupby,
                NetWeightUomGuid = dto.NetWeightUomGuid,
                routeno_pickup = dto.routeno_pickup,
                shipper_customer_guid = dto.shipper_customer_guid,
                action = isAdd ? "ADD" : "EDIT"
            };

            var result = _shipmentmodel.SaveRichemontShipment(model);

            return Json(new
            {
                retStatus = result.retStatus,
                retMessage = result.retMessage,
                shipmentGuid = result.shipmentGuid
            });
        }

        private string FormatError(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return message;

            return Regex
                .Replace(message, "(?<=[a-z])([A-Z])", " $1")
                .Trim();
        }

        private bool IsValidTypeOfDelivery(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return false;

            value = value.Trim().ToUpper();

            return value == "DIRECT DELIVERY - OUTSTATION" || value == "DIRECT DELIVERY - WITHINCITY - HOME" || value == "DIRECT DELIVERY - WITHIN CITY - HOME" || value == "VAULT" || value == "DIRECT DELIVERY - WITHINCITY - CUSTOMER" || value == "DIRECT DELIVERY - WITHIN CITY - CUSTOMER";
        }
        [HttpPost]
        public ActionResult DeleteInvoicesFromSession(List<Guid> ids)
        {
            var list = Session["InvoiceExcelData"]
                       as List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>
                       ?? new List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>();

            list = list
                .Where(x => !ids.Contains(x.shipmentinvoiceid))
                .ToList();

            Session["InvoiceExcelData"] = list;

            return Json(new { success = true });
        }
        public ActionResult MyMultipleInvoicelist_Read([DataSourceRequest] DataSourceRequest request)
        {
            var list = Session["InvoiceExcelData"]
                       as List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>
                       ?? new List<ShipmentModel.ShipmentRichemontMultipleInvoiceviewmodel>();

            return Json(list.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult Status_InvoiceRequestRichemont()
        {
            return View("Status_InvoiceRequestRichemont");
        }
        public ActionResult GetInvoiceData(string parentShipmentGuid)
        {
            var data = _shipmentmodel.GetShipmentTrackingDetails(parentShipmentGuid);

            return Json(new
            {
                Data = data,
                Total = data.Count
            }, JsonRequestBehavior.AllowGet);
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
        public ActionResult DeliveryChallan(string deliveryorder_Guid, string parentShipmentGuid)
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
                rptViewer.ServerReport.ReportPath = "/deliveryChallanForRichemont";
                // rptViewer.ServerReport.ReportPath = "/Untitled";
                TempData["ReportId"] = deliveryorder_Guid;
                TempData["ParentShipmentId"] = parentShipmentGuid;
                string ReportId = TempData.Peek("ReportId").ToString();
                string ParentId = TempData.Peek("ParentShipmentId").ToString();
                //string ReportId = "15419203-3E97-4A7C-B4C0-8FEA5311DF90";
                ReportParameter[] Param = new ReportParameter[2];
                Param[0] = new ReportParameter("Combine_Tracking_No", ReportId);
                Param[1] = new ReportParameter("parent_shipment_guid", ParentId);
                rptViewer.ServerReport.SetParameters(Param);
                //rptViewer.ServerReport.Refresh();
                ViewBag.ReportViewer = rptViewer;
                return View();
            }
            catch (Exception ex)
            {
                //Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult SaveShipmentTracking(TrackingShipmentVM model)
        {
            if (model?.TrackingList == null || !model.TrackingList.Any())
            {
                return Json(new
                {
                    retstatus = 1,
                    retvalue = "Tracking list cannot be empty."
                });
            }

            foreach (var item in model.TrackingList)
            {
                var customer = (item.CustomerName ?? "").Trim().ToLower();
                var address = (item.DeliveryAddress ?? "").Trim().ToLower();

                //if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(address))
                //{
                //    return Json(new
                //    {
                //        retstatus = 1,
                //        retvalue = "Delivery Customer and Delivery Address cannot be empty."
                //    });
                //}
                //if (customer == address)
                //{
                //    return Json(new
                //    {
                //        retstatus = 1,
                //        retvalue = $"Delivery Customer and Delivery Address cannot be the same for Invoice: {item.InvoiceNo}"
                //    });
                //}
            }

            var result = _shipmentmodel.SaveShipmentTracking(model);

            return Json(new
            {
                retstatus = result.retStatus,
                retvalue = result.retMessage
            });
        }
        public JsonResult Insert_Ship_document(TblShipmentDocument obj)
        {
            try
            {
                List<TblShipmentDocument> shipfilelist = new List<TblShipmentDocument>();

                HttpFileCollectionBase files = Request.Files;

                var shipmentIdsJson = Request.Form["shipmentIds"];
                var shipmentIds = JsonConvert.DeserializeObject<List<Guid>>(shipmentIdsJson);

                string docTypesNew = Request.Form["docTypes"];
                DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);

                string path = ConfigurationManager.AppSettings["UploadFilePath"];

                foreach (var shipmentId in shipmentIds)
                {
                    _shipmentmodel.ShipmentDocumentLog(shipmentId, Convert.ToInt32(SessionParam.UserID));

                    for (int i = 0; i < files.Count; i++)
                    {
                        HttpPostedFileBase file = files[i];

                        string originalName = Path.GetFileName(file.FileName);
                        string cleanName = Regex.Replace(originalName, "[,/!@#$%&*';():|\\s<>+=^]", "");

                        string uniqueName = Guid.NewGuid() + "_" + cleanName;
                        string fullPath = Path.Combine(path, uniqueName);

                        var filelist = new TblShipmentDocument
                        {
                            filename = cleanName,
                            path = fullPath,
                            remarks = obj.remarks ?? "",
                            shipmentid_Guid = shipmentId,
                            CreatedBy = Convert.ToInt32(SessionParam.UserID),
                            individual_consolidate = obj.individual_consolidate
                        };

                        if (obj.individual_consolidate == "Consolidated")
                        {
                            filelist.document_type = dtdoc.Rows[0].Field<string>(0);
                        }
                        else
                        {
                            filelist.document_type = dtdoc.Rows[i].Field<string>(0);
                        }

                        _shipmentmodel.Insert_Ship_document(filelist);

                        file.SaveAs(fullPath);

                        shipfilelist.Add(new TblShipmentDocument
                        {
                            document_type = filelist.document_type,
                            filename = cleanName,
                            remarks = filelist.remarks,
                            path = fullPath
                        });
                    }
                }

                var jsonResult = Json(shipfilelist, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;

                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetInTransitDetails(string shipmentId)
        {
            try
            {
                Guid id;

                if (!Guid.TryParse(shipmentId, out id))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid ShipmentId"
                    }, JsonRequestBehavior.AllowGet);
                }

                var dt = _shipmentmodel.GetInTransitDetails(id);

                var result = dt.AsEnumerable().Select(row => new
                {
                    ShipmentId = row["ShipmentId"],
                    intransit_status_date = row["intransit_status_date"],
                    vault_status_date = row["vaultindate"],
                    open_status_date = row["open_status_date"],
                    ModeOfTransport = row["ModeOfTransport"],
                    Typeofvehicle = row["TypeOfVehicle"],
                    TruckNumber = row["TruckNumber"],
                    VendorName = row["VendorName"],
                    AirLineName = row["AirLineName"],
                    PickupDocketNo = row["PickupDocketno"],
                    AWBNumber = row["AWBNumber"],
                    AddlCharges = row["AddlCharges"],
                    remarks = row["remarks"],
                    filename = row["filename"],
                    individual_consolidate = row["individual_consolidate"],
                    path = row["path"],
                    DocumentRemarks = row["DocumentRemarks"]
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = result
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetBilltoCustomerList()
        {
            var coGroup = _shipmentmodel.GetBillToCustomerCodeList();

            return Json(coGroup
                .Select(c => new
                {
                    guid = c.guid,
                    Customer_Group_Code = c.Customer_Group_Code
                })
                .OrderBy(c => c.Customer_Group_Code),
                JsonRequestBehavior.AllowGet);
        }
        public ActionResult ShipmentRichemontReportViewer(
            string fromDate,
            string toDate,
            int branchId,
            string customerId)
        {
            try
            {
                string userId = SessionParam.UserID;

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

                IReportServerCredentials irsc =
                    new CustomReportCredentials(un, pw, dm);

                rptViewer.ServerReport.ReportServerCredentials = irsc;

                rptViewer.ServerReport.ReportServerUrl =
                    new Uri(WebConfigurationManager.AppSettings["ReportServerURL"]);

                rptViewer.ServerReport.ReportPath =
                    "/rptRichmountReport_Richmount";

                ReportParameter[] param = new ReportParameter[5];

                param[0] = new ReportParameter("customerid",
                    string.IsNullOrEmpty(customerId) ? "" : customerId);

                param[1] = new ReportParameter("branchid", branchId.ToString());

                param[2] = new ReportParameter("userid", userId.ToString());

                param[3] = new ReportParameter("fromdate", fromDate);

                param[4] = new ReportParameter("todate", toDate);

                rptViewer.ServerReport.SetParameters(param);
                rptViewer.ServerReport.Refresh();

                ViewBag.ReportViewer = rptViewer;

                return View("ShipmentRichemontReportViewer");
            }
            catch (Exception ex)
            {
                return Content(ex.ToString());
            }
        }
        public ActionResult ShipmentRichemontReport()
        {
            return View();
        }
        [HttpPost]
        public JsonResult GetBranchwiseAccessToTrackingRichemont(string shipid)
        {
            var data = _shipmentmodel.GetBranchwiseAccessToTrackingRichemont(shipid);
            var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
    }
}