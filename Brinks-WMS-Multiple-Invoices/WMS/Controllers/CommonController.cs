using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using ShipmentBAL;
using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace WMS.Controllers
{
    public class CommonController : Controller
    {
        public CommonBAL _dataBal;
        CommonBAL _commonbal = new CommonBAL();
        MasterDataInfo masterModel = new MasterDataInfo();

        // GET: Common
        public ActionResult Index()
        {
            return View();
        }

        public IEnumerable<Customer_ViewModel> GetCousterMerList()
        {
            string Guid = "";
            var list = _commonbal.GetCustomerList(Guid);
            return list;
        }
        public ActionResult GetCousterMerList_Reader(string CountryID,[DataSourceRequest] DataSourceRequest request )
        {
            return Json(GetCousterMerList().ToDataSourceResult(request), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCousterMerListDropDown(string CountryID, [DataSourceRequest] DataSourceRequest request)
        {
            return Json(GetCousterMerList(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult SessionParameter(string groupid,string pageName)
        {
            var list = _commonbal.GetPermission(groupid, pageName);
            StringBuilder a = new StringBuilder();
            for (int i = 0; i <= list.Count-1; i++) {
                if (i==0)
                {
                    a.Append(list[i].AccessName);
                }
                else {
                    a.Append(",");
                    a.Append(list[i].AccessName);
                }
                
            }
            SessionParam.Permission = a.ToString();
            //a = list.Where(c => c.IsVisible == 1).ToString();
            return Json("", JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetCountries()
        {
            string BranchId = SessionParam.User_BranchIDs;
            var coGroup = masterModel.GetCountrylists();

            return Json(coGroup.Select(c => new { guid = c.guid, name = c.name }), JsonRequestBehavior.AllowGet);
        }

    }
}