using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShipmentModel;
using ShipmentModel.ShipDetailModel;

namespace ShipmentDAL.Interface
{
    public interface ShipmentInterface
    {
       List<UserModel> Login(string UserName, string Password, string ddlCountry);
       List<ServiceType> getServiceType();
       List<Menu> dynamicMenu(int UserID);
        string PopulateMenuDataTable(int UserID);
        string GetDOMTreeView(DataTable dt);
       // string CreateTreeViewOuterParent(DataTable dt);
        string CreateTreeViewMenu(DataTable dt, string ParentNumber);
        List<CommodityViewModel> GetCommodity();
        //insert packinglist added by rupali
        int insertPackingListData(DataTable dt,int username,string shipmentid);
        List<Pakcingviewmodel> getPackingListData(string shipmentId);
        DataSet getShipmentDetailForEDIT(string shipmentId);
        ShipmentCreationListModel getShipmentDetailForView(string shipmentId);
        List<ShipmentCreationListModel> getshipmentDetails();
    }
}
