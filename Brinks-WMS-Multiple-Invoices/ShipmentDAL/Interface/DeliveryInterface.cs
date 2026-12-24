using ShipmentModel;
using ShipmentModel.Delivery;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentDAL.Interface
{
    public interface DeliveryInterface
    {
        List<ReleaseOrder> getReleaseOrder(ReleaseOrderSearch obj);
        string ROCancel(CancelReleaseOrderHeader header, ReleaseOrderDocument docs);
        string ROapproved(string shipment_id, int approvedby);
        #region---Delivery Order Code------
        ///Ashish shirole
        ///09-04-2018
        string DOcancel(string DO_Guid, string CancelRemarks, int cancelby);
        List<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryList();
        List<ShipmentModel.Delivery.Do_ViewModel> Get_SearchDeliveryOrderList(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate);
        string DOapproved(string DO_Guid, int approvedby);
        #endregion

        List<ShipmentModel.Delivery.ShipmentForReleaseOrder> getShipmentForReleaseOrder(string branchid);
        string InsertReleaseOrderHeader(InsertReleaseOrderHeader obj);

        List<ShipmentModel.Delivery.DoCreation_Viewmodel> GetDo_orderCreationList(string branchid ,string delivery_Id,int ShipmentCategory);
        List<ShipmentModel.Delivery.DeliveryTypeList> GetDeliveryTypelist();
        List<ShipmentModel.Delivery.BrinksCutodian> GetListBrinksCutodian(string branchid);
        List<ShipmentModel.Delivery.RouteList> GetRouteList(string branchid);
        string Insert_DeliveryOrder(ShipmentModel.Delivery.DoInsert_Viewmodel objdo, DataTable dorolist,DataTable invoices,DataTable roDoMapList);

        DataSet getROPackingListData(string shipmentid, string hawbid, string releaseorder_Guid, DataTable invoiceList);
        int InsertReleaseOrderPackingList(DataTable dt, int userid, Guid shipmentid_Guid, Guid hawbid_Guid, Guid releaseorder_Guid);

        int uploadRODocument(ReleaseOrderDocument obj);

        string Insert_DoUpload(DO_DocumentUpload filelist);

        DataSet GetRODetailForEDIT(string ROId);
        Dictionary<string, string> saveReleaseOrderCommonData(InsertReleaseOrderHeader obj, DataTable dt, DataTable invoiceUdt, decimal? weightdifference, string weightdifferenceremark);


        #region DeliveryOut Vishal
        List<ShipmentModel.ShipDetailModel.TblStatus> GetStatusListDeliveryOutRepo();
        List<DeliveryOutModel> GetDeliveryOutDataRepo(string statusearch, string mawbno, string Shipper, string Consignee, string branchId, string deliveryfromdate, string deliverytodate);
        DeliveryOutModel getDeliveryOutDetailsRepo(string deliveryOutId);
        List<DeliveryOutModel> GetVehiclesRepo();
        int SaveDeliveryOutDataRepo(DeliveryOutModel model);
        int uploadPODDocumentRepo(DeliveryOutDocument obj);
        List<DeliveryOutDocument> GetDeliveryOutDocumentRepo(string id);
        #endregion
    }
}
