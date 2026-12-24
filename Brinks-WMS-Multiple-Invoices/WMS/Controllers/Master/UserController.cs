using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using ShipmentModel;
using ShipmentBAL;
using Newtonsoft.Json;
using WMS.CustomAuthentication;
using System.Data;
using WMS.Models;
using ShipmentModel.ViewModel;
using System.Runtime.Serialization;
using System.Collections;
using System.Reflection;

namespace WMS.Controllers.Master
{
    [CustomAuthorizationAttribute]
    public class UserController : Controller
    {
        DataInfo _shipmentmodel = new DataInfo();
        MasterDataInfo masterModel = new MasterDataInfo();

        // GET: User
        [NoDirectAccessAttribute]
        public ActionResult UserIndex()
        {
            return View();
        }

        //[NoDirectAccessAttribute]
        public ActionResult CustomerUserIndex()
        {
            return View();
        }

        [NoDirectAccessAttribute]
        public ActionResult GroupIndex()
        {
            return View();
        }

        [NoDirectAccessAttribute]
        public ActionResult PageIndex()
        {
            return View();
        }


        [NoDirectAccessAttribute]
        public ActionResult PermissionIndex()
        {
            return View();
        }

        [NoDirectAccessAttribute]
        public ActionResult GroupPermissionIndex()
        {
            return View();
        }

        public ActionResult GroupPermissionCreation(string id)
        {
            GroupPermissionViewModel model = new GroupPermissionViewModel();
            ViewBag.PermissionList = GetPermissionList();
            model.pageList = GetPageListDetails();
            model.permissionList = GetPermissionList();
            ViewBag.response = id;
            return View(model);
        }

        [HttpPost]
        public ActionResult GroupPermissionSearch( int? PageID, int? GroupID)
        {
            if(PageID ==null)
            {
                PageID = 0;
            }
            if (GroupID == null)
            {
                GroupID = 0;
            }
            GroupPermissionViewModel model = new GroupPermissionViewModel();
            var List = masterModel.getGroupPageList(PageID, GroupID);
            ViewBag.PermissionList = GetPermissionList();
            model.pageList = List.pageList; 
            model.permissionList = List.permissionList;
            model.PagePermissionIds = List.PagePermissionIds;
            return View("GroupPermissionCreation", model);


        }

        [HttpPost]
        public ActionResult GroupPagePermissionID(int? PageID1, int? GroupID1)
        {
            if (PageID1 == null)
            {
                PageID1 = 0;
            }
            if (GroupID1 == null)
            {
                GroupID1 = 0;
            }
            GroupPermissionViewModel model = new GroupPermissionViewModel();
            var List = masterModel.getGroupPageList(PageID1, GroupID1);

            return Json(List, JsonRequestBehavior.AllowGet);


        }
        public ActionResult UserCreation(string id)
        {
            ViewBag.BranchList = GetBranchList();
            ViewBag.response = id;
            return View();
        }

        public ActionResult CustomerUserCreation(string id)
        {
            
            ViewBag.response = id;
            return View();
        }

        //public ActionResult GetBranchListByCountry(string Country_Guid)
        //{
        //    try
        //    {
        //        List<BranchList_ViewModel> BranchList = new List<BranchList_ViewModel>();

        //        BranchList = masterModel.getBranchListByCountry(Country_Guid);
        //        ViewBag.BranchList = masterModel.getBranchListByCountry(Country_Guid);

        //        //return Json(BranchList, JsonRequestBehavior.AllowGet);
        //        return PartialView("GetAllBranchByCountry.cshtml", ViewBag.BranchList);
        //    }
        //    catch (Exception ex)
        //    {
        //        return null;
        //    }
        //}

        [HttpPost]
        public PartialViewResult GetAllBranchByCountry(string Country_Guid)
        {
            ViewBag.BranchList = masterModel.getBranchListByCountry(Country_Guid);
            return PartialView(ViewBag.BranchList);
        }

        public ActionResult GroupCreation(string id)
        {
            ViewBag.PageList = GetPageListDetails();
            ViewBag.response = id;
            return View();
        }

        public ActionResult PageCreation(string id)
        {
            ViewBag.PermissionList = GetPermissionList();
            ViewBag.response = id;
            return View();
        }



        public ActionResult PermissionCreation(string id)
        {
            ViewBag.response = id;
            return View();
        }



        public JsonResult GetUserDetails([DataSourceRequest] DataSourceRequest request, UserMaster obj)
        {

            var data = masterModel.getUserDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetCustomerUserDetails([DataSourceRequest] DataSourceRequest request, CustomerUserMaster obj)
        {

            var data = masterModel.getCustomerUserDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }


        public JsonResult GetGroupDetails([DataSourceRequest] DataSourceRequest request, GroupMaster obj)
        {

            var data = masterModel.getGroupDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetGroupPermissionDetails([DataSourceRequest] DataSourceRequest request, GroupPermissionMaster obj)
        {

            var data = masterModel.getGroupPermissionDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetPageDetails([DataSourceRequest] DataSourceRequest request, PageMaster obj)
        {

            var data = masterModel.getPageDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        public JsonResult GetPermssionDetails([DataSourceRequest] DataSourceRequest request, PermssionModel obj)
        {

            var data = masterModel.getPermissionDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }


        public JsonResult GetPermssionDetailss(int id)
        {
            PermssionModel cmd = new PermssionModel();
            cmd.PermissionId = id;
            var data = masterModel.getPermissionDetails(cmd);
            var res = JsonConvert.SerializeObject(data);

            return Json(data, JsonRequestBehavior.AllowGet);

        }

        public JsonResult SearchPermissionSearchDetails(PermssionModel obj, [DataSourceRequest] DataSourceRequest request)
        {
            var data = masterModel.getPermissionDetails(obj);
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPageList()
        {

            var PageList = masterModel.GetPageList();

            return Json(PageList, JsonRequestBehavior.AllowGet);
        }

        public List<BranchList_ViewModel> GetBranchList()
        {

            var BranchList = masterModel.getBranchList();

            return BranchList;
        }

        public List<PagePermissionMaster> GetPermissionList()
        {

            var PermissionList = masterModel.getPermissionList();

            return PermissionList;
        }

        public List<PageMaster> GetPageListDetails()
        {

            var PageList = masterModel.GetPageList();

            return PageList;
        }

        public JsonResult GetGroupList()
        {

            var GroupList = masterModel.GetGroupList();

            return Json(GroupList, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ChekUser(string UserName,string EmpName)
        {
            
            GADServiceRef.GADLoginServiceClient client = new GADServiceRef.GADLoginServiceClient();
            var IUserList = client.GetUserList(UserName);
           // Array Isauthenticated = client.GetUserList(UserName);
            List<object> data = new List<object>();
            Dictionary<string, string> listdata = new Dictionary<string, string>();
            List<UserGADModel> listUserGADModel = new List<UserGADModel>();
            int i = 0;
            foreach (dynamic sap in IUserList)
            {
                try
                {
                    if (IUserList[i].username != null)
                    {
                        ExtensionDataObject a = IUserList[i].ExtensionData;
                        PropertyInfo membersProperty = typeof(ExtensionDataObject).GetProperty("Members", BindingFlags.NonPublic | BindingFlags.Instance);
                        IList members = (IList)membersProperty.GetValue(a, null);

                        PropertyInfo valueProperty = members[0].GetType().GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
                        object value = valueProperty.GetValue(members[0], null);

                        PropertyInfo innerValueProperty = value.GetType().GetProperty("Value", BindingFlags.Public | BindingFlags.Instance);
                        var innerValue = innerValueProperty.GetValue(value, null);

                        listUserGADModel.Add(new UserGADModel
                        {
                            email = sap.email,
                            empname = sap.empname,
                            username = sap.username,
                            employeeid = innerValue.ToString()
                        });                      
                    }
                }
                catch (Exception)
                {
                }
                i++;
            }
            if (string.IsNullOrEmpty(EmpName))
            {
                return Json(listUserGADModel, JsonRequestBehavior.AllowGet);
            }
            else {
                return Json(listUserGADModel.Where(c => c.username == EmpName), JsonRequestBehavior.AllowGet);
            }
            
        }

        public JsonResult InsertUser(UserMaster obj, int[] BranchList, Array ApplicationAccess, string Userid)
        {
            if (Userid == "")
            {
                obj.Userid = 0;
            }
            else
            {
                obj.Userid = Convert.ToInt16(Userid);
            }
            if (obj.UserStatus == "Active")
            {
                obj.UserStatus = "1";
            }
            else
            {
                obj.UserStatus = "0";
            }
            obj.BranchIds = string.Join(",", BranchList);
            var data = masterModel.InsertUpdateUser(obj);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertCustomerUser(CustomerUserMaster obj)
        {
            if (obj.UserName == null)
            {
                obj.UserName = "";
            }
            
          
            if (obj.isauthonticationval == "Yes")
            {
                obj.isauthontication = 1;
            }
            else
            {
                obj.isauthontication = 0;
            }

            if (obj.IsOTPRequiredval == "Yes")
            {
                obj.isOTPRequired = 1;
            }
            else
            {
                obj.isOTPRequired = 0;
            }

            var res = masterModel.InsertUpdateCustomerUser(obj);
            //return Json(data, JsonRequestBehavior.AllowGet);
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;
        }


        public JsonResult InsertGroup(GroupMaster obj)
        {


            var data = masterModel.InsertUpdateGroup(obj);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertGroupPermission(List<GroupPermissionMaster> PermissionIds, int PageID, int GroupID)
        {

            DataTable permissionList = null;
            if(PermissionIds != null) {
                permissionList = _shipmentmodel.CreateDataTable(PermissionIds);
                permissionList.Columns.Remove("PageName");
                permissionList.Columns.Remove("GroupName");
                permissionList.Columns.Remove("PermissionName");
            }
               
            var data = masterModel.InsertUpdateGroupPermission(permissionList, PageID, GroupID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult InsertPage(PageMaster obj, List<PagePermissionMaster> PermissionIds)
        {
            DataTable permissionList = null;
            if (PermissionIds != null)
            {
                permissionList = _shipmentmodel.CreateDataTable(PermissionIds);
                permissionList.Columns.Remove("PageId");
            }
            var data = masterModel.InsertUpdatePage(obj, permissionList);
            return Json(data, JsonRequestBehavior.AllowGet);
        }


        public JsonResult InsertPermission(PermssionModel obj)
        {
            var data = masterModel.InsertUpdatePermission(obj);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getUserDetailsData(string id)
        {
            UserMaster cmd = new UserMaster();
            cmd.Userid = Convert.ToInt16(id);
            var data = masterModel.getUserDetails(cmd);
            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getCustomerUserDetailsData(Guid id)
        {
            CustomerUserMaster cmd = new CustomerUserMaster();
            cmd.GUID = id;
            var data = masterModel.getCustomerUserDetails(cmd);
            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult getPageDetailsData(string id)
        {
            List<string> res = new List<string>();
            PageMaster cmd = new PageMaster();
            cmd.PageId = Convert.ToInt16(id);
            var obj = masterModel.getPageDetailsEdit(cmd);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        public string DataTableToJSONWithJSONNet(DataTable table)
        {
            string JSONString = string.Empty;
            JSONString = JsonConvert.SerializeObject(table);
            return JSONString;
        }

        [HttpPost]
        public JsonResult getGroupDetailsData(string id)
        {
            List<string> res = new List<string>();
            GroupMaster cmd = new GroupMaster();
            cmd.GroupId = Convert.ToInt16(id);
            var obj = masterModel.getGroupDetailsEdit(cmd);
            for (int i = 0; i < obj.Tables.Count; i++)
            {
                res.Add(DataTableToJSONWithJSONNet(obj.Tables[i]));
            }
            var jsonResult = Json(res, JsonRequestBehavior.AllowGet);
            jsonResult.MaxJsonLength = int.MaxValue;
            return jsonResult;

        }

        public JsonResult GetCountries()
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = masterModel.GetCountrylists();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }), JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetBranchByCountry(string Country_Guid)
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = masterModel.GetBranchByCountry(BranchId, Country_Guid);

            return Json(coGroup.Select(c => new { branchid = c.branchid, branchname = c.branchname }), JsonRequestBehavior.AllowGet);
        }

        public ActionResult ColomnPermissionIndex()
        {
            return View();
        }

        public ActionResult ColomnPermissionCreation(string id)
        {
            ViewBag.ColomnList = GetColomnList();
            ViewBag.response = id;
            return View();
        }
        public JsonResult GetUsers()
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = masterModel.GetUserlists();

            return Json(coGroup.Select(c => new { userid = c.userid, username = c.username }), JsonRequestBehavior.AllowGet);
        }
        public List<ColomnListViewModel> GetColomnList()
        {
            var BranchList = masterModel.getColomnList();
            return BranchList;
        }

        public JsonResult InsertUpdateColomnAccess(UserMaster obj, int[] ColomnList, string Userid)
        {
            if (Userid == "")
            {
                obj.Userid = 0;
            }
            else
            {
                obj.Userid = Convert.ToInt16(Userid);
            }
            if (ColomnList != null)
            {
                obj.BranchIds = string.Join(",", ColomnList);
            }
            else
            {
                obj.BranchIds = string.Join(",", 0);
            }
            var data = masterModel.InsertUpdateColomnAccess(obj);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult getColomnPermissionDetails([DataSourceRequest] DataSourceRequest request)
        {

            var data = masterModel.getColomnPermissionDetails();
            return Json(data.ToDataSourceResult(request), JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public JsonResult getColomnDetailsData(string id)
        {
            ColomnPermissionMaster cmd = new ColomnPermissionMaster();
            cmd.userid = Convert.ToInt16(id);
            var data = masterModel.getColomnDetails(cmd);
            var res = JsonConvert.SerializeObject(data);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

    }
}