using ShipmentDAL;
using ShipmentDAL.Repository;
using ShipmentModel;
using ShipmentModel.Delivery;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ShipmentBAL
{
    public class DeliveryDataInfo
    {
        public DataAccess _dbConn;
        public DeliveryRepository _Data;
        public DeliveryDataInfo()
        {
            _dbConn = new DataAccess();
            _Data = new DeliveryRepository(_dbConn);
        }
       
        public string ROCancel(CancelReleaseOrderHeader header, ReleaseOrderDocument docs)
        {
            var result = _Data.ROCancel(header, docs);
            return result;
        }
        public string ROapproved(string RO_id, int userid)
        {
            var result = _Data.ROapproved(RO_id, userid);
            return result;
        }
        #region ----------Delerivery order ----------
        /// <summary>
        /// ashish shirole
        /// 09-04-2018
        /// </summary>
        public List<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryOrderList()
        {
            var result = _Data.GetDeliveryList();
            return result;
        }
        public List<ShipmentModel.Delivery.Do_ViewModel> Get_SearchDeliveryOrderList(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            var result = _Data.Get_SearchDeliveryOrderList(statusearch, mawbno, Shipper, Consignee, Branch, DeliveredFromDate, DeliveredTodate);
            return result;
        }
        public string DOcancel(string DO_Guid,string CancelRemarks, int cancelby)
        {
            var result = _Data.DOcancel(DO_Guid, CancelRemarks, cancelby);
            return result;
        }
        public string DOapproved(string DO_Guid, int approvedby)
        {
            var result = _Data.DOapproved(DO_Guid, approvedby);
            return result;
        }
        #endregion

        #region-- Rupali 10-04-2018 code---
        public List<ShipmentForReleaseOrder> getShipmentForReleaseOrder(string brancheid)
        {

            try
            {
                var result = _Data.getShipmentForReleaseOrder(brancheid);
                return result;
            }
            catch (Exception)
            {

                return null;
            }
            
        }
        public List<ShipmentForOutBound> getInBoundBoundShipmentForOutBound(string brancheid,string Customer_Group_Guid)
        {
            var result = _Data.getInBoundBoundShipmentForOutBound(brancheid, Customer_Group_Guid);
            return result;
        }

        public Dictionary<string, string> EODProcessMandatory(int branchid,string EODDate)
        {
            var result = _Data.EODProcessMandatory(branchid,EODDate);
            return result;
        }

        public string InsertReleaseOrderHeader(InsertReleaseOrderHeader obj, DataTable invoiceList)
        {
            var result = _Data.InsertReleaseOrderHeader(obj,invoiceList);
            return result;
        }
        public string UpdateReleaseOrderHeader(InsertReleaseOrderHeader obj, DataTable invoiceList)
        {
            var result = _Data.UpdateReleaseOrderHeader(obj,invoiceList);
            return result;
        }
        #endregion

        public string InsertOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)

        {

            var result = _Data.InsertOutBoundReleaseOrderHeader(obj);

            return result;

        }
        public string UpdateOutBoundReleaseOrderHeader(InsertReleaseOrderHeader obj)

        {

            var result = _Data.UpdateOutBoundReleaseOrderHeader(obj);

            return result;

        }
        //Ashish code10-04-2018
        public List<ShipmentModel.Delivery.DoCreation_Viewmodel> GetDo_orderCreationList(string brachid, string delivery_Id, int ShipmentCategory)
        {
            var result = _Data.GetDo_orderCreationList(brachid, delivery_Id, ShipmentCategory);
            return result;
        }
        public List<ShipmentModel.Delivery.DeliveryTypeList> GetDeliveryTypeList()
        {
            var result = _Data.GetDeliveryTypelist();
            return result;
        }
        public List<ShipmentModel.Delivery.BrinksCutodian> GetBrinksCutodian(string branchid)
        {
            var result = _Data.GetListBrinksCutodian(branchid);
            return result;
        }
        public List<ShipmentModel.Delivery.RouteList> GetRouteList(string branchid)
        {
            var result = _Data.GetRouteList(branchid);
            return result;
        }
        public string Insert_DeliveryOrder(DoInsert_Viewmodel objdo, DataTable dorolist, DataTable invoices,DataTable roDoMapList)
        {
            var res = _Data.Insert_DeliveryOrder(objdo, dorolist, invoices, roDoMapList);
            return res;
        }
        public string Update_DeliveryOrder(DoInsert_Viewmodel objdo, DataTable dorolist, DataTable Uniqueinvoices,DataTable DOROMapList)
        {
            var res = _Data.Update_DeliveryOrder(objdo, dorolist, Uniqueinvoices, DOROMapList);
            return res;
        }
        public List<ShipmentModel.Delivery.InterCity_ViewModel> GetInterCityDataList()
        {
            var result = _Data.GetInterCityDataList();
            return result;
        }
        //end
        //Ashish code 11-04-2018
        //public List<DO_packinglist> Dopackinglist_Shipmet(string shipmentid_Guid, string hawbid_Guid, DataTable objromap, string delivery_Id)
        //{
        //    var res = _Data.Dopackinglist_Shipmet(shipmentid_Guid, hawbid_Guid, objromap, delivery_Id);
        //    return res;
        //}
        public DataSet Dopackinglist_Shipmet(string shipmentid_Guid, string hawbid_Guid, string shipmentcontrollercode, DataTable objromap, string delivery_Id, string bar_type_Guid)
        {
            var res = _Data.Dopackinglist_Shipmet(shipmentid_Guid, hawbid_Guid, shipmentcontrollercode, objromap, delivery_Id, bar_type_Guid);
            return res;
        }
        public DataSet DoRHSpackinglist_Shipmet(string shipmentid_Guid, string delivery_Id)
        {
            var res = _Data.DoRHSpackinglist_Shipmet(shipmentid_Guid, delivery_Id);
            return res;
        }
        public string Insert_DoPackinglist(DataTable dt_dopacking)
        {
            var res = _Data.Insert_DoPackinglist(dt_dopacking);
            return res;
        }

        //end
        public DataSet getROPackingListData(string shipmentid, string hawbid, string releaseorder_Guid, DataTable invoiceList)
        {
            var res = _Data.getROPackingListData(shipmentid, hawbid, releaseorder_Guid,invoiceList);
            return res;
        }
        public DataSet getROInvoiceListData(string shipmentid, string hawbid, string releaseorder_Guid, DataTable invoiceList)
        {
            var res = _Data.getROInvoiceListData(shipmentid, hawbid, releaseorder_Guid, invoiceList);
            return res;
        }
        public DataSet getOutBoundPackingListData(string shipmentid, string hawbid, string outboundshipment_Guid)
        {
            var res = _Data.getOutBoundPackingListData(shipmentid, hawbid, outboundshipment_Guid);
            return res;
        }
        public DataSet getPCROPackingListData(string shipmentid, string hawbid, string releaseorder_Guid, string Cancel_Guid, DataTable invoiceList)
        {
            var res = _Data.getPCROPackingListData(shipmentid, hawbid, releaseorder_Guid, Cancel_Guid, invoiceList);
            return res;
        }
        public DataSet getPCROInvoiceListData(string shipmentid, string hawbid, string releaseorder_Guid, string Cancel_Guid)
        {
            var res = _Data.getPCROInvoiceListData(shipmentid, hawbid, releaseorder_Guid, Cancel_Guid);
            return res;
        }
        public int InsertReleaseOrderPackingList(DataTable obj, int userid, Guid shipmentid_Guid, Guid hawbid_Guid, Guid releaseorder_Guid)
        {
            var res = _Data.InsertReleaseOrderPackingList(obj, userid, shipmentid_Guid, hawbid_Guid, releaseorder_Guid);
            return res;
        }
        public int uploadRODocument(ReleaseOrderDocument obj)
        {
            var res = _Data.uploadRODocument(obj);
            return res;
        }
        public string Insert_DoUpload(DO_DocumentUpload filelist)
        {
            var res = _Data.Insert_DoUpload(filelist);
            return res.ToString();
        }
        public DataSet GetRODetailForEDIT(string ROId)
        {
            var res = _Data.GetRODetailForEDIT(ROId);
            return res;
        }
        public DataSet GetDODocuments(string DOId)
        {
            var res = _Data.GetDODocuments(DOId);
            return res;
        }
        
        public DataSet GetOBDetailForEDIT(string OBId)
        {
            var res = _Data.GetOBDetailForEDIT(OBId);
            return res;
        }
        public DataSet GetDelivery_ShipmentID(string DO_Guid)
        {
            var res = _Data.GetDelivery_ShipmentID(DO_Guid);
            return res;
        }
        public Dictionary<string, string> saveReleaseOrderCommonData(InsertReleaseOrderHeader header, DataTable dt ,DataTable invoiceUdt, decimal? weightdifference, string weightdifferenceremark)
        {
            var res = _Data.saveReleaseOrderCommonData(header, dt,invoiceUdt, weightdifference, weightdifferenceremark);
            return res;
        }
        public string InsertUpdateCommon_DeliveryData(DoInsert_Viewmodel objdo, DataTable dt_dopacking, DataTable dorolist,DataTable Uniqueinvoices,DataTable dtROList, decimal? weightdifference, string weightdifferenceremark)
        {
            var res = _Data.InsertUpdateCommon_DeliveryData(objdo, dt_dopacking, dorolist, Uniqueinvoices, dtROList, weightdifference, weightdifferenceremark);
            return res.ToString();
        }
        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorization_DeliveryCustomer(string deliveryGuid)
        {
            var res = _Data.GetAuthorization_DeliveryCustomer(deliveryGuid);
            return res;
        }
        public DataSet importExcelData_DeliveryOrder(ShipmentModel.ShipDetailModel.DeliveryExcelUpload_Insert model,DataTable dt, DataTable dtpackinglist, string filepath, string strFileName, int v)
        {
            var res = _Data.importExcelData_DeliveryOrder(model, dt, dtpackinglist, filepath, strFileName, v);
            return res;
        }
        public DataSet importROExcelData(ReleaseOrder model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importROExcelData(model, dt, dtpackinglist, filepath, filename, uploadedby);
            return result;
        }
        public DataSet importOBExcelData(OutBound model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importOBExcelData(model, dt, dtpackinglist, filepath, filename, uploadedby);
            return result;
        }
        public DataSet ExportPackingListData(string MawbNo)
        {
            var result = _Data.ExportPackingListData(MawbNo);
            return result;
        }
        public DataSet importVTExcelData(OutBound model, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importVTExcelData(model, dt, dtpackinglist, filepath, filename, uploadedby);
            return result;
        }
        #region DeliveryOut Vishal
        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatusListDeliveryOutBAL()
        {
            var result = _Data.GetStatusListDeliveryOutRepo();
            return result;
        }
        public List<DeliveryOutModel> GetDeliveryOutDataBAL(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string deliveryfromdate, string deliverytodate)
        {
            var result = _Data.GetDeliveryOutDataRepo(statusearch, mawbno, Shipper, Consignee, Branch, deliveryfromdate, deliverytodate);
            return result;
        }
        public DeliveryOutModel getDeliveryOutDetailsBAL(string deliveryorder_Guid)
        {
            var result = _Data.getDeliveryOutDetailsRepo(deliveryorder_Guid);
            return result;
        }
        public List<DeliveryOutModel> GetVehiclesBAL()
        {
            var result = _Data.GetVehiclesRepo();
            return result;
        }
        public int SaveDeliveryOutDataBAL(DeliveryOutModel model)
        {
            var result = _Data.SaveDeliveryOutDataRepo(model);
            return result;
        }
        public int uploadPODDocumentBAL(DeliveryOutDocument obj)
        {
            var res = _Data.uploadPODDocumentRepo(obj);
            return res;
        }
        //public List<DeliveryOutDocument> GetDeliveryOutDocumentBAL(string id)
        //{
        //    var result = _Data.GetDeliveryOutDocumentRepo(id);
        //    return result;
        //}
        public List<DeliveryOutDocument> GetDeliveryOutDocumentBAL(string id)
        {
            var result = _Data.GetDeliveryOutDocumentRepo(id);
            return result;
        }

        public List<DeliveryOutDocument> GetDeliveredDODocumentBAL(string id)
        {
            var result = _Data.GetDeliveredDODocument(id);
            return result;
        }

        //public List<DeliveryOutDocument> GetDeliveryOutDocumentBAL(string id)
        //{
        //    var result = _Data.GetDeliveredDODocument(id);
        //    return result;
        //}



        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorizelist()
        {
            var result = _Data.GetAuthorizelist();
            return result;
        }
        public DataSet GetTableCount()
        {
            var result = _Data.GetTableCount();
            return result;
        }
        #endregion
        public List<ShipmentModel.Delivery.Do_ViewModel> GetDo_orderCreationList_RO(string shipmentid_Guid)
        {
            var result = _Data.GetDo_orderCreationList_RO(shipmentid_Guid);
            return result;
        }
        public DataSet GetReport()
        {
            var result = _Data.GetReport();
            return result;
        }
        public List<ShipmentModel.Delivery.Reasion_ViewModel.ResionList> GetResion_List()
        {
            var res = _Data.GetResion_List();
            return res;
        }
        public string RORejected(string rO_id, int userid, string remarks, int rejectedreasonid)
        {
            var result = _Data.RORejected(rO_id, userid, remarks, rejectedreasonid);
            return result;
        }
        public List<ShipmentModel.Delivery.TblBarType> GetBagtype()
        {
            var result = _Data.GetBagtype();
            return result;
        }
        public List<ShipmentModel.Pakcingviewmodel> GetRO_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid, string outboundshipment_Guid)
        {
            var result = _Data.GetRO_PackingGrid_Bagtype(bar_type_Guid, shipmentid_Guid, hawbid_Guid, outboundshipment_Guid);
            return result;
        }
        public List<ShipmentModel.VaultTransfer.PackingListViewModel> GetVT_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid, string outboundshipment_Guid)
        {
            var result = _Data.GetVT_PackingGrid_Bagtype(bar_type_Guid, shipmentid_Guid, hawbid_Guid, outboundshipment_Guid);
            return result;
        }
        //public DataSet GetVT_PackingGrid_Bagtype(string bar_type_Guid, string shipmentid_Guid, string hawbid_Guid, string outboundshipment_Guid)
        //{
        //    var result = _Data.GetVT_PackingGrid_Bagtype(bar_type_Guid, shipmentid_Guid, hawbid_Guid, outboundshipment_Guid);
        //    return result;
        //}
        public List<ShipmentModel.Delivery.Ro_Do_Childmaster> GetDochild(string branchid, string shipmentid_Guid, string DeliveryGuid)
        {
            var result = _Data.GetDochild(branchid, shipmentid_Guid, DeliveryGuid);
            return result;
        }

        public List<ShipmentModel.InvoiceViewModel> GetInvoiceDetails(string shipmentid_Guid, string releaseid_Guid)
        {
            var result = _Data.GetInvoiceDetails(shipmentid_Guid,releaseid_Guid);
            return result;
        }


        public List<ShipmentModel.Delivery.InvoiceViewModelForDO> GetInvoiceDetailsForDO(string shipmentid_Guid, string releaseid_Guid, string DO_Guid)
        {
            var result = _Data.GetInvoiceDetailsForDO(shipmentid_Guid, releaseid_Guid, DO_Guid);
            return result;
        }
        public List<ShipmentModel.Delivery.InvoiceViewModelForDO> GetInvoiceDetailsForDOCCShipment(string shipmentid_Guid, string DO_Guid)
        {
            var result = _Data.GetInvoiceDetailsForDOCCShipment(shipmentid_Guid, DO_Guid);
            return result;
        }

        public List<DeliveryReport> SearchDelivery_Order(string branchid, string shipper_customer_guid, string consignee_customer_guid, string deliveryparty_guid, string deliveryorderDate_From, string deliveryorderDate_To, string deliverydate_From, string deliverydate_To, string mawbno)
        {
            var result = _Data.SearchDelivery_Order(branchid, shipper_customer_guid, consignee_customer_guid, deliveryparty_guid, deliveryorderDate_From, deliveryorderDate_To, deliverydate_From, deliverydate_To, mawbno);
            return result;
        }
        public List<BranchListReport> GetBranchList(string BranchIds)
        {
            var result = _Data.GetBranchList(BranchIds);
            return result;
        }
        public string InsertTrackingStatus(DataTable dt, Guid deliveryorder_Guid, Guid deliveryout_Guid, int statusid)
        {
            var result = _Data.InsertTrackingStatus(dt, deliveryorder_Guid, deliveryout_Guid, statusid);
            return result;
        }
        public List<ShipmentModel.Delivery.TblShipStatus> OutStatus(string deliveryorder, string deliveryout)
        {
            var result = _Data.OutStatus(deliveryorder, deliveryout);
            return result;
        }
        public string RollBackTrackingStatus(Guid deliveryorder, Guid deliveryout, int statusid)
        {
            var result = _Data.RollBackTrackingStatus(deliveryorder, deliveryout, statusid);
            return result;
        }
        public string CancelPartialReleaseOrder(CancelReleaseOrderHeader header, DataTable dt, ReleaseOrderDocument docs, DataTable invoiceList)
        {
            var res = _Data.CancelPartialReleaseOrder(header, dt,docs, invoiceList);
            return res;
        }
        public DataSet GetPartialCancelRoData(string shipmentId, string hawbid, string releaseorder_Guid)
        {
            var res = _Data.GetPartialCancelRoData( shipmentId,  hawbid,  releaseorder_Guid);
            return res;
        }
        public DataSet PartialCancelRODoc( string document_type, string releaseorder_Guid)
        {
            var res = _Data.PartialCancelRODoc(document_type, releaseorder_Guid);
            return res;
        }
        public string RORollBack(Guid ro_id, int UserID, string remark)
        {
            var result = _Data.RORollBack(ro_id, UserID, remark);
            return result;
        }
        public string CompleteRORollBack(Guid ro_id, int UserID, string remark)
        {
            var result = _Data.CompleteRORollBack(ro_id, UserID, remark);
            return result;
        }
        public string DORollBack(Guid do_id, int UserID, string remark)
        {
            var result = _Data.DORollBack(do_id, UserID, remark);
            return result;
        }
        public string CompleteDORollBack(Guid do_id, int UserID, string remark)
        {
            var result = _Data.CompleteDORollBack(do_id, UserID, remark);
            return result;
        }
        //public List<ShipmentModel.Delivery.Do_ViewModel> GetDeliveryOrdersByRO(string ReleaseOrderGuid)
        //{
        //    var result = _Data.GetDeliveryOrdersByRO(ReleaseOrderGuid);
        //    return result;
        //}
        public DataSet GetDeliveryOrdersByRO(string releaseorder_Guid)
        {
            var res = _Data.GetDeliveryOrdersByRO(releaseorder_Guid);
            return res;
        }
        //AnithaByval - Bring view button that should open RO packing list details - Dec2023
        public DataSet GetROPackingListDetailsInDO(string shipmentid_Guid, string ro_Guid) { 
            var res = _Data.GetROPackingListDetailsInDO(shipmentid_Guid, ro_Guid);
            return res;
        }
        public List<ReleaseOrder> getReleaseOrder(ReleaseOrderSearch obj)
        {
            var result = _Data.getReleaseOrder(obj);
            return result;
        }


        public List<ShipmentModel.Delivery.DoCreation_Viewmodel> GetDo_orderCreationListRichemont(string brachid, string delivery_Id, string Billtocustomer, string branch, string fromdate, string todate)
        {
            var result = _Data.GetDo_orderCreationListRichemont(brachid, delivery_Id, Billtocustomer, branch, fromdate, todate);
            return result;
        }
        public List<ShipmentModel.Delivery.Do_ViewModel> Get_SearchDeliveryOrderListRichemont(string statusearch, string mawbno, string Shipper, string Consignee, string Branch, string DeliveredFromDate, string DeliveredTodate)
        {
            var result = _Data.Get_SearchDeliveryOrderListRichemont(statusearch, mawbno, Shipper, Consignee, Branch, DeliveredFromDate, DeliveredTodate);
            return result;
        }
        public Dictionary<string, string> InsertDeliveryOrderRichemont(DeliveryOrderRichemont objdo, DataTable dorolist)
        {
            return _Data.InsertDeliveryRichemont(objdo, dorolist);
        }
        public DataSet GetDelivery_Richemont(string DO_Guid)
        {
            var res = _Data.GetDelivery_Richemont(DO_Guid);
            return res;
        }
        public string InsertTrackingStatusRichemont(DeliveryTrackingModel model)
        {
            return _Data.InsertTrackingStatusRichemont(model);
        }
        public List<ShipmentModel.Delivery.TblShipStatus> OutStatusRichemont(string deliveryorder)
        {
            var result = _Data.OutStatusRichemont(deliveryorder);
            return result;
        }
        public List<DeliveryOutDocument> GetDeliveryDocRichemontBAL(string id)
        {
            var result = _Data.GetDeliveryDocumentRich(id);
            return result;
        }
        public List<ShipmentModel.ShipDetailModel.TblCustomerGroupMaster> GetBillToCustomerCodeList()
        {
            var result = _Data.GetBillToCustomerCodeList();
            return result;
        }
        public string RollBackTrackingRichemont(Guid deliveryorder, int statusid)
        {
            var result = _Data.RollBackTrackingRichemont(deliveryorder, statusid);
            return result;
        }
        public List<ShipmentModel.Delivery.AuthorizationPerson> GetAuthorization_Richemont()
        {
            var res = _Data.GetAuthorization_Richemont();
            return res;
        }
    }
}