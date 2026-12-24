using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Linq;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS.Controllers.Master
{
    [CustomAuthorizationAttribute]
    public class CountryController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        // Added by Pravin

        public JsonResult GetStatelist(string Country_Guid)
        {
            var coGroup = masterModel.GetState(Country_Guid);

            return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCountrylist()
        {
            var coGroup = masterModel.GetCountry();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }



        #region----------Country-------------

        [NoDirectAccessAttribute]
        public ActionResult CountryIndex()
        {
            return View();
        }

        public ActionResult CountryCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CountryBind([DataSourceRequest] DataSourceRequest request)
        {
            COUNTRYViewModel cmd = new COUNTRYViewModel();
            var data = masterModel.getCountryDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCurrencyList()
        {
            var coGroup = masterModel.GetCurrency();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetLanguageList()
        {
            var coGroup = masterModel.GetLanguage();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCommodityBaseUOMList()
        {
            var coGroup = masterModel.GetCommodityGroupBaseUOM();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getCountryDetails(string id)
        {
            COUNTRYViewModel cmd = new COUNTRYViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getCountryDetails(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertCountryData(COUNTRYViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertCountryData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCountrySearchDetails(COUNTRYViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCountryDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region------------State-------------
        [NoDirectAccessAttribute]
        public ActionResult StateIndex()
        {
            return View();
        }

        public ActionResult StateCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult StateBind([DataSourceRequest] DataSourceRequest request)
        {
            StateViewModel cmd = new StateViewModel();
            var data = masterModel.getStateDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getStateDetails(string id)
        {
            StateViewModel cmd = new StateViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getStateDetails(cmd);
            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertStateData(StateViewModel stateModel)
        {
            stateModel.CreatedUser = SessionParam.UserID;
            string result = masterModel.InsertStateData(stateModel);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]

        public JsonResult SearchStateSearchDetails(StateViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getStateDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        //public JsonResult InsertStateData(StateViewModel obj)
        //{
        //    obj.CreatedUser = SessionParam.UserID;
        //    var data = masterModel.InsertCountryData(obj);

        //    var res = JsonConvert.SerializeObject(data);
        //    return Json(data, JsonRequestBehavior.AllowGet);
        //}

        #endregion

        #region------------City----------------
        [NoDirectAccessAttribute]
        public ActionResult CityIndex()
        {
            return View();
        }

        public ActionResult CityCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CityBind([DataSourceRequest] DataSourceRequest request)
        {
            CITYViewModel cmd = new CITYViewModel();
            var data = masterModel.getCityDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult getCityDetails(string id)
        {
            CITYViewModel cmd = new CITYViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getCityDetails(cmd);
            if (data != null && data.Count > 0)
            {
                data[0].CountryList = masterModel.GetCountry().Select(c => new CountryViewModel { guid = c.guid, name = c.name }).OrderBy(c => c.name).ToList();

                data[0].StateList=masterModel.GetState(Convert.ToString(data[0].Country_Guid)).Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name).ToList();
            }
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult SearchCitySearchDetails(CITYViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCityDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertCityData(CITYViewModel cityModel)
        {
            cityModel.CreatedUser = SessionParam.UserID;
            string result = masterModel.InsertCityData(cityModel);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }

}