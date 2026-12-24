using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel.ShipDetailModel;
using Kendo.Mvc.Extensions;
using ShipmentModel;
using WMS.CustomAuthentication;

namespace WMS.Controllers.Master
{
    [CustomAuthorizationAttribute]
    public class CommodityController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        DataInfo _shipmentmodel = new DataInfo();
        //Added by Pravin 19112018
        #region---------Commodity----------

        [NoDirectAccessAttribute]
        public ActionResult CommodityIndex()
        {
            return View();
        }

        public ActionResult CommodityCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CommodityBind([DataSourceRequest] DataSourceRequest request)
        {
            CommodityModel cmd = new CommodityModel();
            var data = masterModel.getCommodity(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getCommodityDetails(string id)
        {
            CommodityModel cmd = new CommodityModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getCommodity(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

       

        public JsonResult InsertCommodityData(CommodityModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCommdodityData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCommoditySearchDetails(CommodityModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCommodity(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        //Cascading DropDownList
        public JsonResult GetNewCommodityTypelist(string commoditygroup_Guid)
        {
            var coGroup = masterModel.GetNewCommodityType(commoditygroup_Guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }



        public JsonResult GetGlobalCommoditylist()
        {
            var coGroup = masterModel.GetGlobalCommodity();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetRefinerylist()
        {
            var coGroup = masterModel.GetRefinery();

            return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }


        #endregion

        #region---------CommodityUOM----------
        [NoDirectAccessAttribute]
        public ActionResult CommodityUOMIndex()
        {
            return View();
        }

        public ActionResult CommodityUOMCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CommodityUOMBind([DataSourceRequest] DataSourceRequest request)
        {
            CommodityUOMViewModel cmd = new CommodityUOMViewModel();
            var data = masterModel.getCommodityUOM(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getCommodityUOMDetails(string id)
        {
            CommodityUOMViewModel cmd = new CommodityUOMViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getCommodityUOM(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertCommodityUOMData(CommodityUOMViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCommdodityUOMData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCommodityUOMSearchDetails(CommodityUOMViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCommodityUOM(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion        

        #region---------Commodity Group----------
        [NoDirectAccessAttribute]
        public ActionResult CommodityGroupIndex()
        {
            return View();
        }

        public ActionResult CommodityGroupCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CommodityGroupBind([DataSourceRequest] DataSourceRequest request)
        {
            ShipmentModel.ShipDetailModel.CommodityGroupViewModel cmd = new ShipmentModel.ShipDetailModel.CommodityGroupViewModel();
            var data = masterModel.getCommodityGroup(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getCommodityGroupDetails(string id)
        {
            ShipmentModel.ShipDetailModel.CommodityGroupViewModel cmd = new ShipmentModel.ShipDetailModel.CommodityGroupViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getCommodityGroup(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCommodityBaseUOMList()
        {
            var coGroup = masterModel.GetCommodityGroupBaseUOM();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertCommodityGroupData(ShipmentModel.ShipDetailModel.CommodityGroupViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCommdodityGroupData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCommodityGroupSearchDetails(ShipmentModel.ShipDetailModel.CommodityGroupViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCommodityGroup(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region-----CommodityType---------------
        [NoDirectAccessAttribute]
        public ActionResult CommodityTypeIndex()
        {
            return View();
        }

        public ActionResult CommodityTypeCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        [HttpPost]
        public JsonResult getCommodityTypeDetails(string id)
        {
            CommodityTypeViewModel cmd = new CommodityTypeViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getCommodityType(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult CommoditytypeBind([DataSourceRequest] DataSourceRequest request)
        {
            CommodityTypeViewModel cmd = new CommodityTypeViewModel();
            var data = masterModel.getCommodityType(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCommodityGrouplist()
        {
            var coGroup = _shipmentmodel.GetCommodityGroup();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertCommodityTypeData(CommodityTypeViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCommdodityTypeData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCommodityTypeSearchDetails(CommodityTypeViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCommodityType(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region----------Currency-----------
        [NoDirectAccessAttribute]
        public ActionResult CurrencyIndex()
        {
            return View();
        }

        public ActionResult CurrencyCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CurrencyBind([DataSourceRequest] DataSourceRequest request)
        {
            CurrencyViewModel cmd = new CurrencyViewModel();
            var data = masterModel.getCurrency(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getCurrencyDetails(string id)
        {
            CurrencyViewModel cmd = new CurrencyViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getCurrency(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertCurrencyData(CurrencyViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCurrencyData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCurrencySearchDetails(CurrencyViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCurrency(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region---------Denomination----------
        [NoDirectAccessAttribute]
        public ActionResult DenominationIndex()
        {
            return View();
        }

        public ActionResult DenominationCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult DenominationBind([DataSourceRequest] DataSourceRequest request)
        {
            DenominationViewModel cmd = new DenominationViewModel();
            var data = masterModel.getDenomination(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getDenominationDetails(string id)
        {
            DenominationViewModel cmd = new DenominationViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.getDenomination(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCurrencyList()
        {
            var coGroup = masterModel.GetCurrency();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertDenominationData(DenominationViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertDenominationData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchDenominationSearchDetails(DenominationViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getDenomination(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region---------NoteIssuingBank----------
        [NoDirectAccessAttribute]
        public ActionResult NoteIssuingBankIndex()
        {
            return View();
        }

        public ActionResult NoteIssuingBankCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult NoteIssuingBankBind([DataSourceRequest] DataSourceRequest request)
        {
            NoteIssuingBankViewModel cmd = new NoteIssuingBankViewModel();
            var data = masterModel.getNoteIssuingBank(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getNoteIssuingBankDetails(string id)
        {
            NoteIssuingBankViewModel cmd = new NoteIssuingBankViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getNoteIssuingBank(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        //public JsonResult GetCurrencyList()
        //{
        //    var coGroup = masterModel.GetCurrency();

        //    return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        //}

        public JsonResult InsertNoteIssuingBankData(NoteIssuingBankViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertNoteIssuingBankData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchNoteIssuingBankSearchDetails(NoteIssuingBankViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getNoteIssuingBank(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region---------NoteSeries----------
        [NoDirectAccessAttribute]
        public ActionResult NoteSeriesIndex()
        {
            return View();
        }

        public ActionResult NoteSeriesCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult NoteSeriesBind([DataSourceRequest] DataSourceRequest request)
        {
            NoteSeriesViewModel cmd = new NoteSeriesViewModel();
            var data = masterModel.getNoteSeries(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getNoteSeriesDetails(string id)
        {
            NoteSeriesViewModel cmd = new NoteSeriesViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getNoteSeries(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetDenominationList()
        {
            var coGroup = masterModel.GetDenomination();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertNoteSeriesData(NoteSeriesViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertNoteSeriesData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchNoteSeriesSearchDetails(NoteSeriesViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getNoteSeries(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region----------Package type-----------
        [NoDirectAccessAttribute]
        public ActionResult PackageTypeIndex()
        {
            return View();
        }

        public ActionResult PackageTypeCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult PackageTypeBind([DataSourceRequest] DataSourceRequest request)
        {
            PackageTypeViewModel cmd = new PackageTypeViewModel();
            var data = masterModel.getPackageType(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getPackageTypeDetails(string id)
        {
            PackageTypeViewModel cmd = new PackageTypeViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getPackageType(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertPackageTypeData(PackageTypeViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertPackageTypeData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchPackageTypeSearchDetails(PackageTypeViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getPackageType(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region-----Refinery---------------
        [NoDirectAccessAttribute]
        public ActionResult RefineryIndex()
        {
            return View();
        }

        public ActionResult RefineryCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        [HttpPost]
        public JsonResult getRefineryDetails(string id)
        {
            RefineryViewModel cmd = new RefineryViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getRefinery(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult RefineryBind([DataSourceRequest] DataSourceRequest request)
        {
            RefineryViewModel cmd = new RefineryViewModel();
            var data = masterModel.getRefinery(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCountrylist()
        {
            var coGroup = masterModel.GetCountrylists();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertRefineryData(RefineryViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertRefineryData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchRefinerySearchDetails(RefineryViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getRefinery(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion


    }
}