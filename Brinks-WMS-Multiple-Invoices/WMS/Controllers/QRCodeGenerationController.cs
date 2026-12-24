using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShipmentModel;
using ShipmentBAL;
using Microsoft.Reporting.WebForms;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using WMS.Models;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using ShipmentModel.ShipDetailModel;
using System.Data.OleDb;
using System.Reflection;
using ShipmentModel.Delivery;
using WMS.CustomAuthentication;
using Newtonsoft.Json.Converters;
using log4net;
using System.Net.Mail;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Configuration;
using Microsoft.SqlServer.Server;
using System.Runtime.Remoting.Messaging;
using System.Globalization;


namespace WMS.Controllers
{
    [CustomAuthorizationAttribute]
    public class QRCodeGenerationController : Controller
    {
        private static log4net.ILog Log = LogManager.GetLogger("QRCodeGeneration");

        public DataInfo _dataBal;
        DataInfo _shipmentmodel = new DataInfo();
        DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();

        DataInfo _qrmodel = new DataInfo();
        // GET: QRCodeGeneration
        public ActionResult QRCodeGeneration()
        {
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
            return View();
        }
        [HttpGet]
        public DataSet GetTableCount()
        {
            DeliveryDataInfo _deliverymodel = new DeliveryDataInfo();
            var res = _deliverymodel.GetTableCount();
            return res;
        }
        public ActionResult ShipmentDeal_PalletDetails(string Custodian, string MF, string AP, string Commodity)
        {
            ViewBag.Custodian = Custodian;
            ViewBag.MF = MF;
            ViewBag.AuthorizedParty = AP;
            ViewBag.Commodity = Commodity;
            return View();
        }
        public ActionResult ShipmentDeal_RackDetails(string Custodian, string MF, string AP, string Commodity)
        {
            ViewBag.Custodian = Custodian;
            ViewBag.MF = MF;
            ViewBag.AuthorizedParty = AP;
            ViewBag.Commodity = Commodity;
            return View();
        }
        public ActionResult ShipmentDeal_BarNoDetails(string Custodian, string MF, string AP, string Commodity)
        {
            ViewBag.Custodian = Custodian;
            ViewBag.MF = MF;
            ViewBag.AuthorizedParty = AP;
            ViewBag.Commodity = Commodity;
            return View();
        }
        public ActionResult GenerateQRCode(string Custodian, string MF, string AP, string Commodity, string QRList)
        {
            ViewBag.Custodian = Custodian;
            ViewBag.MF = MF;
            ViewBag.AuthorizedParty = AP;
            ViewBag.Commodity = Commodity;
            List<string> QRDataList = JsonConvert.DeserializeObject<List<string>>(QRList);
            ViewBag.QRValueList = QRDataList;

            return View();
        }
        //public ActionResult GenerateQRCodeForPalletBox(string QrCodeViewList)
        //{

        //    List<string> QRViewList = JsonConvert.DeserializeObject<List<string>>(QrCodeViewList);
        //    ViewBag.QRCodeViewList = QRViewList;
        //    return View();
        //}
        //public ActionResult GenerateQRCodeForRack(string QrList)
        //{

        //    List<string> QRrackDataList = JsonConvert.DeserializeObject<List<string>>(QrList);
        //    ViewBag.QRRackList = QRrackDataList;
        //    return View();
        //}
        public ActionResult GenerateQRCodeForRack(string QrList)
        {
            List<string> QRrackDataList = JsonConvert.DeserializeObject<List<string>>(QrList);
            List<string> encryptedQRValueList = new List<string>();
            //List<string> debugInfo = new List<string>();

            foreach (var qrValue in QRrackDataList)
            {
                var parts = qrValue.Split('/');
                var dataObject = new
                {
                    Data = new
                    {
                        ShipmentId = parts[0].Split(':').Length > 1 ? parts[0].Split(':')[1] : "",
                        RackId = parts[1].Split(':').Length > 1 ? parts[1].Split(':')[1] : "",
                        RackNo = parts.Length > 2 ? parts[2] : "",
                        NoOfPallet = parts.Length > 3 ? parts[3] : "",
                        NoOfBars = parts.Length > 4 ? parts[4] : ""
                    }
                };

                var jsonString = JsonConvert.SerializeObject(dataObject);
                var encryptedString = EncryptionHelper.Encrypt(jsonString);
                encryptedQRValueList.Add(encryptedString);

                //var decryptedString = EncryptionHelper.Decrypt(encryptedString);
                //debugInfo.Add($"Original: {jsonString}");
                //debugInfo.Add($"Encrypted: {encryptedString}");
                //debugInfo.Add($"Decrypted: {decryptedString}");
                //debugInfo.Add($"Original matches decrypted: {jsonString == decryptedString}");
                //debugInfo.Add("---");

            }

            ViewBag.EncryptedQRValueList = encryptedQRValueList;
            ViewBag.OriginalQRRackList = QRrackDataList;
            //ViewBag.DebugInfo = debugInfo;
            return View();
        }
        public ActionResult GenerateQRCodeForPalletBox(string QrCodeViewList)
        {

            List<string> QRViewList = JsonConvert.DeserializeObject<List<string>>(QrCodeViewList);
            List<string> encryptedQRValueList = new List<string>();

            foreach (var qrValue in QRViewList)
            {
                var parts = qrValue.Split('/');
                var dataObject = new
                {
                    Data = new
                    {
                        ShipmentId = parts[0].Split(':').Length > 1 ? parts[0].Split(':')[1] : "",
                        RackId = parts[1].Split(':').Length > 1 ? parts[1].Split(':')[1] : "",
                        PalletId = parts[2].Split(':').Length > 1 ? parts[2].Split(':')[1] : "",
                        RackNo = parts.Length > 3 ? parts[3] : "",
                        PalletNo = parts.Length > 4 ? parts[4] : ""
                    }
                };

                var jsonString = JsonConvert.SerializeObject(dataObject);
                var encryptedString = EncryptionHelper.Encrypt(jsonString);
                encryptedQRValueList.Add(encryptedString);

            }

            ViewBag.EncryptedQRValueList = encryptedQRValueList;
            ViewBag.OriginalQRRackList = QRViewList;
            return View();

        }
        //DealOut

        public ActionResult ShipmentDealCreation(string DealId)
        {
            ViewBag.response = DealId;

            return View();
        }
        public JsonResult InsertShipmentDealOut(ShipmentModel.ShipmentDealDetailModel shipmentDealout)
        {
            try
            {

                ShipmentModel.ShipmentDealOutModel shipobj = new ShipmentModel.ShipmentDealOutModel();

                string shipmentdealoutid = shipmentDealout.shipmentdealoutid;
                if (!string.IsNullOrEmpty(shipmentDealout.commodity))
                {
                    shipobj.commodity = new Guid(shipmentDealout.commodity);
                }
                else
                {
                    shipobj.commodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Custodian))
                {
                    shipobj.Custodian = new Guid(shipmentDealout.Custodian);
                }
                else
                {
                    shipobj.Custodian = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Mutualfund))
                {
                    shipobj.Mutualfund = new Guid(shipmentDealout.Mutualfund);
                }
                else
                {
                    shipobj.Mutualfund = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.SubCommodity))
                {
                    shipobj.SubCommodity = new Guid(shipmentDealout.SubCommodity);
                }
                else
                {
                    shipobj.SubCommodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealout.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                string res = "";
                shipobj.branch = shipmentDealout.branch;
                shipobj.Dealqty = shipmentDealout.Dealqty;
                shipobj.Deatweight = shipmentDealout.Deatweight;
                shipobj.Dealrefno = shipmentDealout.Dealrefno;
                shipobj.remarks = shipmentDealout.remarks;
                shipobj.VTInRefeNo = shipmentDealout.VTInRefeNo;
                shipobj.statusid = "12";

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.action = "NEW";
                shipobj.clickButton = "NEXT";

                var data = _shipmentmodel.Insert_SaveDarftShipmentDealOut(shipmentdealoutid, shipobj.commodity, shipobj.Custodian, shipobj.SubCommodity, shipobj.DealDate, shipobj.branch, shipobj.Dealqty, shipobj.Deatweight, shipobj.Dealrefno, shipobj.remarks, shipobj.statusid, shipobj.clickButton, shipobj.Authrizeparty, shipobj.VTInRefeNo);


                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult UpdateShipmentDealOut(ShipmentModel.ShipmentDealDetailModel shipmentDealout)
        {
            try
            {

                ShipmentModel.ShipmentDealOutModel shipobj = new ShipmentModel.ShipmentDealOutModel();

                string shipmentdealoutid = shipmentDealout.shipmentdealoutid;//Request.Form["shipmentdealoutid"];
                if (!string.IsNullOrEmpty(shipmentDealout.commodity))
                {
                    shipobj.commodity = new Guid(shipmentDealout.commodity);
                }
                else
                {
                    shipobj.commodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Custodian))
                {
                    shipobj.Custodian = new Guid(shipmentDealout.Custodian);
                }
                else
                {
                    shipobj.Custodian = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Mutualfund))
                {
                    shipobj.Mutualfund = new Guid(shipmentDealout.Mutualfund);
                }
                else
                {
                    shipobj.Mutualfund = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.SubCommodity))
                {
                    shipobj.SubCommodity = new Guid(shipmentDealout.SubCommodity);
                }
                else
                {
                    shipobj.SubCommodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealout.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                string res = "";
                shipobj.branch = shipmentDealout.branch;
                shipobj.Dealqty = shipmentDealout.Dealqty;
                shipobj.Deatweight = shipmentDealout.Deatweight;
                shipobj.Dealrefno = shipmentDealout.Dealrefno;
                shipobj.remarks = shipmentDealout.remarks;
                shipobj.statusid = "12";
                shipobj.VTInRefeNo = shipmentDealout.VTInRefeNo;
                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.action = "Update";
                shipobj.clickButton = "NEXT";

                var data = _shipmentmodel.Update_SaveDarftShipmentDealOut(shipmentdealoutid, shipobj.commodity, shipobj.Custodian, shipobj.SubCommodity, shipobj.DealDate, shipobj.branch, shipobj.Dealqty, shipobj.Deatweight, shipobj.Dealrefno, shipobj.remarks, shipobj.statusid, shipobj.clickButton, shipobj.Authrizeparty,shipobj.VTInRefeNo);


                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult MultipleShipmentDealOutPackinglist([DataSourceRequest] DataSourceRequest request, string shipmentId, string Quantity, string dealoutid, string AddEdit)
        {
            var jsonResult = Json(ShipmentDealOutPackinglist(shipmentId, Quantity, dealoutid, AddEdit).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public IEnumerable<ShipmentModel.ShipmentDealPackinglistModel> ShipmentDealOutPackinglist(string shipmentId, string Quantity, string dealoutid, string AddEdit)
        {
            var data = _shipmentmodel.GetShipmentDealOutPackinglist(shipmentId, Quantity, dealoutid, AddEdit);
            return data;
        }

        public JsonResult Insert_packingListDetailsETFDealout()
        {
            try
            {
                var header = Request.Form["Header"];
                var Etfshipmentid = Request.Form["Etfshipmentid"];
                var rdoPackingListUpld = Request.Form["PackingListUpload"];
                DataTable DataTable = JsonConvert.DeserializeObject<DataTable>(header);
                DataRow DataRow = DataTable.Rows[0];
                string shipmentid = DataRow["shipmentid_Guid"].ToString();

                var dataa = Request.Form["data"];
                List<string> guidStrings = JsonConvert.DeserializeObject<List<string>>(dataa);

                List<ShipmentDealOutPackinglistModel> obj = guidStrings.Select(guid => new ShipmentDealOutPackinglistModel
                {
                    Packinglist_Guid = guid
                }).ToList();

                if (obj != null)
                {
                    var dt = _shipmentmodel.CreateDataTable(obj);
                    var result = _shipmentmodel.insetPackingListDealoutData(dt, Etfshipmentid, shipmentid, Convert.ToInt16(SessionParam.UserID), rdoPackingListUpld);

                    if (result != null && result.ContainsKey("retStatus") && result.ContainsKey("retMessage"))
                    {
                        var status = result["retStatus"];
                        var message = result["retMessage"];
                        return Json(new { status, message }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                    }
                }

                return Json(new { status = "Failed", message = "No data processed" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = "Exception", message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



        //public JsonResult UploadDealDocsDealOut(DO_DocumentUpload obj)
        //{
        //    try
        //    {
        //        ShipmentModel.DealDocUploadModel filelist = new DealDocUploadModel();
        //        List<ShipmentModel.DealDocUploadModel> flist = new List<ShipmentModel.DealDocUploadModel>();
        //        string path = ConfigurationManager.AppSettings["UploadFilePath"];
        //        var shipmentdealoutId = Request.Form["shipmentdealoutId"];
        //        string FileName = "Consolidated";
        //        string fileextension = "";
        //        string fname;
        //        HttpFileCollectionBase files = Request.Files;
        //        var documentname = "";
        //        //string docTypesNew = Request.Form["docTypes"];
        //        //DataTable dtdoc = JsonConvert.DeserializeObject<DataTable>(docTypesNew);
        //        for (int i = 0; i < files.Count; i++)
        //        {
        //            HttpPostedFileBase file = files[i];
        //            if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
        //            {
        //                string[] testfiles = file.FileName.Split(new char[] { '\\' });
        //                fname = testfiles[testfiles.Length - 1];
        //            }
        //            else
        //            {
        //                fileextension = file.FileName;
        //                fname = file.FileName;
        //                FileName = file.FileName;
        //            }
        //            string name = fname;
        //            name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

        //            fname = name;
        //            FileName = name;

        //            string UpdatedFileName = fname;

        //            fname = Path.Combine(path, fname);
        //            filelist.filename = FileName;
        //            filelist.path = fname;



        //            filelist.Deal_Guid = (System.Guid)(obj.DeliveryOrder_Guid);
        //            int addedby = Convert.ToInt32(SessionParam.UserID);
        //            var res = _shipmentmodel.UploadDealDocsDealOut(shipmentdealoutId, path, documentname, FileName, addedby);
        //            file.SaveAs(fname);
        //            flist.Add(new DealDocUploadModel
        //            {
        //                filename = filelist.filename,
        //                //filename = UpdatedFileName,
        //                remarks = filelist.remarks
        //            });
        //        }
        //        var ress = JsonConvert.SerializeObject(flist);
        //        //return Json(ress, JsonRequestBehavior.AllowGet);
        //        var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;

        //        //return 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
        //    }



        //}

        public JsonResult UploadDealDocsDealOut(DO_DocumentUpload obj)
        {
            try
            {
                List<ShipmentModel.DealDocUploadModel> flist = new List<ShipmentModel.DealDocUploadModel>();
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                var shipmentdealoutId = Request.Form["shipmentdealoutId"];
                HttpFileCollectionBase files = Request.Files;

                if (files.Count > 0)
                {
                    for (int i = 0; i < files.Count; i++)
                    {
                        HttpPostedFileBase file = files[i];
                        string fname;
                        string FileName = "Consolidated";
                        string fileextension = "";

                        if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                        {
                            string[] testfiles = file.FileName.Split(new char[] { '\\' });
                            fname = testfiles[testfiles.Length - 1];
                        }
                        else
                        {
                            fileextension = Path.GetExtension(file.FileName);
                            fname = Path.GetFileNameWithoutExtension(file.FileName);
                            FileName = file.FileName;
                        }

                        string name = fname;
                        name = Regex.Replace(name, "[,/!@#$%&*';():|\\s<>+=^]", "");

                        string UpdatedFileName = name + fileextension;
                        string filePath = Path.Combine(path, UpdatedFileName);

                        file.SaveAs(filePath);

                        // Save the details to the database or perform other processing
                        int addedby = Convert.ToInt32(SessionParam.UserID);
                        var res = _shipmentmodel.UploadDealDocsDealOut(shipmentdealoutId, path, file.FileName, FileName, addedby);

                        if (res != null && res.ContainsKey("documentid"))
                        {
                            long documentid = long.Parse(res["documentid"]);

                            flist.Add(new DealDocUploadModel
                            {
                                filename = UpdatedFileName,
                                path = filePath,
                                documentid = documentid
                            });
                        }
                    }

                    var ress = JsonConvert.SerializeObject(flist);
                    var jsonResult = Json(ress, JsonRequestBehavior.AllowGet);
                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                else
                {
                    return Json(new { success = false, message = "No files uploaded" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult InsertShipmentDealOutSaveDraft(ShipmentModel.ShipmentDealDetailModel shipmentDealout)
        {
            try
            {

                ShipmentModel.ShipmentDealOutModel shipobj = new ShipmentModel.ShipmentDealOutModel();

                string shipperid = Request.Form["shipperid"];
                if (!string.IsNullOrEmpty(shipmentDealout.commodity))
                {
                    shipobj.commodity = new Guid(shipmentDealout.commodity);
                }
                else
                {
                    shipobj.commodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Custodian))
                {
                    shipobj.Custodian = new Guid(shipmentDealout.Custodian);
                }
                else
                {
                    shipobj.Custodian = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Mutualfund))
                {
                    shipobj.Mutualfund = new Guid(shipmentDealout.Mutualfund);
                }
                else
                {
                    shipobj.Mutualfund = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.SubCommodity))
                {
                    shipobj.SubCommodity = new Guid(shipmentDealout.SubCommodity);
                }
                else
                {
                    shipobj.SubCommodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealout.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                string res = "";
                shipobj.branch = shipmentDealout.branch;
                shipobj.Dealqty = shipmentDealout.Dealqty;
                shipobj.Deatweight = shipmentDealout.Deatweight;
                shipobj.Dealrefno = shipmentDealout.Dealrefno;
                shipobj.remarks = shipmentDealout.remarks;
                shipobj.VTInRefeNo = shipmentDealout.VTInRefeNo;
                shipobj.statusid = "12";
                shipobj.shipmentdealoutid = shipmentDealout.shipmentdealoutid;

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.action = "NEW";
                shipobj.clickButton = "SaveasDraft";

                var data = _shipmentmodel.Insert_SaveDarftShipmentDealOut(shipobj.shipmentdealoutid, shipobj.commodity, shipobj.Custodian, shipobj.SubCommodity, shipobj.DealDate, shipobj.branch, shipobj.Dealqty, shipobj.Deatweight, shipobj.Dealrefno, shipobj.remarks, shipobj.statusid, shipobj.clickButton, shipobj.Authrizeparty, shipobj.VTInRefeNo);


                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult InsertShipmentDealOutSubmitRequest(ShipmentModel.ShipmentDealDetailModel shipmentDealout)
        {
            try
            {

                ShipmentModel.ShipmentDealOutModel shipobj = new ShipmentModel.ShipmentDealOutModel();


                if (!string.IsNullOrEmpty(shipmentDealout.commodity))
                {
                    shipobj.commodity = new Guid(shipmentDealout.commodity);
                }
                else
                {
                    shipobj.commodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Custodian))
                {
                    shipobj.Custodian = new Guid(shipmentDealout.Custodian);
                }
                else
                {
                    shipobj.Custodian = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Mutualfund))
                {
                    shipobj.Mutualfund = new Guid(shipmentDealout.Mutualfund);
                }
                else
                {
                    shipobj.Mutualfund = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.SubCommodity))
                {
                    shipobj.SubCommodity = new Guid(shipmentDealout.SubCommodity);
                }
                else
                {
                    shipobj.SubCommodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealout.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                string res = "";
                shipobj.branch = shipmentDealout.branch;
                shipobj.Dealqty = shipmentDealout.Dealqty;
                shipobj.Deatweight = shipmentDealout.Deatweight;
                shipobj.Dealrefno = shipmentDealout.Dealrefno;
                shipobj.remarks = shipmentDealout.remarks;
                shipobj.VTInRefeNo = shipmentDealout.VTInRefeNo;
                shipobj.statusid = "13";
                shipobj.shipmentdealoutid = shipmentDealout.shipmentdealoutid;

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.action = "NEW";
                shipobj.clickButton = "SubmitRequest";

                var data = _shipmentmodel.Insert_SaveDarftShipmentDealOut(shipobj.shipmentdealoutid, shipobj.commodity, shipobj.Custodian, shipobj.SubCommodity, shipobj.DealDate, shipobj.branch, shipobj.Dealqty, shipobj.Deatweight, shipobj.Dealrefno, shipobj.remarks, shipobj.statusid, shipobj.clickButton, shipobj.Authrizeparty, shipobj.VTInRefeNo);


                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult InsertShipmentDealOutApproved(ShipmentModel.ShipmentDealDetailModel shipmentDealout)
        {
            try
            {

                ShipmentModel.ShipmentDealOutModel shipobj = new ShipmentModel.ShipmentDealOutModel();

                string shipperid = Request.Form["shipperid"];
                if (!string.IsNullOrEmpty(shipmentDealout.commodity))
                {
                    shipobj.commodity = new Guid(shipmentDealout.commodity);
                }
                else
                {
                    shipobj.commodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Custodian))
                {
                    shipobj.Custodian = new Guid(shipmentDealout.Custodian);
                }
                else
                {
                    shipobj.Custodian = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.Mutualfund))
                {
                    shipobj.Mutualfund = new Guid(shipmentDealout.Mutualfund);
                }
                else
                {
                    shipobj.Mutualfund = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.SubCommodity))
                {
                    shipobj.SubCommodity = new Guid(shipmentDealout.SubCommodity);
                }
                else
                {
                    shipobj.SubCommodity = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.AutorizeParty))
                {
                    shipobj.Authrizeparty = new Guid(shipmentDealout.AutorizeParty);
                }
                else
                {
                    shipobj.Authrizeparty = new Guid("00000000-0000-0000-0000-000000000000");
                }
                if (!string.IsNullOrEmpty(shipmentDealout.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealout.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                string res = "";
                shipobj.branch = shipmentDealout.branch;
                shipobj.Dealqty = shipmentDealout.Dealqty;
                shipobj.Deatweight = shipmentDealout.Deatweight;
                shipobj.Dealrefno = shipmentDealout.Dealrefno;
                shipobj.remarks = shipmentDealout.remarks;
                shipobj.VTInRefeNo = shipmentDealout.VTInRefeNo;
                shipobj.statusid = "14";

                shipobj.shipmentdealoutid = shipmentDealout.shipmentdealoutid;

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);
                shipobj.action = "NEW";
                shipobj.clickButton = "SubmitApproved";

                var data = _shipmentmodel.Insert_SaveDarftShipmentDealOut(shipobj.shipmentdealoutid, shipobj.commodity, shipobj.Custodian, shipobj.SubCommodity, shipobj.DealDate, shipobj.branch, shipobj.Dealqty, shipobj.Deatweight, shipobj.Dealrefno, shipobj.remarks, shipobj.statusid, shipobj.clickButton, shipobj.Authrizeparty, shipobj.VTInRefeNo);


                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult SearchDealOutDetails(ShipmentDealOutModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                if (obj.FromDate != "" && obj.FromDate != null)
                {
                    DateTime dt = Convert.ToDateTime(obj.FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.FromDate = dt.ToString("MM/dd/yyyy");
                }
                if (obj.Todate != "" && obj.Todate != null)
                {
                    DateTime dt = Convert.ToDateTime(obj.Todate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.Todate = dt.ToString("MM/dd/yyyy");
                }

                var data = _shipmentmodel.GetDealInDataETF(obj);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public JsonResult DealOutapproved(string shipmentdealoutid, string dealoutID, string qty, string weight)
        {
            try
            {
                var data = _shipmentmodel.DealOutapproved(shipmentdealoutid, dealoutID, qty, weight, Convert.ToInt16(SessionParam.UserID));
                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }

        }
        public JsonResult GetMutualFund_Dealout(string branchId, Guid custodianId, Guid? commodityId)
        {
            try
            {
                Guid commodityIdValue = commodityId ?? Guid.Empty;
                var coGroup = _shipmentmodel.GetMutualFundList_Dealout(branchId, custodianId, commodityIdValue);
                var result = coGroup.Select(c => new
                {
                    guid = c.guid,
                    MutualFund_Code = c.MutualFund_Code,
                    MutualFund_Name = c.MutualFund_Name,
                    etfavailableweight = c.etfavailableweight,
                    etfavailableqty = c.etfavailableqty
                })
                .OrderBy(c => c.MutualFund_Name)
                .ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error in GetMutualFund_Dealout: " + ex.Message);
                return new JsonResult
                {
                    Data = new { success = false, message = "Internal Server Error" },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
        }

        public FileResult DealOut_Download(string Filename)
        {
            try
            {
                string path = ConfigurationManager.AppSettings["UploadFilePath"];
                return File(new FileStream(path + "\\" + Filename, FileMode.Open), "multipart/form-data", Filename);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }
        public ActionResult getShipmentDetailsDealOut(string shipmentID)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = _shipmentmodel.GetShipmentDetailForEDITDealOut(shipmentID);
                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);

            }
        }
        public JsonResult DealOutCancel(string shipmentdealoutid, string dealoutID, string qty, string weight)
        {
            try
            {
                var data = _shipmentmodel.DealOutCancel(shipmentdealoutid, dealoutID, qty, weight, Convert.ToInt16(SessionParam.UserID));
                if (data != null && data.ContainsKey("retStatus") && data.ContainsKey("retMessage"))
                {
                    var status = data["retStatus"];
                    var message = data["retMessage"];
                    var GUID = data["RetShipmentGuid"];
                    return Json(new { status, message, GUID }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { status = "Failed", message = "Unexpected error occurred" }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }

        }
        /// <summary>
        /// Shipment Deal In 
        /// </summary>
        /// <returns></returns>

        public JsonResult QRMutualFund()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblQRMutualFund();
                return Json(coGroup.Select(c => new { guid = c.guid, MutualFund_Code = c.MutualFund_Code, MutualFund_Name = c.MutualFund_Name }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public JsonResult GetCustDetails()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblCust();
                var jsonResult = Json(coGroup.Select(c => new { Guid = c.Guid, Custodian_Code = c.Custodian_Code, Custodian_Name = c.Custodian_Name }).OrderBy(c => c.Custodian_Name), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        [HttpPost]
        public JsonResult SearchDealInDetails(DealInSearch obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                if (obj.FromDate != "" && obj.FromDate != null)
                {
                    DateTime dt = Convert.ToDateTime(obj.FromDate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.FromDate = dt.ToString("MM/dd/yyyy");
                }
                if (obj.Todate != "" && obj.Todate != null)
                {
                    DateTime dt = Convert.ToDateTime(obj.Todate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
                    obj.Todate = dt.ToString("MM/dd/yyyy");
                }

                var data = _shipmentmodel.GetSerachDealIn(obj);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }


        [HttpPost]
        public JsonResult ApprovedDealIn()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId;

                if (string.IsNullOrEmpty(DealInId1))
                {
                    DealInId = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    DealInId = Guid.Parse(DealInId1);
                }

                string ETFShipmentId1 = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId;

                if (string.IsNullOrEmpty(ETFShipmentId1))
                {
                    ETFShipmentId = Guid.Parse("7F7BDBB0-9CD4-4D08-BF75-EEDB9E8C8AF3");
                }
                else
                {
                    ETFShipmentId = Guid.Parse(ETFShipmentId1);
                }

                string Qty1 = Request.Form["Qty"];
                int Qty = int.Parse(Qty1);

                string Weight = Request.Form["Weight"];

                string StatusId1 = Request.Form["StatusId"];
                int StatusId = int.Parse(StatusId1);

                string ActionButton = Request.Form["ActionButton"];

                var Data = _shipmentmodel.ApprovedDealIn_ETF(DealInId, ETFShipmentId, Qty, Weight, StatusId, ActionButton);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }

        public ActionResult GetBranchForETF([DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetBranchForDealInETF().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }
        public IEnumerable<BranchList_ViewModel> GetBranchForDealInETF()
        {
            string branchId = SessionParam.User_BranchIDs;
            var list = _shipmentmodel.GetBranchDetailDealInETF(branchId);
            return list;
        }

        //public JsonResult Insert_DealInETF()
        //{
        //    try
        //    {
        //        string DealInId_Edit1 = Request.Form["DealInId_Edit"];
        //        Guid DealInId_Edit;

        //        if (string.IsNullOrEmpty(DealInId_Edit1))
        //        {
        //            DealInId_Edit = Guid.Parse("00000000-0000-0000-0000-000000000000");
        //        }
        //        else
        //        {
        //            DealInId_Edit = Guid.Parse(DealInId_Edit1);
        //        }
        //        string ETFShipId1 = Request.Form["ETFShipId"];
        //        Guid ETFShipId;

        //        if (string.IsNullOrEmpty(ETFShipId1))
        //        {
        //            ETFShipId = Guid.Parse("7F7BDBB0-9CD4-4D08-BF75-EEDB9E8C8AF3");
        //        }
        //        else
        //        {
        //            ETFShipId = Guid.Parse(ETFShipId1);
        //        }


        //        string AuthorizePartyID1 = Request.Form["AuthorizePartyID"];
        //        Guid AuthorizePartyID;
        //        if (string.IsNullOrEmpty(AuthorizePartyID1))
        //        {
        //            AuthorizePartyID = Guid.Empty;
        //        }
        //        else
        //        {
        //            AuthorizePartyID = Guid.Parse(AuthorizePartyID1);
        //        }

        //        string DealReferenceNo = Request.Form["DealReferenceNo"];
        //        string qty1 = Request.Form["qty"];
        //        int qty = int.Parse(qty1);
        //        string Weight = Request.Form["weight"];
        //        int statusid = Convert.ToInt32(Request.Form["statusid"]);

        //        string ActionBtn = Request.Form["Action"];
        //        string DONumber = Request.Form["DoNumber"];
        //        string Remarks = Request.Form["Remarks"];
        //        string DealInDate = Request.Form["DealIndate"];
        //        DateTime parsedDate = DateTime.ParseExact(DealInDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
        //        string formattedDate = parsedDate.ToString("MM-dd-yyyy");

        //        var result = _shipmentmodel.Insert_DealIn_ETF(DealInId_Edit, ETFShipId, formattedDate, DealReferenceNo, AuthorizePartyID, qty, Weight, statusid, ActionBtn, Remarks, DONumber);
        //        var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
        //        jsonResult.MaxJsonLength = int.MaxValue;
        //        return jsonResult;

        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.SendErrorToText(ex);
        //        return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
        //    }
        //}

        public JsonResult Insert_DealInETF(ShipmentModel.ListEtf shipmentDealModel)
        {
            ShipmentModel.DealInDetailModel shipobj = new ShipmentModel.DealInDetailModel();
            try
            {
                if (!string.IsNullOrEmpty(shipmentDealModel.DealId))
                {
                    shipobj.DealId = new Guid(shipmentDealModel.DealId);
                }
                else
                {
                    shipobj.DealId = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipmentDealModel.ETFShipmentId))
                {
                    shipobj.ETFShipmentId = new Guid(shipmentDealModel.ETFShipmentId);
                }
                else
                {
                    shipobj.ETFShipmentId = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipmentDealModel.AutorizeParty))
                {
                    shipobj.AutorizeParty = new Guid(shipmentDealModel.AutorizeParty);
                }
                else
                {
                    shipobj.AutorizeParty = new Guid("00000000-0000-0000-0000-000000000000");
                }

                if (!string.IsNullOrEmpty(shipmentDealModel.DealDate))
                {
                    DateTime dtdealdate = DateTime.ParseExact(shipmentDealModel.DealDate, "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    shipobj.DealDate = dtdealdate.ToString("MM'/'dd'/'yyyy");
                }
                else
                {
                    shipobj.DealDate = "";
                }

                shipobj.remarks = shipmentDealModel.remarks;
                shipobj.Dealqty = shipmentDealModel.Dealqty;
                shipobj.Dealweight = shipmentDealModel.Dealweight;
                shipobj.DONumber = shipmentDealModel.DONumber;
                shipobj.statusid = shipmentDealModel.statusid;
                shipobj.Action = shipmentDealModel.Action;
                shipobj.RefNo = shipmentDealModel.RefNo;

                shipobj.addedby = Convert.ToInt32(SessionParam.UserID);


                var result = _shipmentmodel.Insert_DealIn_ETF(shipobj.DealId, shipobj.ETFShipmentId, shipobj.DealDate, shipobj.RefNo, shipobj.AutorizeParty, shipobj.Dealqty, shipobj.Dealweight, shipobj.statusid, shipobj.Action, shipobj.remarks, shipobj.DONumber);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult ETFDealInPackingListBar()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId = Guid.Parse(DealInId1);
                string ETFShipmentId1 = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId = Guid.Parse(ETFShipmentId1);

                string ETFBarPackingListDealIn = Request.Form["PackingListETFDealInBar"];
                List<ShipmentModel.ETFBarPackingListGrid> RT = JsonConvert.DeserializeObject<List<ShipmentModel.ETFBarPackingListGrid>>(ETFBarPackingListDealIn);

                System.Diagnostics.Debug.WriteLine($"Received DealInId: {DealInId}");
                System.Diagnostics.Debug.WriteLine($"Received ETFShipmentId: {ETFShipmentId}");
                System.Diagnostics.Debug.WriteLine($"Received PackingListETFDealInBar: {ETFBarPackingListDealIn}");

                var EtfDealInBar = _shipmentmodel.CreateDataTable(RT);

                System.Diagnostics.Debug.WriteLine($"Created DataTable row count: {EtfDealInBar.Rows.Count}");

                var result = _shipmentmodel.InserDealInBar(DealInId, ETFShipmentId, EtfDealInBar);

                System.Diagnostics.Debug.WriteLine($"Insert result: {JsonConvert.SerializeObject(result)}");

                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        //public ActionResult UploadDealDocs()
        //{
        //    try
        //    {
        //        List<ShipmentModel.DealInDocUploadModel> flist = new List<ShipmentModel.DealInDocUploadModel>();
        //        if (Request.Files.Count > 0)
        //        {
        //            var file = Request.Files[0];
        //            var dealInId = new Guid(Request.Form["DealInId"]);
        //            string dealDate = Request.Form["DealDate"];
        //            string uploadPath = ConfigurationManager.AppSettings["UploadFilePath"];
        //            string dateFolderName = dealDate;
        //            string fullPath = Path.Combine(uploadPath, dateFolderName);

        //            if (!Directory.Exists(fullPath))
        //            {
        //                Directory.CreateDirectory(fullPath);
        //            }

        //            string fileName = Path.GetFileName(file.FileName);
        //            string filePath = Path.Combine(fullPath, fileName);
        //            file.SaveAs(filePath);

        //            var document = new DealInDeocumentETF
        //            {
        //                DealInId = dealInId,
        //                DocumentName = "Consolidated",
        //                Path = fullPath,
        //                FileName = fileName
        //            };

        //            var result = _shipmentmodel.InsertDealInDocument(document);

        //            flist.Add(new DealInDocUploadModel
        //            {
        //                filename = fileName
        //            });
        //        }

        //        return Json(new { success = true, message = "File uploaded successfully", data = flist });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Error: " + ex.Message });
        //    }
        //}

        public ActionResult UploadDealDocs()
        {
            try
            {
                List<ShipmentModel.DealInDocUploadModel> flist = new List<ShipmentModel.DealInDocUploadModel>();
                if (Request.Files.Count > 0)
                {
                    var dealInId = new Guid(Request.Form["DealInId"]);
                    string dealDate = Request.Form["DealDate"];
                    string uploadPath = ConfigurationManager.AppSettings["UploadFilePath"];
                    string dateFolderName = dealDate;
                    string fullPath = Path.Combine(uploadPath, dateFolderName);
                    if (!Directory.Exists(fullPath))
                    {
                        Directory.CreateDirectory(fullPath);
                    }

                    for (int i = 0; i < Request.Files.Count; i++)
                    {
                        var file = Request.Files[i];
                        if (file != null && file.ContentLength > 0)
                        {
                            string fileName = Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(fullPath, fileName);
                            file.SaveAs(filePath);

                            // Prepare document object and insert it into the database
                            var document = new DealInDeocumentETF
                            {
                                DealInId = dealInId,
                                DocumentName = "Consolidated",
                                Path = fullPath,
                                FileName = fileName
                            };

                            // Capture the inserted documentid from the database
                            var result = _shipmentmodel.InsertDealInDocument(document);

                            // Check if result contains the documentid
                            if (result != null && result.ContainsKey("documentid"))
                            {
                                long documentid = long.Parse(result["documentid"]);

                                // Add file details including the documentid to the list
                                flist.Add(new DealInDocUploadModel
                                {
                                    documentid = documentid, // Adding documentid here
                                    filename = fileName,
                                    path = filePath
                                });
                            }
                        }
                    }
                }

                if (flist.Count > 0)
                {
                    return Json(new { success = true, message = "Files uploaded successfully", data = flist });
                }
                else
                {
                    // No files were uploaded or no files met the conditions
                    return Json(new { success = false, message = "No files uploaded" });
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult Insert_DealInETFForDraftSubAprrovedBtn()
        {
            try
            {
                string DealInId_Edit1 = Request.Form["DealInId_Edit"];
                Guid DealInId_Edit = Guid.Parse(DealInId_Edit1);

                string ETFShipId1 = Request.Form["ETFShipId"];
                Guid ETFShipId;

                if (string.IsNullOrEmpty(ETFShipId1))
                {
                    ETFShipId = Guid.Parse("7F7BDBB0-9CD4-4D08-BF75-EEDB9E8C8AF3");
                }
                else
                {
                    ETFShipId = Guid.Parse(ETFShipId1);
                }


                string AuthorizePartyID1 = Request.Form["AuthorizePartyID"];
                Guid AuthorizePartyID;
                if (string.IsNullOrEmpty(AuthorizePartyID1))
                {
                    AuthorizePartyID = Guid.Empty;
                }
                else
                {
                    AuthorizePartyID = Guid.Parse(AuthorizePartyID1);
                }


                string ActionBtn = Request.Form["Action"];
                string DealReferenceNo = Request.Form["DealReferenceNo"];
                string qty1 = Request.Form["qty"];
                int qty = int.Parse(qty1);
                string Weight = Request.Form["weight"];
                int statusid = Convert.ToInt32(Request.Form["statusid"]);

                string Remarks = Request.Form["Remarks"];
                string DoNumber = Request.Form["DoNumber"];

                string DealInDate = Request.Form["DealIndate"];
                DateTime parsedDate = DateTime.ParseExact(DealInDate, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                string formattedDate = parsedDate.ToString("MM-dd-yyyy");

                var result = _shipmentmodel.InsertForDraftSubApproDealIn(DealInId_Edit, ETFShipId, formattedDate, DealReferenceNo, AuthorizePartyID, qty, Weight, statusid, ActionBtn, Remarks, DoNumber);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ChckRackAvailability_ETF()
        {
            try
            {
                string ETFShipId1 = Request.Form["ETFshipmentId"];
                Guid ETFShipId = Guid.Parse(ETFShipId1);

                var result = _shipmentmodel.RackAvailabilityStatus(ETFShipId);
                return Json(new
                {
                    success = true,
                    isRackVisible = result["isRackVisible"],
                    isPalletVisible = result["isPalletVisible"]
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult ViewpalletETF()
        {
            return View();
        }

        public JsonResult Openrackdetil()
        {
            try
            {
                string ETFShipId1 = Request.Form["ETFshipmentId"];
                Guid ETFShipId = Guid.Parse(ETFShipId1);
                var result = _shipmentmodel.OpenrackDet(ETFShipId);
                return Json(new
                {
                    success = true,
                    data = result.ListOpenrackETFDetail,
                    NewBoxNumber = result.NewBoxNumber
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { success = false, message = "Exception", result = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult Insert_PalletdataDealIn_ETF()
        {
            try
            {
                string ETFshipmentId1 = Request.Form["ETFshipmentId"];
                Guid ETFshipmentId = Guid.Parse(ETFshipmentId1);
                string RackId1 = Request.Form["RackId"];
                Guid RackId = Guid.Parse(RackId1);

                string NewBoxNumber = Request.Form["PalletNewBoxNumber"];
                string ManualBoxNumber = Request.Form["ManualBoxNumber"];
                string MaxCapacity1 = Request.Form["MaxCapacity"];
                int MaxCapacity = int.Parse(MaxCapacity1);

                var result = _shipmentmodel.InsertPaletData(ETFshipmentId, RackId, NewBoxNumber, MaxCapacity, ManualBoxNumber);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult ViewOrNewPallet()
        {
            return View();
        }
        [HttpPost]

        public JsonResult PalletGridDetail(RackPalletShipIdParameter obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                var data = _shipmentmodel.GetPalletGrid(obj);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult RackGridDetail(RackPalletShipIdParameter obj, [DataSourceRequest] DataSourceRequest request)
        {
            try
            {

                var data = _shipmentmodel.GetRackGrid(obj);
                //return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult ViewRackETF_DealIn()
        {
            return View();
        }

        public JsonResult Insert_RackdataDealIn_ETF()
        {

            try
            {
                string ETFshipmentId1 = Request.Form["ETFshipmentId"];
                Guid ETFshipmentId;

                if (string.IsNullOrEmpty(ETFshipmentId1))
                {
                    ETFshipmentId = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    ETFshipmentId = Guid.Parse(ETFshipmentId1);
                }


                string ClickFrom = Request.Form["ClickFrom"];
                string ManualBoxNumberRack = Request.Form["ManualBoxNumberRack"];

                string RackId1 = Request.Form["RackId"];
                Guid RackId;


                if (string.IsNullOrWhiteSpace(RackId1) || !Guid.TryParse(RackId1, out RackId))
                {
                    RackId = Guid.Empty;
                }

                //string RackNo = Request.Form["RackNo"];
                //string BinShelfNo = Request.Form["BinShelfNo"];
                string RackNo = string.IsNullOrWhiteSpace(Request.Form["RackNo"]) ? null : Request.Form["RackNo"];
                string BinShelfNo = string.IsNullOrWhiteSpace(Request.Form["BinShelfNo"]) ? null : Request.Form["BinShelfNo"];



                int RackMaxCapacity = 0; // Default to 0 if empty or invalid
                int.TryParse(Request.Form["RackMaxCapacity"], out RackMaxCapacity);


                string BoxMaxCapacity1 = Request.Form["BoxMaxCapacity"];
                int BoxMaxCapacity = int.Parse(BoxMaxCapacity1);

                string BoxNo1 = Request.Form["BoxNo"];
                int BoxNo = int.Parse(BoxNo1);

                var result = _shipmentmodel.InsertRackData(ETFshipmentId, ClickFrom, RackId, RackNo, BinShelfNo, RackMaxCapacity, BoxMaxCapacity, BoxNo, ManualBoxNumberRack);
                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;

            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]

        //public JsonResult ValidateETFBarDealInToImportExcel(HttpPostedFileBase fileUpload1)
        //{
        //    HttpFileCollectionBase files = Request.Files;
        //    HttpPostedFileBase fileUpload = files[0];
        //    DataTable dt = new DataTable();
        //    OleDbConnection conn = null;
        //    try
        //    {
        //        string ETFShipId = Request.Form["ETFShipmentId"];
        //        Guid ETFShipmentId = Guid.Parse(ETFShipId);
        //        string dealinid1 = Request.Form["dealinid"];
        //        Guid dealinid = Guid.Parse(dealinid1);
        //        string add_edit = Request.Form["add_edit"];

        //        if (fileUpload != null && (fileUpload.FileName.EndsWith(".xls") || fileUpload.FileName.EndsWith(".xlsx")))
        //        {
        //            string actualfilename = Path.GetFileNameWithoutExtension(fileUpload.FileName) + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
        //            string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
        //            string strFileType = Path.GetExtension(fileUpload.FileName).ToLower();
        //            string ServerPath = ConfigurationSettings.AppSettings["UploadFilePath"];
        //            string filepath = Path.Combine(ServerPath, strFileName + strFileType);
        //            string fname = Path.Combine(ServerPath, fileUpload.FileName);
        //            fileUpload.SaveAs(fname);
        //            string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
        //            string query = "SELECT * FROM[Sheet1$A:J]";
        //            conn = new OleDbConnection(connString);
        //            OleDbCommand cmd = new OleDbCommand(query, conn);
        //            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
        //            if (conn.State == ConnectionState.Closed)
        //                conn.Open();
        //            da.Fill(dt);

        //            bool hasGroupNoColumn = dt.Columns.Contains("groupno");
        //            if (!hasGroupNoColumn)
        //            {
        //                dt.Columns.Add("groupno", typeof(string));
        //            }
        //            foreach (DataRow row in dt.Rows)
        //            {
        //                row["groupno"] = "1";
        //            }

        //            var validationResponse = _shipmentmodel.ValidateBarDealIn(add_edit, dealinid, ETFShipmentId, dt);

        //            // Convert validation results to the expected format
        //            var jsonResult = Json(new
        //            {
        //                Result = JsonConvert.SerializeObject(validationResponse.Results),
        //                Error = "",
        //                ReturnStatus = validationResponse.ReturnStatus,
        //                ReturnMessage = validationResponse.ReturnMessage,
        //                IsProlematic = validationResponse.IsProlematic,
        //                ProblematicDispMessage = validationResponse.ProblematicDispMessage
        //            }, JsonRequestBehavior.AllowGet);

        //            jsonResult.MaxJsonLength = int.MaxValue;
        //            return jsonResult;
        //        }
        //        else
        //        {
        //            return Json(new
        //            {
        //                Result = "Please Upload Excel file",
        //                Error = "Please Upload Excel file",
        //                ReturnStatus = "",
        //                ReturnMessage = "",
        //                IsProlematic = "",
        //                ProblematicDispMessage = ""
        //            }, JsonRequestBehavior.AllowGet);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionLogging.SendErrorToText(ex);
        //        return Json(new
        //        {
        //            Result = "Exception",
        //            Error = ex.Message,
        //            ReturnStatus = "Error",
        //            ReturnMessage = ex.Message,
        //            IsProlematic = "",
        //            ProblematicDispMessage = ""
        //        }, JsonRequestBehavior.AllowGet);
        //    }
        //    finally
        //    {
        //        if (conn != null && conn.State == ConnectionState.Open)
        //        {
        //            conn.Close();
        //        }
        //    }
        //}
        public JsonResult ValidateETFBarDealInToImportExcel(HttpPostedFileBase fileUpload1)
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];
            DataTable dt = new DataTable();
            OleDbConnection conn = null;

            try
            {
                string ETFShipId = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId = Guid.Parse(ETFShipId);

                string dealinid1 = Request.Form["dealinid"];
                Guid dealinid = Guid.Parse(dealinid1);

                string add_edit = Request.Form["add_edit"];

                string commodityName = Request.Form["commodityName"];
                Guid commodityName1 = Guid.Parse(commodityName);
                Guid silverCommodityId = new Guid("eb613e3c-1c90-4bba-8a11-0dbabf9104ea");
                bool isSilver = (commodityName1 == silverCommodityId);

                if (fileUpload != null && (fileUpload.FileName.EndsWith(".xls") || fileUpload.FileName.EndsWith(".xlsx")))
                {
                    string actualfilename = Path.GetFileNameWithoutExtension(fileUpload.FileName) + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileType = Path.GetExtension(fileUpload.FileName).ToLower();

                    string ServerPath = ConfigurationSettings.AppSettings["UploadFilePath"];
                    string filepath = Path.Combine(ServerPath, strFileName + strFileType);
                    string fname = Path.Combine(ServerPath, fileUpload.FileName);

                    fileUpload.SaveAs(fname);

                    string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                    string query = "SELECT * FROM [Sheet1$A:J]";

                    conn = new OleDbConnection(connString);
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    da.Fill(dt);

                    for (int i = dt.Rows.Count - 1; i >= 0; i--)
                    {
                        bool isEmpty = true;

                        foreach (var item in dt.Rows[i].ItemArray)
                        {
                            if (item != DBNull.Value &&
                                !string.IsNullOrWhiteSpace(item.ToString()))
                            {
                                isEmpty = false;
                                break;
                            }
                        }

                        if (isEmpty)
                            dt.Rows.RemoveAt(i);
                    }

                    dt.AcceptChanges();

                    if (isSilver)
                    {
                        if (dt.Columns.Contains("srno"))
                            dt.Columns["srno"].SetOrdinal(0);

                        if (dt.Columns.Contains("barno"))
                            dt.Columns["barno"].SetOrdinal(1);

                        if (dt.Columns.Contains("weightinkg"))
                            dt.Columns["weightinkg"].SetOrdinal(2);

                        if (dt.Columns.Contains("purity"))
                            dt.Columns["purity"].SetOrdinal(3);

                        if (dt.Columns.Contains("brand"))
                            dt.Columns["brand"].SetOrdinal(4);

                        if (dt.Columns.Contains("mawbno"))
                            dt.Columns["mawbno"].SetOrdinal(5);

                        if (dt.Columns.Contains("invoiceno"))
                            dt.Columns["invoiceno"].SetOrdinal(6);
                    }

                    //bool hasGroupNoColumn = dt.Columns.Contains("groupno");

                    //if (isSilver || !hasGroupNoColumn)
                    //{
                    //    dt.Columns.Add("groupno", typeof(string));
                    //    foreach (DataRow row in dt.Rows)
                    //    {
                    //        row["groupno"] = row["srno"]?.ToString(); // Assign srno as groupno
                    //    }
                    //}

                    bool hasGroupNoColumn = dt.Columns.Contains("groupno");

                    if (!hasGroupNoColumn)
                    {
                        dt.Columns.Add("groupno", typeof(string));
                    }

                    if (isSilver)
                    {
                        // Silver → groupno = srno
                        foreach (DataRow row in dt.Rows)
                        {
                            row["groupno"] = row["srno"]?.ToString();
                        }
                    }
                    else
                    {
                        // Other commodities → groupno = 1
                        foreach (DataRow row in dt.Rows)
                        {
                            row["groupno"] = "1";
                        }
                    }

                    var validationResponse = _shipmentmodel.ValidateBarDealIn(add_edit, dealinid, ETFShipmentId, dt);

                    var jsonResult = Json(new
                    {
                        Result = JsonConvert.SerializeObject(validationResponse.Results),
                        Error = "",
                        ReturnStatus = validationResponse.ReturnStatus,
                        ReturnMessage = validationResponse.ReturnMessage,
                        IsProlematic = validationResponse.IsProlematic,
                        ProblematicDispMessage = validationResponse.ProblematicDispMessage
                    }, JsonRequestBehavior.AllowGet);

                    jsonResult.MaxJsonLength = int.MaxValue;
                    return jsonResult;
                }
                else
                {
                    return Json(new
                    {
                        Result = "Please Upload Excel file",
                        Error = "Please Upload Excel file",
                        ReturnStatus = "",
                        ReturnMessage = "",
                        IsProlematic = "",
                        ProblematicDispMessage = ""
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new
                {
                    Result = "Exception",
                    Error = ex.Message,
                    ReturnStatus = "Error",
                    ReturnMessage = ex.Message,
                    IsProlematic = "",
                    ProblematicDispMessage = ""
                }, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
        public JsonResult GetBranchsQRETF()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblbranchQRETF();
                return Json(coGroup.Select(c => new { BranchId = c.BranchId, branchName = c.branchName }), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetCommoListQRetf(int? branchid, string custodianId, string mutualfundId)
        {
            try
            {
                int branchIdValue = branchid ?? 0;
                string custodianIdValue = string.IsNullOrEmpty(custodianId) ? null : custodianId;
                string mutualFundIdValue = string.IsNullOrEmpty(mutualfundId) ? null : mutualfundId;
                var coGroup = _shipmentmodel.GetTblCommodityqretf(branchIdValue, custodianIdValue, mutualFundIdValue);
                return Json(coGroup.Select(c => new { guid = c.guid, Name = c.Name }).OrderBy(c => c.Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetCustodian(int branchId)
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblCustodians(branchId);
                return Json(coGroup.Select(c => new { CustodianId = c.CustodianId, Custodian_Name = c.Custodian_Name }).OrderBy(c => c.Custodian_Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetMutualFund(Guid? CustodianId, int branchId, Guid? Commodityid)
        {
            try
            {
                if (!CustodianId.HasValue || CustodianId == Guid.Empty)
                {
                    // Return an empty list if no custodian is selected
                    return Json(Enumerable.Empty<object>(), JsonRequestBehavior.AllowGet);
                }
                Guid commodityIdValue = Commodityid ?? Guid.Empty;
                var coGroup = _shipmentmodel.GetTblMutualFund(CustodianId.Value, branchId, commodityIdValue);
                return Json(coGroup.Select(c => new
                {               
                    MutualFund_Guid = c.MutualFund_Guid,
                    MutualFund_Name = c.MutualFund_Name,
                }).OrderBy(c => c.MutualFund_Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error in GetMutualFund: " + ex.Message);
                return Json(new { error = "An error occurred while fetching mutual funds." }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetAuParty()
        {
            try
            {
                var coGroup = _shipmentmodel.GetTblAuParty();
                var jsonResult = Json(coGroup.Select(c => new { guid = c.guid, Customer_Code = c.Customer_Code, Customer_Name = c.Customer_Name }), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
       
        public ActionResult ViewOrNewRack()
        {
            return View();
        }

        public FileResult shipDealInETFDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/ShipmentDealInETFPackingList.xlsx"));
            string fileName = "ShipmentDealInETFPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }

        public ActionResult _PackingListExcelUploadDeal()
        {
            return View();
        }
        public ActionResult PackingListExcelUploadDealIN()
        {
            return PartialView("_PackingListExcelUploadDeal");
        }


        [HttpPost]
        public ActionResult GetDealInEdit(string DealId, Guid ETFShipmentID)
        {
            try
            {
                List<string> res = new List<string>();
                //  shipmentID = "4E0DCED7-8224-9566-D8F1-F8F9244BB882";
                var obj = _shipmentmodel.GetDealInETFEditDeatails(DealId, ETFShipmentID);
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


        public FileResult DealIn_Download(string Filename)
        {
            if (string.IsNullOrEmpty(Filename))
            {
                Log.Error("Error: Filename is null or empty");
                return null;
            }

            try
            {
                string basePath = ConfigurationManager.AppSettings["UploadFilePath"];
                string fullPath = null;

                // Get all subdirectories in the base path
                string[] dateFolders = Directory.GetDirectories(basePath);

                // Search for the file in each date folder
                foreach (string folder in dateFolders)
                {
                    string possiblePath = Path.Combine(folder, Filename);
                    if (System.IO.File.Exists(possiblePath))
                    {
                        fullPath = possiblePath;
                        break;
                    }
                }

                if (fullPath == null)
                {
                    Log.Error($"Error: File not found: {Filename}");
                    return null;
                }

                return File(new FileStream(fullPath, FileMode.Open), "application/octet-stream", Filename);
            }
            catch (Exception ex)
            {
                Log.Error($"Error in DealIn_Download: {ex.Message}");
                return null;
            }
        }


        public JsonResult RackDetailETF()
        {
            try
            {
                string ETFShipId1 = Request.Form["ETFshipmentId"];
                Guid ETFShipId = Guid.Parse(ETFShipId1);

                string ClickFrom = Request.Form["ClickFrom"];

                var result = _shipmentmodel.RackAddDetails(ETFShipId, ClickFrom);
                return Json(new
                {
                    success = true,
                    data = result.ListOpenrackETFDetail,
                    newBoxNumber = result.NewBoxNumber,
                    retStatus = result.RetStatus,
                    retMessage = result.RetMessage
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { success = false, message = "Exception", result = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult DeleteDealInDocument()
        {
            try
            {

                string documentid1 = Request.Form["documentid"];
                long documentid = long.Parse(documentid1);

                var Data = _shipmentmodel.DeleteDealInDoc(documentid);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }

        }

        public JsonResult DeleteDealOutDocument()
        {
            try
            {

                string documentid1 = Request.Form["documentid"];
                long documentid = long.Parse(documentid1);

                var Data = _shipmentmodel.DeleteDealOutDoc(documentid);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }

        }
        public ActionResult _PackingListExcelUploadDealOut()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ImportExcelDealOut(HttpPostedFileBase fileUpload1)
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];

            var res = new { Result = "", Error = "" };
            DataTable dt = new DataTable();
            OleDbConnection conn = null;

            try
            {
                string ETFShipId = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId = Guid.Parse(ETFShipId);

                if (fileUpload != null && (fileUpload.FileName.EndsWith(".xls") || fileUpload.FileName.EndsWith(".xlsx")))
                {
                    string actualfilename = Path.GetFileNameWithoutExtension(fileUpload.FileName) + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileType = Path.GetExtension(fileUpload.FileName).ToLower();
                    string ServerPath = ConfigurationSettings.AppSettings["UploadFilePath"];
                    string filepath = Path.Combine(ServerPath, strFileName + strFileType);
                    string fname = Path.Combine(ServerPath, fileUpload.FileName);
                    fileUpload.SaveAs(fname);

                    //string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                    string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                    string query = "SELECT * FROM[Sheet1$A:J]";

                    conn = new OleDbConnection(connString);
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    da.Fill(dt);

                    //var result = _shipmentmodel.ValidateBarDealIn(ETFShipmentId, dt);
                    var validationResults = _shipmentmodel.ValidateBarDeal_Out(ETFShipmentId, dt);
                    res = new { Result = JsonConvert.SerializeObject(validationResults), Error = "" };
                    //res = new { Result = DataTableToJSONWithJSONNet(dt), Error = "" };

                }
                else
                {
                    return Json(new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { Result = "Exception", Error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }

        public FileResult shipDealOutDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/Deal_Out_PackingList.xlsx"));
            string fileName = "Deal_Out_PackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public JsonResult GetCommoList(int? branchid, string custodianId, string MumutualfundId)
        {
            try
            {
                int branchIdValue = branchid ?? 0;
                string custodianIdValue = string.IsNullOrEmpty(custodianId) ? null : custodianId;
                string mutualFundIdValue = string.IsNullOrEmpty(MumutualfundId) ? null : MumutualfundId;
                var coGroup = _shipmentmodel.GetTblCommodity(branchIdValue, custodianIdValue, mutualFundIdValue);
                return Json(coGroup.Select(c => new { guid = c.guid, Name = c.Name }).OrderBy(c => c.Name), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetSubCommodityETFDeal(int branchid, string custodianId, string MumutualfundId, string commodityGroup_Guid)
        {
            try
            {
                var coGroup = _shipmentmodel.ListSub_Commodity_ETF(branchid, custodianId, MumutualfundId, commodityGroup_Guid);
                return Json(coGroup.Select(c => new {
                    ETFShipmentID = c.ETFShipmentID,
                    SubCommodity = c.SubCommodity,
                    GroupNo = c.GroupNo,
                    palletNo = c.palletNo,
                    AvailableCapacity = c.AvailableCapacity,
                    etfavailableweight = c.etfavailableweight,
                    etfavailableqty = c.etfavailableqty
                }).OrderBy(c => c.SubCommodity), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult OpenBoxDetailETF()
        {
            try
            {
                string ETFShipmentID = Request.Form["ETFShipmentID"];

                var Data = _shipmentmodel.GetBoxDetail(ETFShipmentID);
                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult CancelDealIn()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId;

                if (string.IsNullOrEmpty(DealInId1))
                {
                    DealInId = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    DealInId = Guid.Parse(DealInId1);
                }

                string ETFShipmentId1 = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId;

                if (string.IsNullOrEmpty(ETFShipmentId1))
                {
                    ETFShipmentId = Guid.Parse("7F7BDBB0-9CD4-4D08-BF75-EEDB9E8C8AF3");
                }
                else
                {
                    ETFShipmentId = Guid.Parse(ETFShipmentId1);
                }

                string StatusId1 = Request.Form["StatusId"];
                int StatusId = int.Parse(StatusId1);

                string ActionButton = Request.Form["ActionButton"];

                string reasonid1 = Request.Form["reasonid"];
                int reasonid = int.Parse(reasonid1);

                string remarks = Request.Form["remarks"];

                var Data = _shipmentmodel.CancelDealIn_ETF(DealInId, ETFShipmentId, StatusId, ActionButton, reasonid, remarks);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult RejectDealIn()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId;

                if (string.IsNullOrEmpty(DealInId1))
                {
                    DealInId = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    DealInId = Guid.Parse(DealInId1);
                }

                string ETFShipmentId1 = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId;

                if (string.IsNullOrEmpty(ETFShipmentId1))
                {
                    ETFShipmentId = Guid.Parse("7F7BDBB0-9CD4-4D08-BF75-EEDB9E8C8AF3");
                }
                else
                {
                    ETFShipmentId = Guid.Parse(ETFShipmentId1);
                }

                string StatusId1 = Request.Form["StatusId"];
                int StatusId = int.Parse(StatusId1);

                string ActionButton = Request.Form["ActionButton"];

                string reasonid1 = Request.Form["reasonid"];
                int reasonid = int.Parse(reasonid1);

                string remarks = Request.Form["remarks"];

                var Data = _shipmentmodel.RejectDealIn_ETF(DealInId, ETFShipmentId, StatusId, ActionButton, reasonid, remarks);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GrdMFDataSendReport([DataSourceRequest] DataSourceRequest request)
        {
            try
            {
                string custodianid = Request.Form["custodianid"];
                var data = _shipmentmodel.GetMFSendReport(custodianid);

                var jsonResult = Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult InsertStockHoldingReport()
        {
            try
            {
                string StockHoldingReport = Request.Form["StockHoldingReport"];
                List<ShipmentModel.StockHoldingReportData> RT = JsonConvert.DeserializeObject<List<ShipmentModel.StockHoldingReportData>>(StockHoldingReport);

                var ETFStockHoldingReportData = _shipmentmodel.CreateDataTable(RT);

                var result = _shipmentmodel.InsertStockHoldingReport(ETFStockHoldingReportData);

                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GrdDataOfAuditTrail()
        {
            try
            {
                string custodianid = Request.Form["custodianid"];
                string MutualFund_Guid = Request.Form["MutualFund_Guid"];
                var data = _shipmentmodel.GetGrdDetail(custodianid, MutualFund_Guid);

                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public ActionResult SilverHeader_ETF(string DealId)
        {
            try
            {
                var result = _shipmentmodel.GetSilverData_HeaderETF(DealId);

                var jsonResult = Json(new
                {
                    OutputParams = result.OutputParams,
                    Data = result.Data.Tables.Count > 0 ? ConvertDataTableToList(result.Data.Tables[0]) : null,
                    SilverGrid = result.Data.Tables.Count > 1 ? ConvertDataTableToList(result.Data.Tables[3]) : null,
                    PalletStatus = result.Data.Tables.Count > 1 ? ConvertDataTableToList(result.Data.Tables[1]) : null,
                    lastPallet = result.Data.Tables.Count > 1 ? ConvertDataTableToList(result.Data.Tables[2]) : null,
                    DealOutBars = result.Data.Tables.Count > 1 ? ConvertDataTableToList(result.Data.Tables[4]) : null
                }, JsonRequestBehavior.AllowGet);

                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        private List<Dictionary<string, object>> ConvertDataTableToList(DataTable dt)
        {
            var list = new List<Dictionary<string, object>>();
            foreach (DataRow row in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }
                list.Add(dict);
            }
            return list;
        }
        [HttpPost]
        public ActionResult GetConfirmBarDetail_ETF_Silver(string DealId)
        {
            try
            {
                var obj = _shipmentmodel.GetBarConfirmETFSilver(DealId);

                // Assuming only one table is needed
                var jsonString = DataTableToJSONWithJSONNet(obj.Tables[0]);

                // Return directly as JSON
                return Content(jsonString, "application/json");
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult ETF_Silver_InsertAssignPallet()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId = Guid.Parse(DealInId1);
                string ETFShipmentId1 = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId = Guid.Parse(ETFShipmentId1);

                string ETFSilverBarPackingListDealIn = Request.Form["PalletAllocation"];
                List<ShipmentModel.ETFSilverPalletAllocationBars> RT = JsonConvert.DeserializeObject<List<ShipmentModel.ETFSilverPalletAllocationBars>>(ETFSilverBarPackingListDealIn);
                var EtfDealInSilverBar = _shipmentmodel.CreateDataTable(RT);

                string Action = Request.Form["Action"];

                var result = _shipmentmodel.Insert_SilverBar_DealIn_ETF(DealInId, ETFShipmentId, Action, EtfDealInSilverBar);

                var jsonResult = Json(result, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public JsonResult RejectApproverDealInSilver()
        {
            try
            {
                string DealInId1 = Request.Form["DealInId"];
                Guid DealInId;

                if (string.IsNullOrEmpty(DealInId1))
                {
                    DealInId = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    DealInId = Guid.Parse(DealInId1);
                }

                string Rejected_Remarks = Request.Form["Rejected_Remarks"];
                string Reject_Approve = Request.Form["Reject_Approve"];

                var Data = _shipmentmodel.Reject_ETFSilver(DealInId, Reject_Approve, Rejected_Remarks);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult SilverPalletBar_UploadETF(HttpPostedFileBase fileUpload1)
        {
            DataTable dt = new DataTable();
            OleDbConnection conn = null;

            try
            {

                if (fileUpload1 == null)
                {
                    return Json(new
                    {
                        Result = (object)null,
                        Data = (object)null,
                        Error = "File not received",
                        ReturnStatus = "Failed",
                        ReturnMessage = "Please upload file again"
                    }, JsonRequestBehavior.AllowGet);
                }

                string dealinid1 = Request.Form["dealinid"];
                Guid dealinid = Guid.Parse(dealinid1);


                if (!fileUpload1.FileName.EndsWith(".xls") && !fileUpload1.FileName.EndsWith(".xlsx"))
                {
                    return Json(new
                    {
                        Result = (object)null,
                        Data = (object)null,
                        Error = "Invalid file format",
                        ReturnStatus = "Failed",
                        ReturnMessage = "Please upload Excel file"
                    }, JsonRequestBehavior.AllowGet);
                }


                string fileName = Path.GetFileNameWithoutExtension(fileUpload1.FileName)
                                  + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss");

                string extension = Path.GetExtension(fileUpload1.FileName).ToLower();
                string serverPath = ConfigurationSettings.AppSettings["UploadFilePath"];
                string fullPath = Path.Combine(serverPath, fileName + extension);

                fileUpload1.SaveAs(fullPath);


                string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fullPath +
                                    ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";

                string query = "SELECT * FROM [Sheet1$]";

                conn = new OleDbConnection(connString);
                OleDbCommand cmd = new OleDbCommand(query, conn);
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                da.Fill(dt);

                int dtRowCount = dt.Rows.Count;
                var validationResponse = _shipmentmodel.ValidateSilverBar_ETF(dealinid, dt);


                var dataList = new List<object>();

                if (validationResponse.DataTable != null)
                {
                    foreach (DataRow row in validationResponse.DataTable.Rows)
                    {
                        dataList.Add(new
                        {
                            ETFPackingListID = row["ETFPackingListID"].ToString(),
                            barno = row["barno"].ToString(),
                            palletno = row["palletno"].ToString(),
                            weight = row["weight"].ToString(),
                            brandname = row["brandname"].ToString(),
                            palletid = row.Table.Columns.Contains("palletid") ? row["palletid"].ToString() : ""
                        });
                    }
                }


                var jsonResult = Json(new
                {
                    Result = validationResponse.Results,
                    Data = dataList,
                    Error = "",
                    ReturnStatus = validationResponse.ReturnStatus,
                    ReturnMessage = validationResponse.ReturnMessage
                }, JsonRequestBehavior.AllowGet);

                jsonResult.MaxJsonLength = int.MaxValue;

                return jsonResult;
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);

                return Json(new
                {
                    Result = (object)null,
                    Data = (object)null,
                    Error = ex.Message,
                    ReturnStatus = "Exception",
                    ReturnMessage = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }

        [HttpPost]
        public JsonResult CreatePallet()
        {
            try
            {
                string ETFShipID = Request.Form["ETFShipmentID"];
                Guid ETFShipmentID;

                if (string.IsNullOrEmpty(ETFShipID))
                {
                    ETFShipmentID = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    ETFShipmentID = Guid.Parse(ETFShipID);
                }

                string PalletNo = Request.Form["PalletNo"];
                int maxCapacity = int.Parse(Request.Form["MaxCapacity"]);

                var Data = _shipmentmodel.AddNewPalletSilver(ETFShipmentID, PalletNo, maxCapacity);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public FileResult shipDealInETFDownloadSilverExcel()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/SilverETFExcelDealIn.xlsx"));
            string fileName = "SilverETFExcelDealIn.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        public FileResult shipDealOutSilverDownload()
        {
            byte[] fileBytes = System.IO.File.ReadAllBytes(Server.MapPath("../Excel/SilverDealOutPackingList.xlsx"));
            string fileName = "SilverDealOutPackingList.xlsx";
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
        [HttpPost]
        public JsonResult CreateETFshipment()
        {
            try
            {
                string MF1 = Request.Form["MF"];
                Guid MF;

                if (string.IsNullOrEmpty(MF1))
                {
                    MF = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    MF = Guid.Parse(MF1);
                }

                string Custodian1 = Request.Form["Custodian"];
                Guid Custodian;

                if (string.IsNullOrEmpty(Custodian1))
                {
                    Custodian = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    Custodian = Guid.Parse(Custodian1);
                }

                string Commodity1 = Request.Form["Commodity"];
                Guid Commodity;

                if (string.IsNullOrEmpty(Commodity1))
                {
                    Commodity = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    Commodity = Guid.Parse(Commodity1);
                }

                string SubCommodity1 = Request.Form["SubCommodity"];
                Guid SubCommodity;

                if (string.IsNullOrEmpty(SubCommodity1))
                {
                    SubCommodity = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    SubCommodity = Guid.Parse(SubCommodity1);
                }

                int Brnachid = int.Parse(Request.Form["Brnachid"]);

                var Data = _shipmentmodel.CreateETFshipment(Brnachid, MF, Custodian, Commodity, SubCommodity);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult DisableETFShipment()
        {
            try
            {
                string MF1 = Request.Form["MF"];
                Guid MF;

                if (string.IsNullOrEmpty(MF1))
                {
                    MF = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    MF = Guid.Parse(MF1);
                }

                string Custodian1 = Request.Form["Custodian"];
                Guid Custodian;

                if (string.IsNullOrEmpty(Custodian1))
                {
                    Custodian = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    Custodian = Guid.Parse(Custodian1);
                }

                string Commodity1 = Request.Form["Commodity"];
                Guid Commodity;

                if (string.IsNullOrEmpty(Commodity1))
                {
                    Commodity = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    Commodity = Guid.Parse(Commodity1);
                }

                string SubCommodity1 = Request.Form["SubCommodity"];
                Guid SubCommodity;

                if (string.IsNullOrEmpty(SubCommodity1))
                {
                    SubCommodity = Guid.Parse("00000000-0000-0000-0000-000000000000");
                }
                else
                {
                    SubCommodity = Guid.Parse(SubCommodity1);
                }

                int Brnachid = int.Parse(Request.Form["Brnachid"]);

                var Data = _shipmentmodel.Disableshipment(Brnachid, MF, Custodian, Commodity, SubCommodity);

                var jsonResult = Json(Data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        public JsonResult GetSubCommodityETF(string commodityGroup_Guid)
        {
            try
            {
                var coGroup = _shipmentmodel.Sub_Commodity_ETF(commodityGroup_Guid);
                return Json(coGroup.Select(c => new {
                    SubCommodity_Guid = c.SubCommodity_Guid,
                    SubCommodity = c.SubCommodity
                }).OrderBy(c => c.SubCommodity), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                Log.Error("Error : " + ex.Message);
                return null;
            }
        }
        [HttpPost]
        public JsonResult ImportExcelDealOutSilver(HttpPostedFileBase fileUpload1)
        {
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase fileUpload = files[0];

            var res = new { Result = "", Error = "" };
            DataTable dt = new DataTable();
            OleDbConnection conn = null;

            try
            {
                string ETFShipId = Request.Form["ETFShipmentId"];
                Guid ETFShipmentId = Guid.Parse(ETFShipId);

                if (fileUpload != null && (fileUpload.FileName.EndsWith(".xls") || fileUpload.FileName.EndsWith(".xlsx")))
                {
                    string actualfilename = Path.GetFileNameWithoutExtension(fileUpload.FileName) + '_' + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileName = fileUpload.FileName + DateTime.Now.ToString("ddMMyyyyHHmmss");
                    string strFileType = Path.GetExtension(fileUpload.FileName).ToLower();
                    string ServerPath = ConfigurationSettings.AppSettings["UploadFilePath"];
                    string filepath = Path.Combine(ServerPath, strFileName + strFileType);
                    string fname = Path.Combine(ServerPath, fileUpload.FileName);
                    fileUpload.SaveAs(fname);

                    //string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=1\"";
                    string connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + fname + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                    string query = "SELECT [Bar No], [Weight], [Brand Name] FROM [Sheet1$]";

                    conn = new OleDbConnection(connString);
                    OleDbCommand cmd = new OleDbCommand(query, conn);
                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);

                    if (conn.State == ConnectionState.Closed)
                        conn.Open();

                    da.Fill(dt);

                    //var result = _shipmentmodel.ValidateBarDealIn(ETFShipmentId, dt);
                    var validationResults = _shipmentmodel.ValidateSilverBarDeal_Out(ETFShipmentId, dt);
                    res = new { Result = JsonConvert.SerializeObject(validationResults), Error = "" };
                    //res = new { Result = DataTableToJSONWithJSONNet(dt), Error = "" };

                }
                else
                {
                    return Json(new { Result = "Please Upload Excel file", Error = "Please Upload Excel file" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
                return Json(new { Result = "Exception", Error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }

            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
    }
}