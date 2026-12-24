using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS.Controllers.Master
{
    [CustomAuthorizationAttribute]
    public class EmailMappingController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        // GET: EmailMapping
        public ActionResult Index()
        {
            return View();
        }
        //public ActionResult EmailMapping(string id)
        //{
        //    ViewBag.EmailSendOption = masterModel.GetEmailSendOptionList();

        //    ViewBag.response = id;
        //    return View();
        //}
        public JsonResult GetEmailTypeList(int EmailType)
        {
            var EmailTypeList = masterModel.GetEmailTypeList(EmailType);
            return Json(EmailTypeList.Select(c => new { automailertypeid = c.automailertypeid, automailertype = c.automailertype }).OrderBy(c => c.automailertype), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetEmailGroupList()
        {
            var EmailGroupList = masterModel.GetEmailGroupList();
            return Json(EmailGroupList.Select(c => new { automailergroupid = c.automailergroupid, automailergroup = c.automailergroup }).OrderBy(c => c.automailergroup), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetEmailSendOptionList()
        {
            var EmailSendOptionList = masterModel.GetEmailSendOptionList();
            return Json(EmailSendOptionList.Select(c => new { automailerSentOptionId = c.automailerSentOptionId, automailerSentOption = c.automailerSentOption }).OrderBy(c => c.automailerSentOption), JsonRequestBehavior.AllowGet);
        }
        //public JsonResult EmailMapping_Read(string EmailTypeId, string EmailGroupId, [DataSourceRequest] DataSourceRequest request)
        //{
        //    //string EmailTypeId = null;
        //    //string EmailGroupId = null;
        //    var jsonResult = Json(GetEmailMappingNewEmailDetails(EmailTypeId, EmailGroupId).ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        //    jsonResult.MaxJsonLength = int.MaxValue;
        //    return jsonResult;
        //}
        public JsonResult GetEmailMappingNewEmailDetails(string EmailTypeId, string EmailGroupId)
        {
            try
            {
                List<string> res = new List<string>();
                var obj = masterModel.GetEmailMappingNewEmailDetails(EmailTypeId, EmailGroupId);

                for (int i = 0; i < obj.Tables.Count; i++)
                {
                    res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
                }
                //return Json(res, JsonRequestBehavior.AllowGet);
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult EditingEmailMapping_Update([DataSourceRequest] DataSourceRequest request, ShipmentModel.EmailMapping emailMapping)
        {
            List<EmailMapping> listEmailMapping = new List<EmailMapping>();
            listEmailMapping.Add(emailMapping);
            return Json(new[] { emailMapping }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }
        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult EditingEmailMapping_Destroy([DataSourceRequest] DataSourceRequest request, ShipmentModel.EmailMapping emailMapping)
        {
            return Json(new[] { emailMapping }.ToDataSourceResult(request, ModelState), JsonRequestBehavior.AllowGet);
        }
        //Move email list to down to save in DB
        public JsonResult EmailMappingSelectMoveCheck()
        {
            var SelectData = Request.Form["SelectedemailList"];
            List<EmailMapping> SelectDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(SelectData);
            var LeftData = Request.Form["emailListLEFT"];
            List<EmailMapping> LeftDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(LeftData);
            var RightData = Request.Form["emailListRIGHT"];
            List<EmailMapping> RightDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(RightData);
            
            List<string> list = new List<string>();
            DataInfo _shipmentmodel = new DataInfo();
            DataTable SelectedEmailListDT = _shipmentmodel.CreateDataTable(SelectDataList);
            DataTable emailListLEFT = _shipmentmodel.CreateDataTable(LeftDataList);
            DataTable emailListRIGHTDT = _shipmentmodel.CreateDataTable(RightDataList);

            DataTable emailListLEFTOutDT = new DataTable();
            DataTable duplicateDataDT = new DataTable();
            duplicateDataDT = null;
            List<string> res = new List<string>();
            try
            {
                if (emailListRIGHTDT != null)
                {
                    duplicateDataDT = emailListRIGHTDT.AsEnumerable().Where(ra => SelectedEmailListDT.AsEnumerable().Any(rb => rb.Field<Int32>("EmailId") == ra.Field<Int32>("EmailId"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
            }
            if (duplicateDataDT == null)
            {
                if (emailListRIGHTDT == null)
                {
                    emailListRIGHTDT = SelectedEmailListDT.Copy();
                }
                else
                {
                    emailListRIGHTDT.Merge(SelectedEmailListDT);
                }
                try
                {
                    emailListLEFTOutDT = emailListLEFT.AsEnumerable().Where(ra => !emailListRIGHTDT.AsEnumerable().Any(rb => rb.Field<Int32>("EmailId") == ra.Field<Int32>("EmailId"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                }
                res.Add(DataTableToJSONWithJSONNet(emailListLEFTOutDT));
                res.Add(DataTableToJSONWithJSONNet(emailListRIGHTDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public JsonResult EmailMappingDeSelectMoveCheck()
        {
            var SelectData = Request.Form["SelectedemailList"];
            List<EmailMapping> SelectDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(SelectData);
            var LeftData = Request.Form["emailListLEFT"];
            List<EmailMapping> LeftDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(LeftData);
            var RightData = Request.Form["emailListRIGHT"];
            List<EmailMapping> RightDataList = JsonConvert.DeserializeObject<List<EmailMapping>>(RightData);

            List<string> list = new List<string>();
            DataInfo _shipmentmodel = new DataInfo();
            DataTable SelectedEmailListDT = _shipmentmodel.CreateDataTable(SelectDataList);
            DataTable emailListLEFT = _shipmentmodel.CreateDataTable(LeftDataList);
            DataTable emailListRIGHTDT = _shipmentmodel.CreateDataTable(RightDataList);

            List<EmailMapping> OOut = new List<EmailMapping>();
            DataTable duplicateDataDT = new DataTable();
            DataTable emailListRIGHTOutDT = _shipmentmodel.CreateEmptyDataTable(OOut);
            duplicateDataDT = null;
            List<string> res = new List<string>();
            List<string> res1 = new List<string>();

            try
            {
                if (emailListLEFT != null)
                {
                    duplicateDataDT = emailListLEFT.AsEnumerable().Where(ra => SelectedEmailListDT.AsEnumerable().Any(rb => rb.Field<Int32>("EmailId") == ra.Field<Int32>("EmailId"))).CopyToDataTable();
                }
            }
            catch (Exception ex)
            {
            }
            if (duplicateDataDT == null)
            {
                if (emailListLEFT == null)
                {
                    emailListLEFT = SelectedEmailListDT.Copy();
                }
                else
                {
                    emailListLEFT.Merge(SelectedEmailListDT);
                }
                try
                {
                    emailListRIGHTOutDT = emailListRIGHTDT.AsEnumerable().Where(ra => !SelectedEmailListDT.AsEnumerable().Any(rb => rb.Field<Int32>("EmailId") == ra.Field<Int32>("EmailId"))).CopyToDataTable();
                }
                catch (Exception ex)
                {
                }
                res.Add(DataTableToJSONWithJSONNet(emailListLEFT));
                res.Add(DataTableToJSONWithJSONNet(emailListRIGHTOutDT));
                var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            else
            {
                var jsonResult = Json("", JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
        }
        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }

        //Save email mapping data
        public JsonResult SaveEmailMappingData()
        {
            try
            {
                var dataa = Request.Form["data"];
                DataInfo _shipmentmodel = new DataInfo();
                EmailMappingSaveData obj = JsonConvert.DeserializeObject<EmailMappingSaveData>(dataa);
                var emaillist = _shipmentmodel.CreateDataTable(obj.EmailMappingList);
                var UserId = Convert.ToInt16(SessionParam.UserID);

                try
                {
                    emaillist.Columns.Remove("Email");
                    emaillist.Columns.Remove("Branch");
                }
                catch (Exception) { }

                var data = masterModel.SaveEmailMappingData(obj.EmailTypeId, obj.EmailGroupId, emaillist, UserId);
                var res = JsonConvert.SerializeObject(data);
                var jsonResult = Json(data, JsonRequestBehavior.AllowGet);
                jsonResult.MaxJsonLength = int.MaxValue;
                return jsonResult;
            }
            catch (Exception ex)
            {
                return Json(new { result = ex.Message, message = "Exception" }, JsonRequestBehavior.AllowGet);
            }
        }

        /// <summary>
        /// ///Email List
        /// </summary>
        /// <returns></returns>
        [NoDirectAccessAttribute]
        public ActionResult EmailMappingList()
        {
            return View();
        }
        public JsonResult EmailMappingBind([DataSourceRequest] DataSourceRequest request)
        {
            EmailMappingGridList cmd = new EmailMappingGridList();
            var data = masterModel.getMappingGridList(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public JsonResult SearchEmailMappingDetails(EmailMappingGridList obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getMappingGridList(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult EmailMapping(string EmailTypeId)
        {
            ViewBag.EmailSendOption = masterModel.GetEmailSendOptionList();
            ViewBag.response = EmailTypeId;
            return View();
        }

        /// All email details
        public ActionResult EmailMappingAllEmailList()
        {
            return View();
        }
        public JsonResult AllEmailMapping_Read([DataSourceRequest] DataSourceRequest request)
        {
            //string EmailTypeId = null;
            //string EmailGroupId = null;
            var jsonResult = Json(GetAllEmailMappingList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }
        public List<EmailMappingAllMailDetailList> GetAllEmailMappingList()
        {
            try
            {
                var obj = masterModel.GetAllEmailMappingList();
                return obj;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}