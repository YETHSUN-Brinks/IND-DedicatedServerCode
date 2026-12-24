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
    public class FlightController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        // GET: Flight
        [NoDirectAccessAttribute]
        public ActionResult FlightIndex()
        {
            return View();
        }

        public ActionResult FlightCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult FlightBind([DataSourceRequest] DataSourceRequest request)
        {
            FlightViewModel cmd = new FlightViewModel();
            var data = masterModel.getFlightDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetFromCountryList()
        {
            var coGroup = masterModel.GetCountry();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromAirportList(string country_guid)
        {
            var coGroup = masterModel.GetAirport(country_guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromAirportListByCountry(string country_guid)
        {
            var coGroup = masterModel.GetAirportByCountry(country_guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetToCountryList()
        {
            var coGroup = masterModel.GetCountry();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetToAirportList(string country_guid)
        {
            var coGroup = masterModel.GetAirport(country_guid);


            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetToAirportListCountry(string country_guid)
        {
            var coGroup = masterModel.GetAirportByCountry(country_guid);


            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetToAirLineList()
        {
            var coGroup = masterModel.GetAirLine();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetToCityList(string airport_guid)
        {
            var coGroup = masterModel.GetToCity(airport_guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetFromCityList(string airport_guid)
        {
            var coGroup = masterModel.GetFromCity(airport_guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getFlightDetailData(string id)
        {
            FlightViewModel cmd = new FlightViewModel();
            cmd.FlightGuid = Guid.Parse(id);
            var data = masterModel.getFlightDetails(cmd);
            if (data != null)
            {
                if (data.Count > 0)
                {
                    data[0].FromAirportList = masterModel.GetAirportByCountry(Convert.ToString(data[0].fromCountry_guid)).Select(c => new AirPortViewModel
                    {
                        guid = c.guid,
                        name = c.name
                    }).OrderBy(c => c.name).ToList();

                    data[0].ToAirportList = masterModel.GetAirportByCountry(Convert.ToString(data[0].toCountry_guid)).Select(c => new AirPortViewModel
                    {
                        guid = c.guid,
                        name = c.name
                    }).OrderBy(c => c.name).ToList();
                }
            }
            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertFlightDetailData(FlightViewModel fvm)
        {
            fvm.AddedByUser = SessionParam.UserID;
            var data = masterModel.InsertFlightDetail(fvm);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchFlightDetails(FlightViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getFlightDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
    }
}