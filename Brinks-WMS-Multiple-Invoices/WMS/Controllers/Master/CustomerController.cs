using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Newtonsoft.Json;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WMS.CustomAuthentication;

namespace WMS.Controllers.Master
{
    [CustomAuthorizationAttribute]
    public class CustomerController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();

        #region-----------Customer---------------
        [NoDirectAccessAttribute]
        public ActionResult CustomerIndex()
        {
            return View();
        }
        
        public ActionResult CustomerCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult GetCustomerDetails(string id)
        {
            CustomerViewModel cmd = new CustomerViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getCustomerDetails(cmd);
            if (data != null)
            {
                if (data.Count > 0)
                {
                    data[0].StateList = masterModel.GetState(Convert.ToString(data[0].Country_Guid)).Select(s => new
                    {
                        guid = s.Guid,
                        name = s.Name
                    }).ToList();
                    data[0].CityList = masterModel.GetCity(Convert.ToString(data[0].State_Guid));
                }
            }
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult CustomerBind([DataSourceRequest] DataSourceRequest request)
        {
            CustomerViewModel cmd = new CustomerViewModel();
            var data = masterModel.getCustomerDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertCustomerData(CustomerViewModel obj)
        {
            //obj.CreatedUser = SessionParam.UserID;
            obj.Added_By = Convert.ToInt16(SessionParam.UserID);
            var data = masterModel.InsertCustomerData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCurrentCustomerDetails(CustomerViewModel obj)
        {
            var data = masterModel.GetCurrentCustomerDetails(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchCustomerSearchDetails(CustomerViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCustomerDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        //List Data Code
        public JsonResult GetCountrylist()
        {
            var coGroup = masterModel.GetCountry();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetStatelist(string Country_Guid)
        {
            var coGroup = masterModel.GetState(Country_Guid);

            return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStatelistDOM(string Country_Guid)
        {
            var coGroup = masterModel.GetStateDOM(Country_Guid);

            return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        //public JsonResult GetStatelistByCountry(string Country_Guid)
        //{
        //    var coGroup = masterModel.GetStatebyCountry(Country_Guid);

        //    return Json(coGroup.Select(c => new { guid = c.Guid, name = c.Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        //}

        public JsonResult GetCitylist(string State_Guid)
        {
            var coGroup = masterModel.GetCity(State_Guid);

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetSiteCode(string CityName, string SiteName)
        {
            List<SiteViewModel> data = new List<SiteViewModel>();
            data = masterModel.GetSiteCodeList(CityName, SiteName);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCustomerGroupList()
        {
            var customerMasterGroup = masterModel.GetCustomerGroupMasterList();

            return Json(customerMasterGroup.Select(c => new { guid = c.GUID, name = c.Customer_Group_Name }).OrderBy(c => c.name), JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region---------AuthorizePerson----------
        [NoDirectAccessAttribute]
        public ActionResult AuthorizePersonIndex()
        {
            return View();
        }

        public ActionResult AuthorizePersonCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult AuthorizePersonBind([DataSourceRequest] DataSourceRequest request)
        {
            AuthorizePersonViewModel cmd = new AuthorizePersonViewModel();
            var data = masterModel.getAuthorizePersonDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetAuthorizePersonDetails(string id)
        {
            AuthorizePersonViewModel cmd = new AuthorizePersonViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getAuthorizePersonDetails(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertAuthorizePersonGroupData(AuthorizePersonViewModel obj)
        {
            obj.CreatedUser = SessionParam.UserID;
            var data = masterModel.InsertAuthorizePersonData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SearchAuthorizePersonSearchDetails(AuthorizePersonViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getAuthorizePersonDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetCustomer(string CustomerName, string CustomerCity)
        {
            List<Customer_ViewModel> res = new List<Customer_ViewModel>();
            res = masterModel.GetCustomerList(CustomerName, CustomerCity);
            //return Json(res.Where(x => x.MasterCountryName == "INDIA"), JsonRequestBehavior.AllowGet);
            return Json(res, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region------------Customer Master Login---------------
        [NoDirectAccessAttribute]
        public ActionResult CustomerMasterIndex()
        {
            return View();
        }

        public ActionResult CustomerMasterCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult CustomerMasterBind([DataSourceRequest] DataSourceRequest request)
        {
            CustomerMasterViewModel cmd = new CustomerMasterViewModel();
            var data = masterModel.getCustomerMasterDetails(cmd);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult SearchCustomerMasterSearchDetails(CustomerMasterViewModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getCustomerMasterDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCustomerMasterDetails(string id)
        {
            CustomerMasterViewModel cmd = new CustomerMasterViewModel();
            cmd.Guid = Guid.Parse(id);
            var data = masterModel.getCustomerMasterDetails(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult InsertCustomerMasterGroupData(CustomerMasterViewModel obj)
        {
            obj.addedby = SessionParam.UserID;
            var data = masterModel.InsertCustomerMasterData(obj);

            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}