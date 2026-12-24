using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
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
    public class CustomerGroupController : Controller
    {
        MasterDataInfo masterModel = new MasterDataInfo();
        // GET: CustomerGroup
        [NoDirectAccessAttribute]
        public ActionResult CustomerGroupIndex()
        {
            return View();
        }

        public ActionResult CustomerGroupCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }

        public JsonResult BindCustomerGroupList([DataSourceRequest] DataSourceRequest request, CustomerGroupModel customerGroupModelObj = null)
        {
            var data = masterModel.GetCustomerGroupMasterList(customerGroupModelObj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public JsonResult BindCustomerGroupListDropDown()
        {
            var list = masterModel.GetCustomerGroupList();
            list = list.OrderBy(o => o.Customer_Group_Name.Trim()).ToList();
            return Json(list.Select(c => new { Guid = c.GUID, Name = c.Customer_Group_Name }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult BindCustomerGroupListDropDownNew()
        {
            var list = masterModel.GetCustomerGroupListNew();
            return Json(list.Select(c => new { Guid = c.GUID, Name = c.Customer_Group_Name }), JsonRequestBehavior.AllowGet);
        }
        public JsonResult InsertCustomerGroupMaster(CustomerGroupModel customerGroupModelObj)
        {
            customerGroupModelObj.Added_By = Convert.ToInt32(SessionParam.UserID);
            var data = masterModel.InsertCustomerGroupMaster(customerGroupModelObj);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCustomerGroupMasterDetail(string id)
        {
            CustomerGroupModel customerGroupModelObj = new CustomerGroupModel();
            customerGroupModelObj.GUID = Guid.Parse(id);
            var data = masterModel.GetCustomerGroupMasterList(customerGroupModelObj);
            return Json(data[0], JsonRequestBehavior.AllowGet);
        }
    }
}