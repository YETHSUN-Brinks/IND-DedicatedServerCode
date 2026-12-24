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
    public class StorageController : Controller
    {
        //Addedby Pravin 19112018
        MasterDataInfo masterModel = new MasterDataInfo();

        public JsonResult GetCountrylist()
        {
            var coGroup = masterModel.GetCountry();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }


        #region---------BrinksSite----------
        [NoDirectAccessAttribute]
        public ActionResult BrinksSiteIndex()
        {
            return View();
        }

        public ActionResult BrinksSiteCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult BrinksSiteBind([DataSourceRequest] DataSourceRequest request)
        {
            BrinksSiteViewModel cmd = new BrinksSiteViewModel();
            var data = masterModel.GetBrinksSiteMaster(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetBrinksSiteDetails(string id)
        {
            BrinksSiteViewModel cmd = new BrinksSiteViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.GetBrinksSiteMaster(cmd);
            if (data != null && data.Count > 0)
            {
                data[0].CityList = masterModel.GetCitiesByCountry(Convert.ToString(data[0].Country_Guid));
            }
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchBrinksSiteSearchDetails(BrinksSiteViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.GetBrinksSiteMaster(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertSiteData(BrinksSiteViewModel siteModel)
        {
            var data = masterModel.InsertSiteData(siteModel);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult GetCitiesByCountry(string countryGuid)
        {
            var data = masterModel.GetCitiesByCountry(countryGuid);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region---------Vault----------
        [NoDirectAccessAttribute]
        public ActionResult VaultIndex()
        {
            return View();
        }

        public ActionResult VaultCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult VaultBind([DataSourceRequest] DataSourceRequest request)
        {
            VaultViewModel cmd = new VaultViewModel();
            var data = masterModel.GetVault(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getVaultDetails(string id)
        {
            VaultViewModel cmd = new VaultViewModel();
            cmd.guid = Guid.Parse(id);
            var data = masterModel.GetVault(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult SearchVaultSearchDetails(VaultViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.GetVault(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region---------AREA----------
        [NoDirectAccessAttribute]
        public ActionResult AreaIndex()
        {
            return View();
        }

        public ActionResult AreaCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult AreaBind([DataSourceRequest] DataSourceRequest request)
        {
            AreaViewModel cmd = new AreaViewModel();
            var data = masterModel.getArea(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getAreaDetails(string id)
        {
            AreaViewModel cmd = new AreaViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getArea(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }


        public JsonResult GetSitelist()
        {
            var coGroup = masterModel.GetSite();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetVaultlist(string site_guid)
        {
            var coGroup = masterModel.GetVault(site_guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }


        public JsonResult InsertAreaData(AreaViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertAreaData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchAreaSearchDetails(AreaViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getArea(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region---------Position--------
        [NoDirectAccessAttribute]
        public ActionResult PositionIndex()
        {
            return View();
        }

        public ActionResult PositionCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult PositionBind([DataSourceRequest] DataSourceRequest request)
        {
            PositionViewModel cmd = new PositionViewModel();
            var data = masterModel.getPosition(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetArealist()
        {
            var coGroup = masterModel.GetArea();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getPositionDetails(string id)
        {
            PositionViewModel cmd = new PositionViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getPosition(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertPositionData(PositionViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertPositionData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchPositionSearchDetails(PositionViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getPosition(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region---------Stack----------
        [NoDirectAccessAttribute]
        public ActionResult StackIndex()
        {
            return View();
        }

        public ActionResult StackCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult StackBind([DataSourceRequest] DataSourceRequest request)
        {
            StackViewModel cmd = new StackViewModel();
            var data = masterModel.getStack(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetPositionlist()
        {
            var coGroup = masterModel.GetPosition();

            return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getStackDetails(string id)
        {
            StackViewModel cmd = new StackViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getStack(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertStackData(StackViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertStackData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchStackSearchDetails(StackViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getStack(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        #endregion

    }
}