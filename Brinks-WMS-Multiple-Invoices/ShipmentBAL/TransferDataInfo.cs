using ShipmentDAL;
using ShipmentDAL.Repository;
using ShipmentModel;
using ShipmentModel.Delivery;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.VaultTransfer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentBAL
{
   public class TransferDataInfo
    {
        public DataAccess _dbConn;
        public TransferRepository _Data;
        public TransferDataInfo()
        {
            _dbConn = new DataAccess();
            _Data = new TransferRepository(_dbConn);
        }
        public DataSet GetTableCount()
        {
            var result = _Data.GetTableCount();
            return result;
        }
        public List<ShipmentForVaultTransfer> getShipmentForVaultTransfer(string brancheid)
        {
            var result = _Data.getShipmentForVaultTransfer(brancheid);
            return result;
        }
        public List<TblVehicleNo> GetVehicleNo()
        {
            var result = _Data.GetVehicleNo();
            return result;
        }
        public Dictionary<string, string> InsertVaultTransferHeader(VaultTransferShipmentHeader obj,DataTable RoTable)
        {
            var result = _Data.InsertVaultTransferHeader(obj, RoTable);
            return result;
        }
        public int UpdateVaultTransferHeader(VaultTransferShipmentHeader obj, DataTable RoTable)
        {
            var result = _Data.UpdateVaultTransferHeader(obj, RoTable);
            return result;
        }
        public List<TblTransferVault> GetTransferVault(string userbranchids,int shipmentbranchid,string vaultcheck)
        {
            var result = _Data.GetTransferVault(userbranchids, shipmentbranchid, vaultcheck);
            return result;
        }
        public DataSet getVaultPackingListData(string transfromshipmentid, string transfromhawbid, string bartype, string transtoshipmentid, string transtohawbid)
        {
            var res = _Data.getVaultPackingListData(transfromshipmentid, transfromhawbid, bartype, transtoshipmentid, transtohawbid);
            return res;
        }
        public int InsertVaultTransferPackingList(Guid transferfromshipmentid, Guid transferfromHawbid, Guid transferToshipmentid, Guid transferToHawbid, DataTable dt,DataTable dtro,int Userid)
        {
            var res = _Data.InsertVaultTransferPackingList(transferfromshipmentid, transferfromHawbid, transferToshipmentid, transferToHawbid,dt, dtro, Userid);
            return res;
        }
        public List<VaultTransferListModel> Search_VaultStatus(VaultTransferSearch obj)
        {
            var result = _Data.Search_VaultStatus(obj);
            return result;
        }
        public List<VaultTransferListModel> GetVaultList(string branchid, string statusId)
        {
            var result = _Data.GetVaultList(branchid,statusId);
            return result;
        }
        public string InsertVaulDocument(TblShipmentDocument filelist)
        {
            var result = _Data.InsertVaultDocument(filelist);
            return result.ToString();
        }
        public List<CurrentVaultTransferListModel> GetCurrentVaultList(CurrentVaultTransferListModel obj)
        {
            var result = _Data.GetCurrentVaultList(obj);
            return result;
        }
        public Dictionary<string, string> InsertblankCurrentVaultList(DataTable obj, int branchId, string branchName, string edoDate, int userid)
        {
            var res = new Dictionary<string, string>();
            res = _Data.InsertblankCurrentVaultList(obj, branchId, branchName, edoDate, userid);
            return res;
        }
        public Dictionary<string, string> InsertCurrentVaultList(DataTable obj, int branchId, string branchName, string edoDate, int userid)
        {
            var res = new Dictionary<string, string>();
            res = _Data.InsertCurrentVaultList(obj, branchId, branchName, edoDate, userid);
            return res;
        }
        public DataSet GetVaultDetailForEDIT(string shipmentId)
        {
            var result = _Data.getVaultDetailForEDIT(shipmentId);
            return result;
        }
        public DataSet GetVaultTransferDocumentBAL(string shipmentId)
        {
            var result = _Data.GetVaultTransferDocumentRepo(shipmentId);
            return result;
        }
        public Dictionary<string, string> saveVaultCommonData(VaultTransferShipmentHeader header, DataTable dt, DataTable pcklist1, DataTable RoTable)
        {
            var res = _Data.saveVaultCommonData(header, dt, pcklist1, RoTable);
            return res;
        }
        public string VaultTransferCancel(string shipmentid, int userid)
        {
            var result = _Data.VaultTransferCancel(shipmentid, userid);
            return result;
        }
        public string ShipmentVaultTransferCancel(string shipment_id,string CancelRemark, int cancelby)
        {
            var result = _Data.ShipmentVaultTransferCancel(shipment_id, CancelRemark, cancelby);
            return result;
        }
        public string VaultTransferapproved(string shipmentid, int userid)
        {
            var result = _Data.VaultTransferapproved(shipmentid, userid);
            return result;
        }
        public string VaultTransferRollback(string shipment_id, int fromstatusid, int tostatusid, int rollbackdby, string remark)
        {
            var result = _Data.VaultTransferRollback(shipment_id, fromstatusid, tostatusid, rollbackdby, remark);
            return result;
        }
        public string VaultTransferCompleteRollBack(string shipment_id, int fromstatusid, int tostatusid, int rollbackdby, string remark)
        {
            var result = _Data.VaultTransferCompleteRollBack(shipment_id, fromstatusid, tostatusid, rollbackdby, remark);
            return result;
        }
        

        public List<OwnerChangeShipment> getOwnerchangeShipment(string branchid)
        {
            var result = _Data.getOwnerchangeShipment(branchid);
            return result;
        }
        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranch_DOM()
        {
            var result = _Data.GetBranch_DOM();
            return result;
        }
        public Dictionary<string, string> InsertOwnershipChangeHeader(OwnershipShipmentHeader obj, DataTable invoiceList)
        {
            var result = _Data.InsertOwnershipChangeHeader(obj, invoiceList);
            return result;
        }

        public int InsertOwnerPackingList(DataTable dt, Guid tO_hawbid_Guid, Guid tO_shipmentid_Guid, Guid from_shipment_Guid, Guid from_hawbid_Guid, int userid)
        {
            var res = _Data.InsertOwnerPackingList(dt, tO_hawbid_Guid, tO_shipmentid_Guid, from_shipment_Guid, from_hawbid_Guid, userid);
            return res;
        }

        public string InsertOwnerDocument(TblShipmentDocument filelist)
        {
            var result = _Data.InsertOwnerDocument(filelist);
            return result.ToString();
        }

        public List<OwnerChangeShipment> GetOwnershipChangeList(OwnerShipSearch ownerShipSearch)
        {
            var result = _Data.GetOwnershipChangeList(ownerShipSearch);
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatuslist(int parentid)
        {
            var result = _Data.GetStatuslist(parentid);
            return result;
        }

        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranch(string branchId)
        {
            var result = _Data.GetBranch(branchId);
            return result;
        }

        public List<OwnerChangeShipment> SearchOwnerShipDetails(OwnerShipSearch obj)
        {
            var result = _Data.SearchOwnerShipDetails(obj);
            return result;
        }

        public DataSet GetOwnerShipChangeForEDIT(string shipmentID)
        {
            var result = _Data.GetOwnerShipChangeForEDIT(shipmentID);
            return result;
        }

        public int UpdateOwnershipChangeHeader(OwnershipShipmentHeader obj, DataTable invoiceList)
        {
            var result = _Data.UpdateOwnershipChangeHeader(obj, invoiceList);
            return result;
        }
        public string OwnerShipChangeapproved(string shipmentid, int userid)
        {
            var result = _Data.OwnerShipChangeapproved(shipmentid, userid);
            return result;
        }

        public string OwnerShipChangeReject(string shipmentid, string CancelRemarks,  int userid)
        {
            var result = _Data.OwnerShipChangeReject(shipmentid, CancelRemarks, userid);
            return result;
        }

        public List<ShipmentModel.VaultTransfer.TblVaultStatus> VaultStatus(string shipmentID)
        {
            var result = _Data.VaultStatus(shipmentID);
            return result;
        }

        public string InsertTrackingStatus(DataTable dt, Guid shipperid, Guid hawbid, int statusid, string VOInvoiceValue, string VaultOut, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            var result = _Data.InsertTrackingStatus(dt, shipperid, hawbid, statusid, VOInvoiceValue, VaultOut, TruckNumber, AilrLinename, AWBNumber, typeofvehicle, vendorname, DocketNumber, Bankrefno);
            return result;
        }
        public string RollBackTrackingStatus(Guid shipperid, Guid hawbid, int statusid)
        {
            var result = _Data.RollBackTrackingStatus(shipperid, hawbid, statusid);
            return result;
        }
        public DataSet importVTExcelData(string FromShipGuid, string FromHawbGuid, string ToShipGuid, string ToHawbGuid, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importVTExcelData(FromShipGuid, FromHawbGuid, ToShipGuid, ToHawbGuid, dt, dtpackinglist, filepath, filename, uploadedby);
            return result;
        }
        public DataSet importOwnerExcelData(string FromShipGuid, string FromHawbGuid, string ToShipGuid, string ToHawbGuid, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {
            var result = _Data.importOwnerExcelData(FromShipGuid, FromHawbGuid, ToShipGuid, ToHawbGuid, dt, dtpackinglist, filepath, filename, uploadedby);
            return result;
        }
        public IEnumerable<VaultTransferROData> GetRoDataForTransfer(Guid ShipmentId, Guid TransferId, string brancheid)
        {
            var result = _Data.GetRoDataForTransfer(ShipmentId, TransferId, brancheid);
            return result;
        }
        public IEnumerable<VaultTransferShipData> GetShipDataForTransfer(Guid ShipmentId, Guid TransferId, string brancheid)
        {
            var result = _Data.GetShipDataForTransfer(ShipmentId, TransferId, brancheid);
            return result;
        }
               
        public List<ShipmentForVaultTransfer> getInBoundBoundShipmentForOutBound(string brancheid, string ShipmentCategory)
        {
            var result = _Data.getInBoundBoundShipmentForOutBound(brancheid, ShipmentCategory);
            return result;
        }
        public string Insert_SaveDarftVaultTransferShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, Guid shipmentid, Guid FTWZGuid, string out_bound_type, string packing_list, string country_Guid, Guid tolocation_Guid, int branchid, Guid original_shipment_Guid, Guid parent_shipment_Guid, string shipmentCode, string shipmentMode, Guid outboundshipment_Guid, DataTable multipleInboundDatatable, DataTable ShipmentInvoicelistDatatable, decimal? weightdifference, string weightdifferenceremark, Guid delivery_site_Guid, int transfer_from_branchid, Guid transfer_from_vault_Guid, Guid transfer_to_vault_Guid, Guid carrier_Guid, int vehicleid, DateTime transferdate, string SelectedModeTransfers, string typeofVehical, string vehicalNo, string isnewinvoiceno, string Newinvoiceno1, string txtReferenceNo)
        {
            var result = _Data.Insert_SaveDarftVaultTransferShipment(dtshipment, comdt, fdt, dthwab, dt_pack, shipperid, HAWID, statusid, shipmentid, FTWZGuid, out_bound_type, packing_list, country_Guid, tolocation_Guid, branchid, original_shipment_Guid, parent_shipment_Guid, shipmentCode, shipmentMode, outboundshipment_Guid, multipleInboundDatatable, ShipmentInvoicelistDatatable, weightdifference, weightdifferenceremark, delivery_site_Guid, transfer_from_branchid, transfer_from_vault_Guid, transfer_to_vault_Guid, carrier_Guid, vehicleid, transferdate, SelectedModeTransfers, typeofVehical, vehicalNo, isnewinvoiceno, Newinvoiceno1, txtReferenceNo);

            return result.ToString();
        }
        public DataSet GetVTDetailForEDIT(string OBId)
        {
            var res = _Data.GetVTDetailForEDIT(OBId);
            return res;
        }
        public List<MultipleShipmentForVaultTransferViewModel> ChildShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            var result = _Data.ChildShipmentRead(InboundShipmentGuid, OutboundShipmentGuid);
            return result;
        }
        public List<ShipmentForReleaseOrder> getShipmentForReleaseOrder(string brancheid)
        {
            var result = _Data.getShipmentForReleaseOrder(brancheid);
            return result;
        }
        public List<ShipmentModel.InvoiceViewModel> GetInvoiceDetails(string shipmentid_Guid, string releaseid_Guid)
        {
            var result = _Data.GetInvoiceDetails(shipmentid_Guid, releaseid_Guid);
            return result;
        }

        public List<MultipleInboundForVaultTransferViewModel> ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            var result = _Data.ChildInboundShipmentRead(InboundShipmentGuid, OutboundShipmentGuid);
            return result;
        }
        public DataSet getVaultTransferPackingListData(string shipmentid, string hawbid, string outboundshipment_Guid)
        {
            var res = _Data.getVaultTransferPackingListData(shipmentid, hawbid, outboundshipment_Guid);
            return res;
        }
        public int insetOutBoundPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid)
        {
            var result = _Data.insertOutBoundPackingListData(dt, username, shipmentid, inboundshipmentid);
            return result;
        }

        //vishal OT
        public List<OwnerChangeShipment> getShipmentForOT(string brancheid)
        {

            try
            {
                var result = _Data.getShipmentForOT(brancheid);
                return result;
            }
            catch (Exception)
            {

                return null;
            }

        }
        public List<ShipmentModel.OTInvoiceViewModel> GetInvoiceDetailsOT(string shipmentid_Guid, string releaseid_Guid)
        {
            var result = _Data.GetInvoiceDetailsOT(shipmentid_Guid, releaseid_Guid);
            return result;
        }
        public Dictionary<string, string> saveOwnerShipCommonData(OwnershipShipmentHeader header, DataTable dt, DataTable invoiceList, decimal? weightdifference, string weightdifferenceremark)
        {
            var res = _Data.saveOwnerShipCommonData(header, dt, invoiceList, weightdifference, weightdifferenceremark);
            return res;
        }
        public DataSet getOwnerPackingListData(string shipmentId, string hawbid, string bartype, string OC_Shipment_Guid, DataTable invoicelist)
        {
            var res = _Data.getOwnerPackingListData(shipmentId, hawbid, bartype, OC_Shipment_Guid, invoicelist);
            return res;
        }
        public string OTRollBack(Guid ot_id, int UserID, string remark)
        {
            var result = _Data.OTRollBack(ot_id, UserID, remark);
            return result;
        }
        public string CompleteOTRollBack(Guid ot_id, int UserID, string remark)
        {
            var result = _Data.CompleteOTRollBack(ot_id, UserID, remark);
            return result;
        }
        public List<PendingMovementForDOT_Model> SearchPendingDOTDetails(DOTNumberSearchModel obj, DataTable SelectedMovement)
        {
            var result = _Data.SearchPendingDOTDetails(obj, SelectedMovement);
            return result;
        }

        public Dictionary<string, string> InsertUpdateDOTDetail(DOTDetail_Model dotDetail, DataTable dotDocument, DataTable pendingDOT_Detail)
        {
            var res = new Dictionary<string, string>();
            res = _Data.InsertUpdateDOTDetail(dotDetail, dotDocument, pendingDOT_Detail);
            return res;
        }
        public Dictionary<string, string> CancelDOTDetail(CancelDOTDetail_Model dotDetail)
        {
            var res = new Dictionary<string, string>();
            res = _Data.CancelDOTDetail(dotDetail);
            return res;
        }
        public List<DOTNumberMainListModel> SearchDOTMainList(DOTMainListSearchModel obj)
        {
            var result = _Data.SearchDOTMainList(obj);
            return result;
        }
        public DataSet GetDOTDetailByDOTHeaderId(string DOT_HeaderGuid)
        {
            var result = _Data.GetDOTDetailByDOTHeaderId(DOT_HeaderGuid);
            return result;
        }
        
        /* AnithaByval - Release Transfer */

        public List<ShipmentForReleaseROTransfer> getInBoundBoundShipmentForOutBound_ReleaseTransfer(string brancheid)
        {
            var result = _Data.getInBoundBoundShipmentForOutBound_ReleaseTransfer(brancheid);
            return result;
        }
        public Dictionary<string, string> Insert_Update_ReleaseTransferShipment(Guid RTshipment_Guid, Guid original_shipment_Guid, Guid parent_shipment_Guid, int transfer_from_branchid, Guid transfer_from_vault_Guid, Guid transfer_to_vault_Guid, Guid carrier_Guid, int vehicleid, DateTime transferdate, int transferQty, Decimal transferWt, Guid transfer_weight_type_Guid, String SelectedModeTransfers, String typeofVehical, String vehicalNo, int statusid, String remarks, DataTable RT )
        {
            var result = _Data.Insert_Update_ReleaseTransferShipment(RTshipment_Guid, original_shipment_Guid, parent_shipment_Guid, transfer_from_branchid, transfer_from_vault_Guid, transfer_to_vault_Guid, carrier_Guid, vehicleid, transferdate, transferQty, transferWt, transfer_weight_type_Guid, SelectedModeTransfers, typeofVehical, vehicalNo, statusid, remarks, RT);
            return result;
        }
        public List<ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer> GetInvoiceDetail_ReleaseTransfer(string shipmentid_Guid, string releaseid_Guid, string shipmentIdGuid_new)
        {
            var result = _Data.GetInvoiceDetailsForRT(shipmentid_Guid, releaseid_Guid, shipmentIdGuid_new);
            return result;
        }
        public DataSet GetReleaseDetail_ReleaseTransfer(string shipmentid_Guid, string shipmentid_Guid_New, string AddEdit)
        {
            var result = _Data.GetReleaseDetailForRT(shipmentid_Guid,shipmentid_Guid_New,AddEdit);
            return result;
        }
        public DataSet getReleaseTransferPackingListData(string from_shipmentid, string to_shipmentid, string AddEdit, DataTable RT)
        {
            var res = _Data.getVaultTransferPackingListData(from_shipmentid, to_shipmentid, AddEdit,RT);
            return res;
        }
        public Dictionary<string, string> InsetRTPackingListData(DataTable RT, int UserId,Guid RTshipment_Guid)
        {
            var result = _Data.InsetRTPackingListData(RT,UserId, RTshipment_Guid);
            return result;
        }
        public DataSet GetReleaseTransferDetailForEdit(string shipmentid_Guid, string parent_shipmentid_Guid)
        {
            var res = _Data.GetReleaseTransferDetailForEdit(shipmentid_Guid, parent_shipmentid_Guid);
            return res;
        }
        /* AnithaByval - Release Transfer */
    }

}
