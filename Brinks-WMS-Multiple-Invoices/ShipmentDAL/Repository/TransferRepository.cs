using ShipmentModel;
using ShipmentModel.ShipDetailModel;
using ShipmentModel.VaultTransfer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace ShipmentDAL.Repository
{
    public class TransferRepository
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;

        public TransferRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }
        public List<ShipmentForVaultTransfer> getShipmentForVaultTransfer(string branchid)
        {
            List<ShipmentForVaultTransfer> lst = new List<ShipmentForVaultTransfer>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForVaultTransfer", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ShipmentForVaultTransfer
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        executiondate = Convert.ToDateTime(dr["executiondate"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        netweighttype = Convert.ToString(dr["netweighttype"]),
                        netweight_UOM_Guid = (System.Guid)(dr["netweight_UOM_Guid"]),
                         branchname_guid = (System.Guid)(dr["branchname_guid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return lst;
        }
        public List<TblVehicleNo> GetVehicleNo()
        {
            List<TblVehicleNo> listcommodity = new List<TblVehicleNo>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVehicleNo");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new TblVehicleNo
                    {
                        vehicleid = Convert.ToInt32(dr["vehicleid"]),
                        vehicleno = Convert.ToString(dr["vehicleno"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public Dictionary<string, string> InsertVaultTransferHeader(VaultTransferShipmentHeader obj, DataTable RoTable)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            var result = new Dictionary<string, string>();
            try
            {

                SqlParameter oup = new SqlParameter("@vaulttransfer_Guid", SqlDbType.UniqueIdentifier);
                SqlParameter oup1 = new SqlParameter("@vaulttransfer_hawb_Guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                oup1.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@parent_shipment_Guid", obj.transfer_from_shipment_Guid) ,
                                            new SqlParameter("@original_shipment_Guid",obj.original_shipment_Guid) ,
                                            new SqlParameter("@hawbid_Guid", obj.transfer_from_hawbid_Guid) ,
                                            new SqlParameter("@transfer_from_branchid", obj.transfer_from_branchid) ,
                                            //new SqlParameter("@transfer_to_branchid", obj.transfer_to_branchid) ,
                                            new SqlParameter("@transfer_from_vault_Guid",obj.transfer_from_vault_Guid) ,
                                            new SqlParameter("@transfer_to_vault_Guid", obj.transfer_to_vault_Guid) ,
                                            new SqlParameter("@carrier_Guid",obj.carrier_Guid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@transfer_weight_type_Guid", obj.transfer_weight_type_Guid) ,
                                            new SqlParameter("@vehicleid", obj.vehicleid) ,                                          
                                            new SqlParameter("@SelectedModeTransfers", obj.SelectedModeTransfers) ,                                         
                                            new SqlParameter("@vehicalNo", obj.vehicalNo) ,
                                            new SqlParameter("@typeofVehical", obj.typeofVehical) ,
                                            new SqlParameter("@transferdate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@createdby", obj.createdby),
                                            new SqlParameter("@RO_qty", obj.RO_qty),
                                            new SqlParameter("@RO_weight", obj.RO_weight),
                                            new SqlParameter("@Ship_qty", obj.Ship_qty),
                                            new SqlParameter("@Ship_weight", obj.Ship_weight),
                                            new SqlParameter("@udt_TblVT_RO_Mapping", RoTable),
                                            oup,
                                            oup1
                                           };

                result = _dbConn.GetExecuteScalarForUDT_VaultReturnValueAndTransfer_Id("usp_InsertShipmentVaultTransfer", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranch_DOM()
        {
            List<ShipmentModel.VaultTransfer.TblBranch> listcommodity = new List<ShipmentModel.VaultTransfer.TblBranch>();
            try
            {

                ds = _dbConn.GetStoreProcedureScalarResult_DOM("usp_GetBranch_DOM");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.VaultTransfer.TblBranch
                    {
                        branchid = Convert.ToInt32(dr["branchid"]),
                        branchname = Convert.ToString(dr["branchname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public List<OwnerChangeShipment> SearchOwnerShipDetails(OwnerShipSearch obj)
        {

            List<OwnerChangeShipment> listcommodity = new List<OwnerChangeShipment>();
            if (obj.Branchid == "" || obj.Branchid == null)
            {
                obj.Branchid = SessionParam.User_BranchIDs;
            }

            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipper_customer_Guid", obj.ShipperGuid),
                    new SqlParameter("@consignee_customer_Guid", obj.ConsigneeGuid),
                    new SqlParameter("@branchids", obj.Branchid),
                    new SqlParameter("@statusid", obj.StatusId),
                    new SqlParameter("@mawbno", obj.Mawbno)

                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_SearchOCShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new OwnerChangeShipment
                    {
                        original_Shipment_Guid = dr["original_Shipment_Guid"] != DBNull.Value ? (System.Guid)(dr["original_Shipment_Guid"]) : Guid.Empty,
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        // original_Shipment_Guid = (System.Guid)(dr["original_shipment_Guid"]),
                        parent_shipment_Guid = (System.Guid)(dr["parent_shipment_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        shipper_customer_Guid = (System.Guid)(dr["shipper_customer_Guid"]),
                        consignee_customer_Guid = (System.Guid)(dr["consignee_customer_Guid"]),
                        ShipperName = Convert.ToString(dr["shipper_name"]),
                        ConsigneeName = Convert.ToString(dr["consignee_name"]),
                        NetQty = Convert.ToInt32(dr["no_of_quantity"]),
                        NetWeight = Convert.ToDecimal(dr["netweight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        executiondate = Convert.ToDateTime(dr["ownershipchangedate"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public string OwnerShipChangeReject(string shipmentid, string CancelRemarks, int approvedby)
        {
            int res = 0;

            try
            {

                SqlParameter uname = new SqlParameter("@cancelby", approvedby);
                SqlParameter remark = new SqlParameter("@CancelRemarks", CancelRemarks);
                SqlParameter oup = new SqlParameter("@OC_Shipment_Guid", new Guid(shipmentid));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, remark, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_CancelOCShipment", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public string OwnerShipChangeapproved(string shipmentid, int approvedby)
        {
            int res = 0;

            try
            {
                SqlParameter uname = new SqlParameter("@approvedby", approvedby);
                SqlParameter oup = new SqlParameter("@OC_Shipment_Guid", new Guid(shipmentid));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup, uname };
                res = _dbConn.GetExecuteScalarForUDT("usp_ApproveOCShipment", param);
            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public DataSet GetOwnerShipChangeForEDIT(string shipmentID)
        {
            SqlParameter sparam = new SqlParameter("@OC_Shipment_Guid", shipmentID);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetOCShipment_Edit", param);
            //var dt = ds.Tables[3];
            //dt.Columns.Add("dbStatus", typeof(System.String));
            //dt.Columns["dbStatus"].Expression = "'inserted'";
            //dt.Columns.Add("action", typeof(System.String));
            //dt.Columns["action"].Expression = "'UPDATE'";
            return ds;
        }

        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranch(string branchId)
        {
            List<ShipmentModel.VaultTransfer.TblBranch> listcommodity = new List<ShipmentModel.VaultTransfer.TblBranch>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Branchids", branchId)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetBranch", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.VaultTransfer.TblBranch
                    {
                        branchid = Convert.ToInt32(dr["branchid"]),
                        branchname = Convert.ToString(dr["branchname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.TblStatus> GetStatuslist(int parentid)
        {
            List<ShipmentModel.ShipDetailModel.TblStatus> listcommodity = new List<ShipmentModel.ShipDetailModel.TblStatus>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@parentid", parentid)};
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentStatus", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.TblStatus
                    {
                        statusid = Convert.ToInt32(dr["statusid"]),
                        statusname = Convert.ToString(dr["statusname"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public List<OwnerChangeShipment> GetOwnershipChangeList(OwnerShipSearch ownerShipSearch)
        {
            List<OwnerChangeShipment> listcommodity = new List<OwnerChangeShipment>();

            ownerShipSearch.Branchid = SessionParam.User_BranchIDs;
            ownerShipSearch.Mawbno = "";
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipper_customer_Guid", ownerShipSearch.ShipperGuid),
                    new SqlParameter("@consignee_customer_Guid", ownerShipSearch.ConsigneeGuid),
                    new SqlParameter("@branchids", ownerShipSearch.Branchid),
                    new SqlParameter("@statusid", ownerShipSearch.StatusId),
                    new SqlParameter("@mawbno", ownerShipSearch.Mawbno)

                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_SearchOCShipment", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new OwnerChangeShipment
                    {
                        original_Shipment_Guid = dr["original_Shipment_Guid"] != DBNull.Value ? (System.Guid)(dr["original_Shipment_Guid"]) : Guid.Empty,
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        // original_Shipment_Guid = (System.Guid)(dr["original_shipment_Guid"]),
                        parent_shipment_Guid = (System.Guid)(dr["parent_shipment_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        shipper_customer_Guid = (System.Guid)(dr["shipper_customer_Guid"]),
                        consignee_customer_Guid = (System.Guid)(dr["consignee_customer_Guid"]),
                        ShipperName = Convert.ToString(dr["shipper_name"]),
                        ConsigneeName = Convert.ToString(dr["consignee_name"]),
                        NetQty = Convert.ToInt32(dr["no_of_quantity"]),
                        NetWeight = Convert.ToDecimal(dr["netweight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        statusname = Convert.ToString(dr["statusname"]),
                        statusid = Convert.ToString(dr["statusid"]),
                        executiondate = Convert.ToDateTime(dr["ownershipchangedate"]),

                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public string InsertOwnerDocument(TblShipmentDocument filelist)
        {
            int res = 0;

            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@OC_Shipment_Guid", filelist.shipmentid_Guid),
                   new SqlParameter("@documenttype", filelist.document_type),
                   new SqlParameter("@path", filelist.path),
                   new SqlParameter ("@filename",filelist.filename),
                   new SqlParameter("@remarks",filelist.remarks),
                   new SqlParameter ("@userid",filelist.CreatedBy)
                };


                res = _dbConn.GetExecuteScalarForUDT("usp_InsertOCDocument", para);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public int InsertOwnerPackingList(DataTable dt, Guid tO_hawbid_Guid, Guid tO_shipmentid_Guid, Guid from_shipment_Guid, Guid from_hawbid_Guid, int userid)
        {
            int res = 0;
            try
            {
                SqlParameter dotable = new SqlParameter("@udt_TblOCPackingList", dt);
                dotable.SqlDbType = SqlDbType.Structured;
                dotable.TypeName = "[dbo].[udt_TblOCPackingList]";

                SqlParameter tOhawbid_Guid = new SqlParameter("@Transfer_To_Hawbid_Guid", tO_hawbid_Guid);
                SqlParameter tOshipmentid_Guid = new SqlParameter("@Transfer_To_Shipment_Guid", tO_shipmentid_Guid);
                SqlParameter fromshipment_Guid = new SqlParameter("@Transfer_From_Shipment_Guid", from_shipment_Guid);
                SqlParameter fromhawbid_Guid = new SqlParameter("@Transfer_From_HAWB_Guid", from_hawbid_Guid);
                SqlParameter uname = new SqlParameter("@UserName", userid);

                SqlParameter[] param = { dotable, fromshipment_Guid, fromhawbid_Guid, tOshipmentid_Guid, tOhawbid_Guid, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_InsertOCPackingList", param);


            }
            catch (Exception ex)
            {

            }
            return res;
        }
        
        public List<OwnerChangeShipment> getOwnerchangeShipment(string branchid)
        {
            List<OwnerChangeShipment> lst = new List<OwnerChangeShipment>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForOC", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new OwnerChangeShipment
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        original_Shipment_Guid = dr["original_Shipment_Guid"] != DBNull.Value ? (System.Guid)(dr["original_Shipment_Guid"]) : Guid.Empty,
                        consignee_customer_Guid = (System.Guid)(dr["consignee_customer_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        ShipperName = Convert.ToString(dr["ShipperName"]),
                        ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        hawbno = Convert.ToString(dr["hawbno"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return lst;
        }

        public int UpdateVaultTransferHeader(VaultTransferShipmentHeader obj, DataTable RoTable)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            int result = 0;
            try
            {

                SqlParameter[] param = {

                                            new SqlParameter("@transfer_from_shipment_Guid", obj.transfer_from_shipment_Guid) ,
                                            new SqlParameter("@original_shipment_Guid",obj.original_shipment_Guid) ,
                                            new SqlParameter("@transfer_from_hawbid_Guid", obj.transfer_from_hawbid_Guid) ,
                                            new SqlParameter("@transfer_to_hawbid_Guid", obj.transfer_to_hawb_guid) ,
                                            new SqlParameter("@transfer_from_branchid", obj.transfer_from_branchid) ,
                                            //new SqlParameter("@transfer_to_branchid", obj.transfer_to_branchid) ,
                                            new SqlParameter("@transfer_from_vault_Guid",obj.transfer_from_vault_Guid) ,
                                            new SqlParameter("@transfer_to_vault_Guid", obj.transfer_to_vault_Guid) ,
                                            new SqlParameter("@carrier_Guid",obj.carrier_Guid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@transfer_weight_type_Guid", obj.transfer_weight_type_Guid) ,
                                            new SqlParameter("@vehicleid", obj.vehicleid) ,
                                             new SqlParameter("@SelectedModeTransfers", obj.SelectedModeTransfers) ,
                                            new SqlParameter("@vehicalNo", obj.vehicalNo) ,
                                            new SqlParameter("@typeofVehical", obj.typeofVehical),
                                            new SqlParameter("@transferdate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@createdby", obj.createdby),
                                            new SqlParameter("@transfer_to_shipment_Guid", obj.transfer_to_shipment_guid),
                                            new SqlParameter("@RO_qty", obj.RO_qty),
                                            new SqlParameter("@RO_weight", obj.RO_weight),
                                            new SqlParameter("@Ship_qty", obj.Ship_qty),
                                            new SqlParameter("@Ship_weight", obj.Ship_weight),
                                            new SqlParameter("@udt_TblVT_RO_Mapping", RoTable),
                                           };

                result = _dbConn.GetExecuteScalarForUDT("usp_UpdateShipmentVaultTransfer", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }

        public List<TblTransferVault> GetTransferVault(string userbranchids, int shipmentbranchid, string vaultcheck)
        {
            List<TblTransferVault> listcommodity = new List<TblTransferVault>();
            try
            {
                int UserID = Convert.ToInt16(SessionParam.UserID);

                SqlParameter[] param = {
                                            new SqlParameter("@branchid", shipmentbranchid),
                                            new SqlParameter("@branchids", userbranchids) ,
                                            new SqlParameter("@flag",vaultcheck),
                                            new SqlParameter("@UserID",UserID)

                                           };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetvaultDetails", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new TblTransferVault
                    {
                        Vault_Guid = (System.Guid)(dr["Vault_Guid"]),
                        BrinksLocation_Guid = (System.Guid)(dr["BrinksLocation_Guid"]),
                        Name = Convert.ToString(dr["Name"]),
                        VaultCode = Convert.ToString(dr["VaultCode"]),
                        Description = Convert.ToString(dr["Description"]),
                        Remark = Convert.ToString(dr["Remark"]),
                        Length = Convert.ToString(dr["Length"]),
                        Width = Convert.ToString(dr["Width"]),
                        Height = Convert.ToString(dr["Height"]),
                        Maximun = Convert.ToString(dr["Maximun"])
                    });
                }
                return listcommodity;
            }
            catch (Exception)
            {
                throw;
            }

            
        }

        public DataSet getVaultPackingListData(string transfromshipmentid, string transfromhawbid, string bartype, string transtoshipmentid, string transtohawbid)
        {
            List<VaultTransferPackingList> pckList = new List<VaultTransferPackingList>();

            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@Transfer_From_Shipmentid_Guid", transfromshipmentid),
                    new SqlParameter("@Transfer_From_HAWB_Guid", transfromhawbid),
                    new SqlParameter("@bartype_Guid", bartype),
                    new SqlParameter("@Transfer_To_Shipmentid_Guid", transtoshipmentid),
                    new SqlParameter("@Transfer_To_HAWB_Guid", transtohawbid)


            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForVaultTransfer", param);
                //dt = ds.Tables[0];

                //foreach (DataRow dr in dt.Rows)
                //{
                //    pckList.Add(new VaultTransferPackingList
                //    {
                //        packinglistid = (System.Guid)(dr["packingListid"]),
                //        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                //        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                //        barno = Convert.ToString(dr["barno"]),
                //        boxmark = Convert.ToString(dr["boxmark"]),
                //        brand = Convert.ToString(dr["brand"]),
                //        fineness = Convert.ToString(dr["fineness"]),
                //        weight = Convert.ToDecimal(dr["weight"]),
                //        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                //        statusid = Convert.ToInt32(dr["statusid"])
                //    });
                //}
            }
            catch (Exception ex)
            {


            }
            return ds;
        }
        public int InsertVaultTransferPackingList(Guid transferfromshipmentid, Guid transferfromHawbid, Guid transferToshipmentid, Guid transferToHawbid, DataTable dt,DataTable dtro, int Userid)
        {
            int res = 0;
            try
            {
                SqlParameter Transfer_From_Shipment_Guid = new SqlParameter("@Transfer_From_Shipment_Guid", transferfromshipmentid);
                SqlParameter Transfer_From_HAWB_Guid = new SqlParameter("@Transfer_From_HAWB_Guid", transferfromHawbid);
                SqlParameter Transfer_To_Shipment_Guid = new SqlParameter("@Transfer_To_Shipment_Guid", transferToshipmentid);
                SqlParameter Transfer_To_Hawbid_Guid = new SqlParameter("@Transfer_To_Hawbid_Guid", transferToHawbid);

                SqlParameter dotable = new SqlParameter("@udt_TblVaultTransferPackingList", dt);
                SqlParameter dorotable = new SqlParameter("@udt_TblReleaseOrderPackingList", dtro);
                dotable.SqlDbType = SqlDbType.Structured;
                dotable.TypeName = "[dbo].[udt_TblVaultTransferPackingList]";

                SqlParameter uname = new SqlParameter("@UserName", Userid);

                SqlParameter[] param = { Transfer_From_Shipment_Guid, Transfer_From_HAWB_Guid, Transfer_To_Shipment_Guid, Transfer_To_Hawbid_Guid, dotable, dorotable, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_InsertVaultTransferPackingList", param);


            }
            catch (Exception ex)
            {

            }
            return res;
        }

        //public List<VaultTransferListModel> Search_VaultStatus(VaultTransferSearch obj)
        //{
        //    List<VaultTransferListModel> lst = new List<VaultTransferListModel>();


        //    try
        //    {
        //        if (obj.VaultFromDate == "" || obj.VaultFromDate == "null")
        //        {
        //            obj.VaultFromDate = obj.VaultToDate;
        //        }

        //        if (obj.VaultToDate == "" || obj.VaultToDate == "null")
        //        {
        //            obj.VaultToDate = obj.VaultFromDate;
        //        }

        //        SqlParameter[] param = {
        //            new SqlParameter("@statusid", obj.StatusId),
        //            new SqlParameter("@mawbno", obj.Mawbno),
        //            new SqlParameter("@shippersearch", obj.ShipperGuid),
        //            new SqlParameter("@consigneesearch", obj.ConsigneeGuid),
        //            new SqlParameter("@branchsearch", obj.Branchid),
        //             new SqlParameter("@Vaultfromdate", obj.VaultFromDate),
        //            new SqlParameter("@vaulttodate", obj.VaultToDate)
        //        };
        //        ds = _dbConn.GetStoreProcedureResult_Dataset("usp_SearchVaultTransfer", param);
        //        dt = ds.Tables[0];
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            lst.Add(new VaultTransferListModel
        //            {
        //                shippername = Convert.ToString(dr["shipper_name"]),
        //                shipmentid = Convert.ToString(dr["shipmentid"]),
        //                hawbid = Convert.ToString(dr["hawbid"]),
        //                vaulttransferid = Convert.ToString(dr["consignee_name"]),
        //                mawbno = Convert.ToString(dr["mawbno"]),
        //                TransferDate = Convert.ToDateTime(dr["TransferDate"]),
        //                TransferFromVault = Convert.ToString(dr["TransferFromVault"]),
        //                TransferToVault = Convert.ToString(dr["TransferToVault"]),
        //                status = Convert.ToString(dr["statusname"]),
        //                statusid = Convert.ToInt32(dr["statusid"]),
        //                TransferQty = Convert.ToInt32(dr["TransferQty"]),
        //                TransferWeight = Convert.ToDecimal(dr["TransferWeight"]),
        //                invoiceno = Convert.ToString(dr["invoiceno"]),
        //                isReleasedTransferedShipment = dr["isReleasedTransferedShipment"] != DBNull.Value ? Convert.ToBoolean(dr["isReleasedTransferedShipment"]) : false,
        //                parent_shipmentId = dr["parent_shipmentId"] != DBNull.Value ? Convert.ToString(dr["parent_shipmentId"]) : "00000000-0000-0000-0000-000000000000" 
        //            });
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }

        //    return lst;
        //}

        public List<VaultTransferListModel> Search_VaultStatus(VaultTransferSearch obj)
        {
            List<VaultTransferListModel> lst = new List<VaultTransferListModel>();

            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@statusid", obj.StatusId),
                    new SqlParameter("@mawbno", obj.Mawbno),
                    new SqlParameter("@shippersearch", obj.ShipperGuid),
                    new SqlParameter("@consigneesearch", obj.ConsigneeGuid),
                    new SqlParameter("@branchsearch", obj.Branchid)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_SearchVaultTransfer", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VaultTransferListModel
                    {
                        shippername = Convert.ToString(dr["shipper_name"]),
                        shipmentid = Convert.ToString(dr["shipmentid"]),
                        hawbid = Convert.ToString(dr["hawbid"]),
                        vaulttransferid = Convert.ToString(dr["consignee_name"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        TransferDate = Convert.ToDateTime(dr["TransferDate"]),
                        TransferFromVault = Convert.ToString(dr["TransferFromVault"]),
                        TransferToVault = Convert.ToString(dr["TransferToVault"]),
                        status = Convert.ToString(dr["statusname"]),
                        statusid = Convert.ToInt32(dr["statusid"]),
                        TransferQty = Convert.ToInt32(dr["TransferQty"]),
                        TransferWeight = Convert.ToDecimal(dr["TransferWeight"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        isReleasedTransferedShipment = dr["isReleasedTransferedShipment"] != DBNull.Value ? Convert.ToBoolean(dr["isReleasedTransferedShipment"]) : false,//commented on 18032024
                        parent_shipmentId = dr["parent_shipmentId"] != DBNull.Value ? Convert.ToString(dr["parent_shipmentId"]) : "00000000-0000-0000-0000-000000000000" //commented on 18032024
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return lst;
        }

        public List<VaultTransferListModel> GetVaultList(string branchid, string statusId)
        {
            List<VaultTransferListModel> List = new List<VaultTransferListModel>();
            try {
            SqlParameter[] param = {
                    new SqlParameter("@branchsearch", branchid),
                     new SqlParameter("@StatusId", statusId)
                };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVaultTransferDetail", param);
            if (ds != null)
            {
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    var details = new VaultTransferListModel
                    {
                        shippername = Convert.ToString(dr["shipper_name"]),
                        shipmentid = Convert.ToString(dr["shipmentid"]),
                        hawbid = Convert.ToString(dr["hawbid"]),
                        vaulttransferid = Convert.ToString(dr["consignee_name"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        TransferDate = Convert.ToDateTime(dr["TransferDate"]),
                        TransferFromVault = Convert.ToString(dr["TransferFromVault"]),
                        TransferToVault = Convert.ToString(dr["TransferToVault"]),
                        status = Convert.ToString(dr["statusname"]),
                        statusid = Convert.ToInt32(dr["statusid"]),
                        TransferQty = Convert.ToInt32(dr["TransferQty"]),
                        TransferWeight = Convert.ToDecimal(dr["TransferWeight"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        isReleasedTransferedShipment = dr["isReleasedTransferedShipment"] != DBNull.Value ? Convert.ToBoolean(dr["isReleasedTransferedShipment"]) : false,
                        parent_shipmentId = dr["parent_shipmentId"] != DBNull.Value ? Convert.ToString(dr["parent_shipmentId"]) : "00000000-0000-0000-0000-000000000000"  
                    };
                    List.Add(details);

                }
            }
            }
            catch (Exception ex)
            {
                
            }
            return List;
        }
        public List<CurrentVaultTransferListModel> GetCurrentVaultList(CurrentVaultTransferListModel obj)
        {
            List<CurrentVaultTransferListModel> lst = new List<CurrentVaultTransferListModel>();

            try
            {
                SqlParameter[] param = {

                    new SqlParameter("@branchid", obj.BranchId),
                    new SqlParameter("@reportdate", obj.TransferFromVault)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetToBeEODData_EOD", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new CurrentVaultTransferListModel
                    {
                        //TransferFromVault = Convert.ToString(dr["TransferFromVault"]),
                        // BranchId = (int)dr["branchid"],
                        // shipmentinvoiceid = Convert.ToString(dr["shipmentinvoiceid"]),
                        // shipmentinvoicecommodityid = Convert.ToString(dr["shipmentinvoicecommodityid"]),
                        shipmentid = Convert.ToString(dr["shipmentid"]),
                        shippername = Convert.ToString(dr["SHIPPERNAME"]),
                        consigneename = Convert.ToString(dr["CONSIGNEENAME"]),

                        mawbno = Convert.ToString(dr["mawb"]),
                        commodity = Convert.ToString(dr["COMMODITY"]),

                        DOQty_Todays = Convert.ToString(dr["DOQty_Todays"]),
                        DOWT_Todays = Convert.ToString(dr["DOWT_Todays"]),
                        Noofdeliveries_Todays = Convert.ToString(dr["Noofdeliveries_Todays"]),
                        NoofWindowdeliveries_Todays = Convert.ToString(dr["NoofWindowdeliveries_Todays"]),
                        NoofDoorDeliveries_Todays = Convert.ToString(dr["NoofDoorDeliveries_Todays"]),
                        VTQtyVaultOut_Todays = Convert.ToString(dr["VTQtyVaultOut_Todays"]),
                        VTWTVaultOut_Todays = Convert.ToString(dr["VTWTVaultOut_Todays"]),

                        balShipperQty = Convert.ToInt32(dr["BALSHIPPERQTY"]),
                        balShipperWt = Convert.ToString(dr["BALSHIPPERWT"]),
                        balConsigneeQty = Convert.ToInt32(dr["BALCONSIGNEEQTY"]),
                        balConsigneeWt = Convert.ToString(dr["BALCONSIGNEEWT"]),
                        balVaultQty = Convert.ToInt32(dr["BALVAULTQTY"]),
                        balVaultWT = Convert.ToString(dr["BALVAULTWT"]),
                        Intransit_Qty_VT_OB = Convert.ToString(dr["Intransit_Qty_VT_OB"]),
                        Intransit_Weight_VT_OB = Convert.ToString(dr["Intransit_Weight_VT_OB"]),
                        Intransit_Qty_DO = Convert.ToString(dr["Intransit_Qty_DO"]),
                        Intransit_Weight_DO = Convert.ToString(dr["Intransit_Weight_DO"]),
                        Invoiceno = Convert.ToString(dr["Invoiceno"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        REPORTDATE = Convert.ToString(dr["REPORTDATE"]),
                        vaultindate = Convert.ToDateTime(dr["vaultindate"]),
                        VaultInQty_Today = Convert.ToString(dr["VaultInQty_Today"]),
                        VaultInWeight_Today = Convert.ToString(dr["VaultInWeight_Today"]),
                        RO_QTY_Today = Convert.ToString(dr["RO_QTY_Today"]),
                        RO_Weight_Today = Convert.ToString(dr["RO_Weight_Today"]),
                        Vault_Opening_Bal_Qty = Convert.ToString(dr["Vault_Opening_Bal_Qty"]),
                        Vault_Opening_Bal_Weight = Convert.ToString(dr["Vault_Opening_Bal_Weight"]),
                        shipment_Bal_Qty = Convert.ToString(dr["shipment_qty"]),
                        shipment_Bal_Weight = Convert.ToString(dr["shipment_netweight"]),
                        //balVaultQty = Convert.ToString(dr["BALVAULTQTY"]),
                        //balVaultWT = Convert.ToString(dr["BALVAULTWT"]),






                    });
                }
            }
            catch (Exception ex)
            {

            }

            return lst;
        }

        public Dictionary<string, string> InsertblankCurrentVaultList(DataTable dt, int branchId, string branchName, string edoDate, int userid)
        {
            // var result = new Dictionary<string, string>();
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter pTableValue = new SqlParameter("@udt_tblDailyStopRegister_Insert", dt);


                SqlParameter branchid = new SqlParameter("@branchid", branchId);
                SqlParameter branchname = new SqlParameter("@branchname", branchName);
                SqlParameter eoddate = new SqlParameter("@eoddate", edoDate);
                SqlParameter generatedby = new SqlParameter("@generatedby", userid);
                SqlParameter RetStatus = new SqlParameter("@RetStatus", SqlDbType.VarChar, 25);
                SqlParameter RetMessage = new SqlParameter("@RetMessage", SqlDbType.VarChar, 100);
                SqlParameter isBlankEOD = new SqlParameter("@isBlankEOD", "1");
                //SqlParameter oup = new SqlParameter("@VT_Shipment_Guid", obj.vaulttransfer_Guid);
                RetStatus.Direction = ParameterDirection.Output;
                //SqlParameter oup1 = new SqlParameter("@VT_HAWB_Guid", obj.vaulttransfer_Guid);
                RetMessage.Direction = ParameterDirection.Output;
                SqlParameter[] param = { pTableValue, branchid, branchname, eoddate, generatedby, RetStatus, RetMessage, isBlankEOD };

                result = _dbConn.GetExecuteScalarForEOD("uspInsertDailyStockRegisterData_NEW", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public Dictionary<string, string> InsertCurrentVaultList(DataTable dt, int branchId, string branchName, string edoDate, int userid)
        {
            // var result = new Dictionary<string, string>();
            var result = new Dictionary<string, string>();
            try
            {
                //dt.Columns.Remove("TransferFromVault");
                //dt.Columns.Remove("vaulttransferid");
                //dt.Columns.Remove("shipmentinvoiceid");
                //dt.Columns.Remove("shipmentinvoicecommodityid");

                SqlParameter pTableValue = new SqlParameter("@udt_tblDailyStopRegister_Insert", dt);


                SqlParameter branchid = new SqlParameter("@branchid", branchId);
                SqlParameter branchname = new SqlParameter("@branchname", branchName);
                SqlParameter eoddate = new SqlParameter("@eoddate", edoDate);
                SqlParameter generatedby = new SqlParameter("@generatedby", userid);
                SqlParameter RetStatus = new SqlParameter("@RetStatus", SqlDbType.VarChar, 25);
                SqlParameter RetMessage = new SqlParameter("@RetMessage", SqlDbType.VarChar, 100);
                //SqlParameter oup = new SqlParameter("@VT_Shipment_Guid", obj.vaulttransfer_Guid);
                RetStatus.Direction = ParameterDirection.Output;
                //SqlParameter oup1 = new SqlParameter("@VT_HAWB_Guid", obj.vaulttransfer_Guid);
                RetMessage.Direction = ParameterDirection.Output;
                SqlParameter[] param = { pTableValue, branchid, branchname, eoddate, generatedby, RetStatus, RetMessage };

                result = _dbConn.GetExecuteScalarForEOD("uspInsertDailyStockRegisterData", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public string InsertVaultDocument(TblShipmentDocument filelist)
        {
            int res = 0;
            ;
            try
            {
                SqlParameter[] para ={

                   new SqlParameter("@shipmentid_Guid", filelist.shipmentid_Guid),
                   new SqlParameter("@documenttype", filelist.document_type),
                   new SqlParameter("@path", filelist.path),
                   new SqlParameter ("@filename",filelist.filename),
                   new SqlParameter("@remarks",filelist.remarks),
                   new SqlParameter ("@userid",filelist.CreatedBy)
                };


                res = _dbConn.GetExecuteScalarForUDT("usp_InsertVaultTransferDocument", para);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public DataSet getVaultDetailForEDIT(string shipmentId)
        {
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVaultDetailForEDIT", param);
            if (ds.Tables[3] != null)
            {
                var dt = ds.Tables[3];
                dt.Columns.Add("dbStatus", typeof(System.String));
                dt.Columns["dbStatus"].Expression = "'inserted'";
                dt.Columns.Add("action", typeof(System.String));
                dt.Columns["action"].Expression = "'UPDATE'";
            }
            return ds;
        }

        public DataSet GetVaultTransferDocumentRepo(string shipmentId)
        {
            SqlParameter sparam = new SqlParameter("@shipmentid_Guid", shipmentId);
            SqlParameter[] param = { sparam };

            var ds = _dbConn.GetStoreProcedureScalarResult("usp_getVaultTransferDocument", param);           
            return ds;
        }

        public Dictionary<string, string> saveVaultCommonData(VaultTransferShipmentHeader obj, DataTable dt, DataTable pcklist1, DataTable RoTable)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter oup = new SqlParameter("@VT_Shipment_Guid", SqlDbType.UniqueIdentifier);
                SqlParameter oup1 = new SqlParameter("@VT_HAWB_Guid", SqlDbType.UniqueIdentifier);
                //SqlParameter oup = new SqlParameter("@VT_Shipment_Guid", obj.vaulttransfer_Guid);
                oup.Direction = ParameterDirection.Output;
                //SqlParameter oup1 = new SqlParameter("@VT_HAWB_Guid", obj.vaulttransfer_Guid);
                oup1.Direction = ParameterDirection.Output;

                SqlParameter[] param = {
                                            new SqlParameter("@transfer_to_shipment_guid", obj.transfer_to_shipment_guid),
                                            new SqlParameter("@transfer_to_hawb_guid", obj.transfer_to_hawb_guid),
                                            new SqlParameter("@transfer_from_shipment_Guid", obj.transfer_from_shipment_Guid) ,
                                            new SqlParameter("@original_shipment_Guid",obj.original_shipment_Guid) ,
                                            new SqlParameter("@trasfer_from_hawbid_Guid", obj.transfer_from_hawbid_Guid) ,
                                            new SqlParameter("@transfer_from_branchid", obj.transfer_from_branchid) ,
                                            //new SqlParameter("@transfer_to_branchid", obj.transfer_to_branchid) ,
                                            new SqlParameter("@transfer_from_vault_Guid",obj.transfer_from_vault_Guid) ,
                                            new SqlParameter("@transfer_to_vault_Guid", obj.transfer_to_vault_Guid) ,
                                            new SqlParameter("@carrier_Guid",obj.carrier_Guid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@transfer_weight_type_Guid", obj.transfer_weight_type_Guid) ,
                                            new SqlParameter("@vehicleid", obj.vehicleid) ,
                                            new SqlParameter("@SelectedModeTransfers", obj.SelectedModeTransfers) ,
                                            new SqlParameter("@vehicalNo", obj.vehicalNo) ,
                                            new SqlParameter("@typeofVehical", obj.typeofVehical) ,
                                            new SqlParameter("@transferdate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@createdby", obj.createdby),
                                            new SqlParameter("@udt_TblVaultTransferPackingList",dt),
                                            new SqlParameter("@request_flag",obj.request_flag),
                                            new SqlParameter("@RO_qty", obj.RO_qty),
                                            new SqlParameter("@RO_weight", obj.RO_weight),
                                            new SqlParameter("@Ship_qty", obj.Ship_qty),
                                            new SqlParameter("@Ship_weight", obj.Ship_weight),
                                            new SqlParameter("@udt_TblVT_RO_Mapping", RoTable),
                                            new SqlParameter("@udt_TblReleaseOrderPackingList", pcklist1),
                                            oup,
                                            oup1
                                           };

                result = _dbConn.GetExecuteScalarForUDT_ReturnValueAndTransfer_Id("Insert_UpdateValutCommonButton", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public string VaultTransferCancel(string shipmentid, int cancelby)
        {
            int res = 0;

            try
            {
                SqlParameter modifiedby = new SqlParameter("@modifiedby", cancelby);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentid));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, modifiedby };

                res = _dbConn.GetExecuteScalarForUDT("usp_CancelVaultTransfer", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public string ShipmentVaultTransferCancel(string shipment_id,string CancelRemark, int cancelby)
        {
            int res = 0;
            try
            {
                SqlParameter modifiedby = new SqlParameter("@modifiedby", cancelby);
                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                SqlParameter CancelRemark1 = new SqlParameter("@CancelRemark", CancelRemark);
                oup.SqlDbType = SqlDbType.UniqueIdentifier;

                SqlParameter[] param = { oup, CancelRemark1, modifiedby };

                res = _dbConn.GetExecuteScalarForUDT("usp_CancelVaultTransferShipment", param);
            }
            catch (Exception ex)
            {
            }
            return res.ToString();
        }

        public string VaultTransferapproved(string shipmentid, int approvedby)
        {
            int res = 0;

            try
            {

                SqlParameter uname = new SqlParameter("@approvedby", approvedby);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipmentid));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, uname };

                res = _dbConn.GetExecuteScalarForUDT("usp_ApproveVaultTransfer", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }
        public string VaultTransferRollback(string shipment_id, int fromstatusid, int tostatusid, int rollbackdby, string remark)
        {
            int res = 0;
            rollbackdby = Convert.ToInt32(SessionParam.UserID);
            try
            {
                SqlParameter fromstatus = new SqlParameter("@fromstatusid", fromstatusid);
                SqlParameter tostatus = new SqlParameter("@tostatusid", tostatusid);
                SqlParameter rollbackdbyid = new SqlParameter("@rollbackdby", rollbackdby);
                SqlParameter rollbackdremark = new SqlParameter("@remark", remark);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, fromstatus, tostatus, rollbackdbyid, rollbackdremark };

                res = _dbConn.GetExecuteScalarForUDT("usp_RollbackVaultTransfer", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public string VaultTransferCompleteRollBack(string shipment_id, int fromstatusid, int tostatusid, int rollbackdby, string remark)
        {
            int res = 0;
            rollbackdby = Convert.ToInt32(SessionParam.UserID);
            try
            {
                SqlParameter fromstatus = new SqlParameter("@fromstatusid", fromstatusid);
                SqlParameter tostatus = new SqlParameter("@tostatusid", tostatusid);
                SqlParameter rollbackdbyid = new SqlParameter("@rollbackdby", rollbackdby);
                SqlParameter rollbackdremark = new SqlParameter("@remark", remark);

                SqlParameter oup = new SqlParameter("@shipmentid_Guid", new Guid(shipment_id));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;


                SqlParameter[] param = { oup, fromstatus, tostatus, rollbackdbyid, rollbackdremark };

                res = _dbConn.GetExecuteScalarForUDT("usp_CompleteRollbackVaultTransfer", param);


            }
            catch (Exception ex)
            {

            }
            return res.ToString();
        }

        public List<ShipmentModel.VaultTransfer.TblVaultStatus> VaultStatus(string shipmentID)
        {
            List<ShipmentModel.VaultTransfer.TblVaultStatus> VaultOutStatus = new List<ShipmentModel.VaultTransfer.TblVaultStatus>();
            try
            {
                SqlParameter oup = new SqlParameter("@vaultTransfer_Shipment_Guid", new Guid(shipmentID));
                oup.SqlDbType = SqlDbType.UniqueIdentifier;
                SqlParameter[] param = { oup };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVaultTransferStatus_Tracking", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    VaultOutStatus.Add(new ShipmentModel.VaultTransfer.TblVaultStatus
                    {
                        ShipmentId = (System.Guid)(dr["VaultTransfer_Shipment_guid"]),
                        HawbId = (System.Guid)(dr["VaultTransfer_Hawb_Guid"]),
                        OpenDate = dr["Open"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["Open"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultDate = dr["VaultOut"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultOut"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        TransitDate = dr["InTransit"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["InTransit"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        ArrivedDate = dr["ArrivedatBranch"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["ArrivedatBranch"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        QualityCheck = dr["QualityCheck"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["QualityCheck"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultInDate = dr["VaultIn"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["VaultIn"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat),
                        VaultOut = dr["VTModeOfTransfer"].ToString(),
                        TruckNumber = dr["VOTruckNumber"].ToString(),
                        AWBNumber = dr["VOAWBNumber"].ToString(),
                        invoicevalue = dr["invoicevalue"].ToString(),
                        DocketNo = dr["docketno"].ToString(),
                        typeofvehicle = dr["TypeOfVehical"].ToString(),
                        vendorname = dr["vendorname"].ToString(),
                        BankRefNo = dr["BankRefNo"].ToString(),
                        AirLineName = dr["VOAirLineName"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return VaultOutStatus;
        }
        public string InsertTrackingStatus(DataTable dt, Guid shipperid, Guid hawbid, int statusid, string VOInvoiceValue, string VaultOut, string TruckNumber, string AilrLinename, string AWBNumber, string typeofvehicle, string vendorname, string DocketNumber, string Bankrefno)
        {
            string res = "-1";
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {
                SqlParameter trackingtable = new SqlParameter("@udt_TblVaultTransferTrackingStatus", dt);
                trackingtable.SqlDbType = SqlDbType.Structured;
                trackingtable.TypeName = "[dbo].[udt_TblVaultTransferTrackingStatus]";
                SqlParameter uname = new SqlParameter("@USERNAME", username);
                SqlParameter ShipmentId = new SqlParameter("@vaultTransfer_Shipment_Guid", shipperid);
                SqlParameter HawbId = new SqlParameter("@vaultTransfer_Hawb_Guid", hawbid);
                SqlParameter StatusId = new SqlParameter("@vaultTransfer_Status_Guid", statusid);
                SqlParameter InvValue = new SqlParameter("@invoicevalue", VOInvoiceValue);
                SqlParameter VaultOut1 = new SqlParameter("@ModeofTransport", VaultOut);
                SqlParameter TruckNumber1 = new SqlParameter("@TruckNumber", TruckNumber);
                SqlParameter AilrLinename1 = new SqlParameter("@AirLineName", AilrLinename);
                SqlParameter AWBNumber1 = new SqlParameter("@AWBNumber", AWBNumber);
                SqlParameter typeofvehicle1 = new SqlParameter("@Typeofvehicle", typeofvehicle);
                SqlParameter vendorname1 = new SqlParameter("@Vendorname", vendorname);
                SqlParameter DocketNumber1 = new SqlParameter("@docketno", DocketNumber);
                SqlParameter Bankrefno1 = new SqlParameter("@BankRefNo", Bankrefno);
                SqlParameter[] param = { trackingtable, ShipmentId, HawbId, uname, StatusId, InvValue, VaultOut1, TruckNumber1, AilrLinename1, AWBNumber1, typeofvehicle1, vendorname1, DocketNumber1, Bankrefno1 };
                res = _dbConn.GetExecuteScalarForTracking("usp_InsertVaultTransferStatus_Tracking", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }


        public string RollBackTrackingStatus(Guid shipperid, Guid hawbid, int statusid)
        {
            string res = "-1";
            int username = Convert.ToInt16(SessionParam.UserID);
            try
            {
                SqlParameter uname = new SqlParameter("@USERNAME", username);
                SqlParameter ShipmentId = new SqlParameter("@vaultTransfer_Shipment_Guid", shipperid);
                SqlParameter HawbId = new SqlParameter("@vaultTransfer_Hawb_Guid", hawbid);
                SqlParameter StatusId = new SqlParameter("@vaultTransfer_Status_Guid", statusid);
                SqlParameter[] param = { ShipmentId, HawbId, uname, StatusId };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackVaultTrabsferTrackingStatus_Tracking", param);
            }
            catch (Exception ex)
            {
                ExceptionLogging.SendErrorToText(ex);
            }
            return res;
        }

        public DataSet importVTExcelData(string FromShipGuid, string FromHawbGuid, string ToShipGuid, string ToHawbGuid, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {

            try
            {
                SqlParameter[] param = {
                new SqlParameter("@Transfer_from_shipment_Guid",FromShipGuid ),
                new SqlParameter("@Transfer_from_hawb_Guid", FromHawbGuid),
                new SqlParameter("@Transfer_to_shipment_Guid", ToShipGuid),
                new SqlParameter("@Transfer_to_hawb_Guid", ToHawbGuid),
                new SqlParameter("@udt_TblVaultTransferPackingList_ExcelUpload", dt),
                new SqlParameter("@udt_TblVaultTransferPackingList_RightGrid", dtpackinglist),
                new SqlParameter("@filepath",filepath ),
                new SqlParameter("@filename", filename),
                new SqlParameter("@uploadedby", uploadedby),

            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadVaultTransferPackingList", param);

            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public DataSet importOwnerExcelData(string FromShipGuid, string FromHawbGuid, string ToShipGuid, string ToHawbGuid, DataTable dt, DataTable dtpackinglist, string filepath, string filename, int uploadedby)
        {

            try
            {
                SqlParameter[] param = {
                new SqlParameter("@Transfer_from_shipment_Guid",FromShipGuid ),
                new SqlParameter("@Transfer_from_hawb_Guid", FromHawbGuid),
                new SqlParameter("@Transfer_to_shipment_Guid", ToShipGuid),
                new SqlParameter("@Transfer_to_hawb_Guid", ToHawbGuid),
                new SqlParameter("@udt_TblOCPackingList_ExcelUpload", dt),
                new SqlParameter("@udt_TblOCPackingList_RightGrid", dtpackinglist),
                new SqlParameter("@filepath",filepath ),
                new SqlParameter("@filename", filename),
                new SqlParameter("@uploadedby", uploadedby),

            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_UploadOCPackingList", param);

            }
            catch (Exception ex)
            {
                throw;
            }
            return ds;
        }
        public DataSet GetTableCount()
        {
            try
            {
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetToBeApprovedCount");
                dt = ds.Tables[0];
            }
            catch (Exception ex)
            {

            }
            return ds;
        }
        public List<VaultTransferROData> GetRoDataForTransfer(Guid ShipmentId, Guid TransferId, string branchid)
        {
            List<VaultTransferROData> lst = new List<VaultTransferROData>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentId", ShipmentId),
                    new SqlParameter("@transferId", TransferId),
                    new SqlParameter("@branchids", branchid)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetRoDataForTransfer", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VaultTransferROData
                    {
                        RO_Guid = dr["RO_Guid"] != DBNull.Value ? (System.Guid)(dr["RO_Guid"]) : Guid.Empty,
                        shipmentid_Guid = dr["shipmentid_Guid"] != DBNull.Value ? (System.Guid)(dr["shipmentid_Guid"]) : Guid.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        referenceno = Convert.ToString(dr["referenceno"]),
                        releaseqty = Convert.ToInt32(dr["releaseqty"]),
                        releaseweight = Convert.ToDecimal(dr["releaseweight"]),
                        available_qty = Convert.ToInt32(dr["available_qty"]),
                        available_weight = Convert.ToDecimal(dr["available_weight"]),
                        transfer_Guid = dr["transfer_Guid"] != DBNull.Value ? (System.Guid)(dr["transfer_Guid"]) : Guid.Empty,
                        transfer_qty = Convert.ToInt32(dr["transfer_qty"]),
                        transfer_weight = Convert.ToDecimal(dr["transfer_weight"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lst;
        }
        public List<VaultTransferShipData> GetShipDataForTransfer(Guid ShipmentId, Guid TransferId, string branchid)
        {
            List<VaultTransferShipData> lst = new List<VaultTransferShipData>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentId", ShipmentId),
                    new SqlParameter("@transferId", TransferId),
                    new SqlParameter("@branchids", branchid)
                };

                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipDataForTransfer", param);
                dt = ds.Tables[0];

                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new VaultTransferShipData
                    {
                        shipmentid_Guid = dr["shipmentid_Guid"] != DBNull.Value ? (System.Guid)(dr["shipmentid_Guid"]) : Guid.Empty,
                        mawbno = dr["mawbno"] != DBNull.Value ? Convert.ToString(dr["mawbno"]) : string.Empty,
                        shipment_net_qty = Convert.ToInt32(dr["shipment_net_qty"]),
                        shipment_net_weight = Convert.ToDecimal(dr["shipment_net_weight"]),
                        shipment_available_qty = Convert.ToInt32(dr["shipment_available_qty"]),
                        shipment_available_weight = Convert.ToDecimal(dr["shipment_available_weight"]),
                        transfer_Guid = dr["transfer_Guid"] != DBNull.Value ? (System.Guid)(dr["transfer_Guid"]) : Guid.Empty,
                        transfer_qty = Convert.ToInt32(dr["transfer_qty"]),
                        transfer_weight = Convert.ToDecimal(dr["transfer_weight"])
                    });
                }
            }
            catch (Exception ex)
            {
            }
            return lst;
        }
              
        public List<ShipmentForVaultTransfer> getInBoundBoundShipmentForOutBound(string branchid, string ShipmentCategory)
        {
            List<ShipmentForVaultTransfer> lst = new List<ShipmentForVaultTransfer>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid),
                     new SqlParameter("@ShipmentCategory_ID", ShipmentCategory)

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForVaultTransfer", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {

                    var AvailableQty = Convert.ToInt32(dr["AvailableQty"]);
                    var AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]);
                    //if (AvailableQty != 0 && AvailableWeight != 0)
                    //{
                    lst.Add(new ShipmentForVaultTransfer
                    {
                        shipmentid_Guid = dr["shipmentid_Guid"] != DBNull.Value ? (System.Guid)(dr["shipmentid_Guid"]) : Guid.Empty,
                        hawbid_Guid = dr["hawbid_Guid"] != DBNull.Value ? (System.Guid)(dr["hawbid_Guid"]) : Guid.Empty,
                        mawbno = Convert.ToString(dr["mawbno"]),
                        OBInvoice = dr["invoiceno"] != DBNull.Value ? Convert.ToString(dr["invoiceno"]) : "",
                        ShipperName = Convert.ToString(dr["Shipper Name"]),
                        ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        netweight_UOM_Guid = dr["netweight_UOM_Guid"] != DBNull.Value ? (System.Guid)(dr["netweight_UOM_Guid"]) : Guid.Empty,
                        shipper_customer_Guid = dr["shipper_customer_Guid"] != DBNull.Value ? (System.Guid)(dr["shipper_customer_Guid"]) : Guid.Empty,
                        shipmenttypeid = dr["shipmenttypeid"] != DBNull.Value ? (System.Guid)(dr["shipmenttypeid"]) : Guid.Empty,
                        pickup_customer_Guid = dr["pickup_customer_Guid"] != DBNull.Value ? (System.Guid)(dr["pickup_customer_Guid"]) : Guid.Empty,
                        pickup_site_Guid = dr["pickup_site_Guid"] != DBNull.Value ? (System.Guid)(dr["pickup_site_Guid"]) : Guid.Empty,
                        delivery_customer_guid = dr["delivery_customer_guid"] != DBNull.Value ? (System.Guid)(dr["delivery_customer_guid"]) : Guid.Empty,
                        delivery_site_Guid = dr["delivery_site_Guid"] != DBNull.Value ? (System.Guid)(dr["delivery_site_Guid"]) : Guid.Empty,
                        origin_site_Guid = dr["origin_site_Guid"] != DBNull.Value ? (System.Guid)(dr["origin_site_Guid"]) : Guid.Empty,
                        destination_site_Guid = dr["destination_site_Guid"] != DBNull.Value ? (System.Guid)(dr["destination_site_Guid"]) : Guid.Empty,
                        servicetype_Guid = dr["servicetype_Guid"] != DBNull.Value ? (System.Guid)(dr["servicetype_Guid"]) : Guid.Empty,
                        modeoftransportid = dr["modeoftransportid"] != DBNull.Value ? (System.Guid)(dr["modeoftransportid"]) : Guid.Empty,
                        //other_expenses = Convert.ToDecimal(dr["other_expenses"]),
                        other_expenses = dr["other_expenses"] != DBNull.Value ? Convert.ToDecimal(dr["other_expenses"]) : 0,
                        commoditygroup_Guid = dr["commoditygroup_Guid"] != DBNull.Value ? (System.Guid)(dr["commoditygroup_Guid"]) : Guid.Empty,
                        shipmentcontroller_Guid = dr["shipmentcontroller_Guid"] != DBNull.Value ? (System.Guid)(dr["shipmentcontroller_Guid"]) : Guid.Empty,
                        LiabilityCurrency_Guid = dr["LiabilityCurrency_Guid"] != DBNull.Value ? (System.Guid)(dr["LiabilityCurrency_Guid"]) : Guid.Empty,
                        InvoiceCurrency_Guid = dr["InvoiceCurrency_Guid"] != DBNull.Value ? (System.Guid)(dr["InvoiceCurrency_Guid"]) : Guid.Empty,
                        grossweight_UOM_Guid = dr["grossweight_UOM_Guid"] != DBNull.Value ? (System.Guid)(dr["grossweight_UOM_Guid"]) : Guid.Empty,
                        StatusDate = Convert.ToDateTime(dr["StatusDate"]),
                        branchname_guid = dr["branchname_guid"] != DBNull.Value ? (System.Guid)(dr["branchname_guid"]) : Guid.Empty,
                        netweighttype = Convert.ToString(dr["netweighttype"]),
                        ShipperGroupGuid = dr["ShipperGroupGuid"] != DBNull.Value ? (System.Guid)(dr["ShipperGroupGuid"]) : Guid.Empty


                    });
                }
                //}
            }
            catch (Exception ex)
            {

            }
            return lst;
        }
        public string Insert_SaveDarftVaultTransferShipment(DataTable dtshipment, DataTable comdt, DataTable fdt, DataTable dthwab, DataTable dt_pack, string shipperid, string HAWID, int statusid, Guid shipmentid, Guid FTWZGuid, string out_bound_type, string packing_list, string country_Guid, Guid tolocation_Guid, int branchid, Guid original_shipment_Guid, Guid parent_shipment_Guid, string shipmentCode, string shipmentMode, Guid outboundshipment_Guid, DataTable multipleInboundDatatable, DataTable ShipmentInvoicelistDatatable, decimal? weightdifference, string weightdifferenceremark, Guid delivery_site_Guid, int transfer_from_branchid, Guid transfer_from_vault_Guid, Guid transfer_to_vault_Guid, Guid carrier_Guid, int vehicleid, DateTime transferdate, string SelectedModeTransfers, string typeofVehical, string vehicalNo, string isnewinvoiceno, string Newinvoiceno1, string txtReferenceNo)
        {

            string res = "";

            int username = Convert.ToInt16(SessionParam.UserID);

            Guid Shipmentid_Guid_Edit;

            Guid FTWZ_Guid;

            try

            {
                multipleInboundDatatable.Columns["ShipmentGuid"].ColumnName = "inbound_shipment_guid";
                multipleInboundDatatable.Columns["ShipmentInvoiceGuid"].ColumnName = "inbound_invoice_guid";
                multipleInboundDatatable.Columns["ShipmentInvoiceCommodityGuid"].ColumnName = "inbound_invoice_commoditytype_guid";
                multipleInboundDatatable.Columns["SelectedQuantity"].ColumnName = "selected_qty";
                multipleInboundDatatable.Columns["SelectedWeight"].ColumnName = "selected_weight";
                multipleInboundDatatable.Columns["Action"].ColumnName = "action";
                multipleInboundDatatable.Columns["OutboundShipmentGuid"].ColumnName = "outbound_shipment_guid";
                multipleInboundDatatable.Columns.Remove("commoditytypeid");
                multipleInboundDatatable.Columns.Remove("IOMapping");
                multipleInboundDatatable.Columns.Remove("IBInvoiceNumber");
                multipleInboundDatatable.Columns.Remove("InvoiceNumber");
                multipleInboundDatatable.Columns.Remove("CommodityName");
                multipleInboundDatatable.Columns.Remove("AvailableQuantity");
                multipleInboundDatatable.Columns.Remove("AvailableWeight");
                multipleInboundDatatable.Columns.Remove("NetQuantity");
                multipleInboundDatatable.Columns.Remove("NetWeight");
                multipleInboundDatatable.Columns.Remove("OutBoundInvoiceId");
                multipleInboundDatatable.Columns.Remove("OutBoundInvoiceCommodityId");
                multipleInboundDatatable.Columns.Remove("MawbNo");
                ShipmentInvoicelistDatatable.Columns.Remove("commoditytypeid");
                multipleInboundDatatable.Columns.Remove("finnessid_commodity");
                multipleInboundDatatable.Columns.Remove("netweight_UOM_Guid");
                multipleInboundDatatable.Columns.Remove("Finness");
                if (dt_pack != null)
                {
                    dt_pack.Columns.Remove("shipment_commodity_id");
                }

                Shipmentid_Guid_Edit = new Guid("00000000-0000-0000-0000-000000000000");
                FTWZ_Guid = FTWZGuid;
                SqlParameter shiptable = new SqlParameter("@udt_TblOutBoundShipmentMaster", dtshipment);
                shiptable.SqlDbType = SqlDbType.Structured;
                shiptable.TypeName = "[dbo].[udt_TblOutBoundShipmentMaster]";
                SqlParameter comtable = new SqlParameter("@udt_TblShipmentCommodityDetail", comdt);
                comtable.SqlDbType = SqlDbType.Structured;
                comtable.TypeName = "[dbo].[udt_TblShipmentCommodityDetail]";
                SqlParameter ftable = new SqlParameter("@udt_TblShipmentFlightDetail", fdt);
                ftable.SqlDbType = SqlDbType.Structured;
                ftable.TypeName = "[dbo].[udt_TblShipmentFlightDetail]";
                SqlParameter hwabtable = new SqlParameter("@udt_TblShipmentHawbMaster", dthwab);

                hwabtable.SqlDbType = SqlDbType.Structured;

                hwabtable.TypeName = "[dbo].[udt_TblShipmentHawbMaster]";
                SqlParameter packtable = new SqlParameter("@udt_TblShipmentPackingList", dt_pack);

                packtable.SqlDbType = SqlDbType.Structured;

                packtable.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter uname = new SqlParameter("@UserName", username);

                SqlParameter status = new SqlParameter("@statusid", statusid);

                SqlParameter ship = new SqlParameter("@Shipmentid_Guid_Edit", Shipmentid_Guid_Edit);

                SqlParameter FTWZ_Guid1 = new SqlParameter("@FTWZ_Guid", FTWZ_Guid);

                SqlParameter outboundtype = new SqlParameter("@out_bound_type", out_bound_type);

                if (packing_list == null)
                {
                    packing_list = "Partial";
                }
                SqlParameter packinglist = new SqlParameter("@packing_list", packing_list);
                SqlParameter countryGuid = new SqlParameter("@country_Guid", country_Guid);
                SqlParameter tolocationGuid = new SqlParameter("@tolocation_Guid", tolocation_Guid);

                SqlParameter oup = new SqlParameter("@Shipmentid_Guid", Shipmentid_Guid_Edit);
                oup.Direction = ParameterDirection.Output;
                SqlParameter branchid1 = new SqlParameter("@BranchId", branchid);
                SqlParameter original_shipment_Guid1 = new SqlParameter("@original_shipment_Guid", original_shipment_Guid);
                SqlParameter parent_shipment_Guid1 = new SqlParameter("@parent_shipment_Guid", parent_shipment_Guid);
                SqlParameter shipmentCode1 = new SqlParameter("@shipmentCode", shipmentCode);
                SqlParameter shipmentMode1 = new SqlParameter("@shipmentMode", shipmentMode);
                SqlParameter outboundshipment_Guid1 = new SqlParameter("@outboundshipment_Guid", outboundshipment_Guid);

                SqlParameter multipleInbound = new SqlParameter("@udt_TblShipmentOutBoundInvoiceDetail", multipleInboundDatatable);
                SqlParameter ShipmentInvoicelist = new SqlParameter("@udt_TblVaultTransferInvoiceDetail", ShipmentInvoicelistDatatable);
                //SqlParameter outboundshipment_Guid1 =
                SqlParameter weightdifference1 = new SqlParameter("@weightdifference", weightdifference);
                SqlParameter weightdifferenceremark1 = new SqlParameter("@weightdifferenceremark", weightdifferenceremark);

                SqlParameter delivery_site_Guid1 = new SqlParameter("@delivery_site_Guid", delivery_site_Guid);
                SqlParameter transfer_from_branchid1 = new SqlParameter("@transfer_from_branchid", transfer_from_branchid);
                SqlParameter transfer_from_vault_Guid1 = new SqlParameter("@transfer_from_vault_Guid", transfer_from_vault_Guid);
                SqlParameter transfer_to_vault_Guid1 = new SqlParameter("@transfer_to_vault_Guid", transfer_to_vault_Guid);
                SqlParameter carrier_Guid1 = new SqlParameter("@carrier_Guid", carrier_Guid);
                SqlParameter vehicleid1 = new SqlParameter("@vehicleid", vehicleid);
                SqlParameter transferdate1 = new SqlParameter("@transferdate", transferdate);
                SqlParameter SelectedModeTransfers1 = new SqlParameter("@SelectedModeTransfers", SelectedModeTransfers);
                SqlParameter typeofVehical1 = new SqlParameter("@typeofVehical", typeofVehical);
                SqlParameter vehicalNo1 = new SqlParameter("@vehicalNo", vehicalNo);
                SqlParameter IsInvoicenoChange = new SqlParameter("@IsInvoicenoChange", isnewinvoiceno);
                SqlParameter NewInvoiceNo = new SqlParameter("@NewInvoiceNo", Newinvoiceno1);
                SqlParameter txtReferenceNo1 = new SqlParameter("@ReferenceNo", txtReferenceNo);

                SqlParameter[] param = { branchid1, packinglist, countryGuid,tolocationGuid, FTWZ_Guid1, ship, shiptable, comtable, ftable, hwabtable, packtable, uname, status, original_shipment_Guid1, parent_shipment_Guid1, shipmentCode1, shipmentMode1, outboundshipment_Guid1,
                    weightdifference1, weightdifferenceremark1,ShipmentInvoicelist,multipleInbound,
                    delivery_site_Guid1,transfer_from_branchid1,transfer_from_vault_Guid1,transfer_to_vault_Guid1,carrier_Guid1,vehicleid1,transferdate1,SelectedModeTransfers1,typeofVehical1,vehicalNo1,IsInvoicenoChange,NewInvoiceNo,txtReferenceNo1,
                    oup
            };
                res = _dbConn.GetExecuteScalarForUDT_Return("usp_InsertVaultTransferShipmentHeader_CommonButton", param);
            }

            catch (Exception)
            {
                throw;
            }
            return res;

        }

        public DataSet GetVTDetailForEDIT(string OBId)
        {
            SqlParameter sparam = new SqlParameter("@outboundshipment_Guid", OBId);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetVaultTransferDetails_Edit", param);
            return ds;
        }

        public List<MultipleShipmentForVaultTransferViewModel> ChildShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            List<MultipleShipmentForVaultTransferViewModel> multipleInboundForOutboundList = new List<MultipleShipmentForVaultTransferViewModel>();
            SqlParameter sparam = new SqlParameter("@inbound_shipment_id", InboundShipmentGuid);
            SqlParameter ShipmentGuid = new SqlParameter("@outbound_shipment_id", OutboundShipmentGuid);
            SqlParameter[] param = { sparam, ShipmentGuid };

            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsForVT", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        multipleInboundForOutboundList.Add(new MultipleShipmentForVaultTransferViewModel
                        {
                            ShipmentGuid = (System.Guid)(dr["shipmentid"]),
                            ShipmentInvoiceGuid = (System.Guid)(dr["shipmentInvoceid"]),
                            InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                            ShipmentInvoiceCommodityGuid = (System.Guid)(dr["shipmentInvocecommodityid"]),
                            CommodityName = Convert.ToString(dr["commodityName"]),
                            AvailableQuantity = Convert.ToInt32(dr["avQty"]),
                            AvailableWeight = Convert.ToDecimal(dr["avWt"]),
                            NetQuantity = Convert.ToInt32(dr["netQty"]),
                            NetWeight = Convert.ToInt32(dr["netWt"]),
                            SelectedQuantity = Convert.ToInt32(dr["selectedQty"]),
                            SelectedWeight = Convert.ToDecimal(dr["selectedWt"]),
                            commoditytypeid = (System.Guid)(dr["commoditytypeid"]),
                            IOMapping = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            OutBoundInvoiceId = (System.Guid)(dr["OutBoundInvoiceId"].ToString() == "" || dr["OutBoundInvoiceId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceId"]),
                            OutBoundInvoiceCommodityId = (System.Guid)(dr["OutBoundInvoiceCommodityId"].ToString() == "" || dr["OutBoundInvoiceCommodityId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceCommodityId"]),
                            outbound_inbound_invoice_mapping_guid = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            MawbNo = Convert.ToString(dr["MawbNo"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return multipleInboundForOutboundList;
        }

        public List<ShipmentModel.Delivery.ShipmentForReleaseOrder> getShipmentForReleaseOrder(string branchid)
        {
            List<ShipmentModel.Delivery.ShipmentForReleaseOrder> lst = new List<ShipmentModel.Delivery.ShipmentForReleaseOrder>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForReleaseOrder", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ShipmentModel.Delivery.ShipmentForReleaseOrder
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        ShipperName = Convert.ToString(dr["Shipper Name"]),
                        ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        CommodityType = Convert.ToString(dr["CommodityType"]),
                        netweight_UOM_Guid = (System.Guid)(dr["netweight_UOM_Guid"]),
                        RO_Guid = new Guid("00000000-0000-0000-0000-000000000000"),
                        InBound_OutBound = Convert.ToString(dr["InBound_OutBound"]),
                        IsPackingListMandatoryInRO = Convert.ToBoolean(dr["IsPackingListMandatoryInRO"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return lst;
        }
        public List<ShipmentModel.InvoiceViewModel> GetInvoiceDetails(string shipmentid_Guid, string releaseid_Guid)
        {

            List<ShipmentModel.InvoiceViewModel> listdo = new List<ShipmentModel.InvoiceViewModel>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@releaseId",releaseid_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetails", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.InvoiceViewModel
                    {
                        //shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        //  shipmentid_Guid=(System.Guid)(dr["shipmentid"])

                        ////ShipperName = Convert.ToString(dr["ShipperName"]),
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        InvoiceId = (System.Guid)(dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                        //(System.Guid)(dr["shipmentInvoceid"]),

                        InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                        InvoiceDate = Convert.ToString(dr["invoicedate"]),
                        AvailableQty = Convert.ToString(dr["shipment_available_qty"]),
                        AvailableWeight = Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName = Convert.ToString(dr["Name"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                        //(System.Guid)(dr["shipmentInvocecommodityid"]),
                        ROQty = Convert.ToInt32(dr["ROQTY"]),
                        ROWeight = Convert.ToDecimal(dr["ROWT"]),
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }
        public List<MultipleInboundForVaultTransferViewModel> ChildInboundShipmentRead(string InboundShipmentGuid, string OutboundShipmentGuid)
        {
            List<MultipleInboundForVaultTransferViewModel> multipleInboundForOutboundList = new List<MultipleInboundForVaultTransferViewModel>();
            SqlParameter sparam = new SqlParameter("@inbound_shipment_id", InboundShipmentGuid);
            SqlParameter ShipmentGuid = new SqlParameter("@outbound_shipment_id", OutboundShipmentGuid);
            SqlParameter[] param = { sparam, ShipmentGuid };

            try
            {
                var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsForVT", param);
                if (ds != null)
                {
                    dt = ds.Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        multipleInboundForOutboundList.Add(new MultipleInboundForVaultTransferViewModel
                        {
                            ShipmentGuid = (System.Guid)(dr["shipmentid"]),
                            ShipmentInvoiceGuid = (System.Guid)(dr["shipmentInvoceid"].ToString() == "" || dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                            IBInvoiceNumber = Convert.ToString(dr["ibinvoiceno"]),
                            InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                            ShipmentInvoiceCommodityGuid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "" || dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                            CommodityName = Convert.ToString(dr["commodityName"]),
                            AvailableQuantity = Convert.ToInt32(dr["avQty"]),
                            AvailableWeight = Convert.ToDecimal(dr["avWt"]),
                            NetQuantity = Convert.ToInt32(dr["netQty"]),
                            NetWeight = Convert.ToInt32(dr["netWt"]),
                            netweight_UOM_Guid = (System.Guid)(dr["netweight_UOM_Guid"].ToString() == "" || dr["netweight_UOM_Guid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["netweight_UOM_Guid"]),
                            SelectedQuantity = Convert.ToInt32(dr["selectedQty"]),
                            SelectedWeight = Convert.ToDecimal(dr["selectedWt"]),
                            commoditytypeid = (System.Guid)(dr["commoditytypeid"].ToString() == "" || dr["commoditytypeid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["commoditytypeid"]),
                            IOMapping = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            OutBoundInvoiceId = (System.Guid)(dr["OutBoundInvoiceId"].ToString() == "" || dr["OutBoundInvoiceId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceId"]),
                            OutBoundInvoiceCommodityId = (System.Guid)(dr["OutBoundInvoiceCommodityId"].ToString() == "" || dr["OutBoundInvoiceCommodityId"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["OutBoundInvoiceCommodityId"]),
                            outbound_inbound_invoice_mapping_guid = (System.Guid)(dr["IOMapping"].ToString() == "" || dr["IOMapping"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["IOMapping"]),
                            MawbNo = Convert.ToString(dr["MawbNo"]),
                            finnessid_commodity = (System.Guid)(dr["finnessid_commodity"].ToString() == "" || dr["finnessid_commodity"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["finnessid_commodity"]),
                            Finness = Convert.ToString(dr["Finness"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return multipleInboundForOutboundList;
        }
        public DataSet getVaultTransferPackingListData(string shipmentid, string hawbid, string outboundshipment_Guid)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@inbound_shipmentid_Guid", shipmentid),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@outboundshipment_Guid", outboundshipment_Guid)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForVT", param);

            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        public int insertOutBoundPackingListData(DataTable dt, int username, string shipmentid, string inboundshipmentid)
        {
            int result = 0;
            try
            {
                dt.Columns.Remove("CommodityName");
                dt.Columns.Remove("MawbNo");
                dt.Columns.Remove("shipment_commodity_id");
                dt.Columns.Remove("invoiceno");
                dt.Columns.Remove("inbound_invoice_no");
                //      dt.Columns.Add("InOz");
                SqlParameter pTableValue = new SqlParameter("@udt_TblShipmentPackingList", dt);
                pTableValue.SqlDbType = SqlDbType.Structured;
                pTableValue.TypeName = "[dbo].[udt_TblShipmentPackingList]";
                SqlParameter puName = new SqlParameter("@UserName", username);
                SqlParameter pushipmentid = new SqlParameter("@Shipmentid_Guid_Edit", new Guid(shipmentid));
                SqlParameter inboundshipmentid1 = new SqlParameter("@InBoundShipmentid_Guid", new Guid(inboundshipmentid));
                SqlParameter[] param = { pTableValue, puName, pushipmentid, inboundshipmentid1 };

                //   result = _dbConn.GetExecuteScalarForUDT("usp_InsertShipmentPackingList", param);
                result = _dbConn.GetExecuteScalarForUDT("usp_InsertUpdateVaultTransferShipmentPackingList", param);

            }
            catch (Exception ex)
            {

            }
            return result;
        }

        ///vishal OT
        public List<ShipmentModel.VaultTransfer.OwnerChangeShipment> getShipmentForOT(string branchid)
        {
            List<ShipmentModel.VaultTransfer.OwnerChangeShipment> lst = new List<ShipmentModel.VaultTransfer.OwnerChangeShipment>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForOT", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    lst.Add(new ShipmentModel.VaultTransfer.OwnerChangeShipment
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        ShipperName = Convert.ToString(dr["Shipper Name"]),
                        ConsigneeName = Convert.ToString(dr["Consignee Name"]),
                        AvailableQty = Convert.ToInt32(dr["AvailableQty"]),
                        AvailableWeight = Convert.ToDecimal(dr["AvailableWeight"]),
                        NetQty = Convert.ToInt32(dr["NetQty"]),
                        NetWeight = Convert.ToDecimal(dr["NetWeight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        Commodity = Convert.ToString(dr["COMMODITYTYPE"]) 
                    });
                }
                return lst;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public List<ShipmentModel.OTInvoiceViewModel> GetInvoiceDetailsOT(string shipmentid_Guid, string releaseid_Guid)
        {

            List<ShipmentModel.OTInvoiceViewModel> listdo = new List<ShipmentModel.OTInvoiceViewModel>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@OTShipmentId",releaseid_Guid)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetInvoiceDetailsOT", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.OTInvoiceViewModel
                    {
                        shipmentid_Guid = (System.Guid)(dr["shipmentid"]),
                        InvoiceId = (System.Guid)(dr["shipmentInvoceid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvoceid"]),
                        InvoiceNumber = Convert.ToString(dr["invoiceno"]),
                        InvoiceDate = Convert.ToString(dr["invoicedate"]),
                        AvailableQty = Convert.ToString(dr["shipment_available_qty"]),
                        AvailableWeight = Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName = Convert.ToString(dr["Name"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"].ToString() == "00000000-0000-0000-0000-000000000000" ? default(Guid) : dr["shipmentInvocecommodityid"]),
                        OTQty = Convert.ToInt32(dr["OTQty"]),
                        OTWeight = Convert.ToDecimal(dr["OTWT"]),
                    });
                }
                return listdo;
            }
            catch (Exception)
            {
                throw;
            }

        }
        public Dictionary<string, string> saveOwnerShipCommonData(OwnershipShipmentHeader obj, DataTable dt, DataTable invoiceList, decimal? weightdifference, string weightdifferenceremark)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);

            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter oup = new SqlParameter("@OC_Shipment_Guid", obj.OC_Guid);
                oup.Direction = ParameterDirection.Output;
                SqlParameter oup1 = new SqlParameter("@OC_HAWB_Guid", obj.ToHawb_Guid);
                oup1.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@OC_guid_edit", obj.OC_Guid) ,
                                            new SqlParameter("@OC_Shipment_HAWB_Guid_Edit",obj.ToHawb_Guid) ,
                                            new SqlParameter("@parent_shipment_Guid", obj.parent_shipment_Guid) ,
                                            new SqlParameter("@original_shipment_Guid",obj.original_shipment_Guid) ,
                                            new SqlParameter("@parent_shipment_hawbid_Guid", obj.hawbid_Guid) ,
                                            new SqlParameter("@branchid", obj.branchid) ,
                                            new SqlParameter("@transfer_from_customerid", obj.transfer_from_customerid) ,
                                            new SqlParameter("@transfer_to_customerid", obj.transfer_to_customerid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@ownershipchangedate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@createdby", obj.createdby),
                                            new SqlParameter("@isapproved", obj.IsApproved),
                                            new SqlParameter("@udt_TblOCPackingList",dt),
                                            new SqlParameter("@invoiceList", invoiceList),
                                            new SqlParameter("@weightdifference", weightdifference),
                                              new SqlParameter("@weightdifferenceremark", weightdifferenceremark),
                                           // new SqlParameter("@vaulttransfer_Guid", obj.vaulttransfer_Guid)
                                            oup,
                                            oup1
                                           };

                result = _dbConn.GetExecuteScalarForUDT_ReturnOwnershipChange_Id("usp_InsertOC_CommonButton", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public DataSet getOwnerPackingListData(string shipmentId, string hawbid, string bartype, string OC_Shipment_Guid, DataTable invoicelist)
        {
            List<OwnerChangePackingList> pckList = new List<OwnerChangePackingList>();

            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@shipmentid_Guid", shipmentId),
                    new SqlParameter("@hawbid_Guid", hawbid),
                    new SqlParameter("@OC_Shipment_Guid", OC_Shipment_Guid),
                    new SqlParameter("@bartype_Guid", bartype),
                    new SqlParameter("@invoiceList", invoicelist)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingListForOC ", param);
                //dt = ds.Tables[0];

                //foreach (DataRow dr in dt.Rows)
                //{
                //    pckList.Add(new OwnerChangePackingList
                //    {
                //        From_packinglistid = (System.Guid)(dr["packingListid"]),
                //        From_shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                //        From_hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                //        barno = Convert.ToString(dr["barno"]),
                //        boxmark = Convert.ToString(dr["boxmark"]),
                //        brand = Convert.ToString(dr["brand"]),
                //        fineness = Convert.ToString(dr["fineness"]),
                //        weight = Convert.ToDecimal(dr["weight"]),
                //        weight_UOM_Guid = (System.Guid)(dr["weight_UOM_Guid"]),
                //        statusid = Convert.ToInt32(dr["statusid"]),
                //        Code = Convert.ToString(dr["Code"]),
                //        bar_type_Guid = dr["bar_type_Guid"] != DBNull.Value ? (System.Guid)(dr["bar_type_Guid"]) : Guid.Empty,
                //        Barname = Convert.ToString(dr["Barname"])
                //    });
                //}
            }
            catch (Exception ex)
            {


            }
            return ds;
        }
        public int UpdateOwnershipChangeHeader(OwnershipShipmentHeader obj, DataTable invoiceList)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            int result = 0;
            try
            {

                SqlParameter[] param = {
                                           new SqlParameter("@OC_Shipment_Guid", obj.OC_Guid) ,
                                            new SqlParameter("@OC_Shipment_HAWB_Guid", obj.ToHawb_Guid) ,
                                            new SqlParameter("@transfer_to_customerid", obj.transfer_to_customerid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@ownershipchangedate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@modifiedby", obj.createdby),
                                            new SqlParameter("@invoiceList", invoiceList) ,
                                           };

                result = _dbConn.GetExecuteScalarForUDT("usp_UpdateOCHeader", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public Dictionary<string, string> InsertOwnershipChangeHeader(OwnershipShipmentHeader obj, DataTable invoiceList)
        {
            DateTime transferDate = Convert.ToDateTime(obj.selectedtransferdate, System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat);
            var result = new Dictionary<string, string>();
            try
            {

                SqlParameter oup = new SqlParameter("@OC_Shipment_Guid", SqlDbType.UniqueIdentifier);
                SqlParameter oup1 = new SqlParameter("@OC_HAWB_Guid", SqlDbType.UniqueIdentifier);
                oup.Direction = ParameterDirection.Output;
                oup1.Direction = ParameterDirection.Output;
                SqlParameter[] param = {
                                            new SqlParameter("@parent_shipment_Guid", obj.parent_shipment_Guid) ,
                                            new SqlParameter("@original_shipment_Guid",obj.original_shipment_Guid) ,
                                            new SqlParameter("@hawbid_Guid", obj.hawbid_Guid) ,
                                            new SqlParameter("@transfer_from_customerid", obj.transfer_from_customerid) ,
                                            new SqlParameter("@transfer_to_customerid", obj.transfer_to_customerid) ,
                                            new SqlParameter("@transfer_qty",obj.transfer_qty) ,
                                            new SqlParameter("@transfer_weight",obj.transfer_weight) ,
                                            new SqlParameter("@ownershipchangedate", transferDate),
                                            new SqlParameter("@statusid", obj.statusid),
                                            new SqlParameter("@remarks", obj.remarks),
                                            new SqlParameter("@createdby", obj.createdby),
                                            new SqlParameter("@invoiceList", invoiceList) ,
                                            oup,
                                            oup1
                                           };

                result = _dbConn.GetExecuteScalarForUDT_ReturnOwnershipChange_Id("usp_InsertShipmentOC", param);
            }
            catch (Exception ex)
            {

            }
            return result;
        }
        public string OTRollBack(Guid ot_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@OT_Id", ot_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_RollBackOT", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public string CompleteOTRollBack(Guid ot_id, int UserID, string remark)
        {
            string res = "-1";

            try
            {
                SqlParameter uname = new SqlParameter("@UserName", UserID);
                SqlParameter ROId = new SqlParameter("@OT_Id", ot_id);
                SqlParameter Remark = new SqlParameter("@Remark", remark);
                SqlParameter[] param = { ROId, uname, Remark };
                res = _dbConn.GetExecuteScalarForTracking("usp_CompleteRollBackOT", param);
            }
            catch (Exception ex)
            {
            }
            return res;
        }
        public List<PendingMovementForDOT_Model> SearchPendingDOTDetails(DOTNumberSearchModel obj, DataTable SelectedMovement)
        {

            List<PendingMovementForDOT_Model> listcommodity = new List<PendingMovementForDOT_Model>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@ShipperGuid", obj.ShipperGuid),
                    new SqlParameter("@ConsigneeGuid", obj.ConsigneeGuid),
                    new SqlParameter("@MovementDateFrom", obj.MovementDateFrom),
                    new SqlParameter("@MovementDateTo", obj.MovementDateTo),
                    new SqlParameter("@Mawbno", obj.Mawbno),
                    new SqlParameter("@InvoiceNo", obj.InvoiceNo),
                    new SqlParameter("@transferfrombranchid", obj.BranchId),
                    new SqlParameter("@udt_SelectedMovementDetail_DOT", SelectedMovement)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetPendingMovementForDOT_DOT", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new PendingMovementForDOT_Model
                    {
                        shipmentid = (System.Guid)(dr["shipmentid"]),
                        Consignee_Guid = (System.Guid)(dr["Consignee_Guid"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        Shipper = Convert.ToString(dr["Shipper"]),
                        Consignee = Convert.ToString(dr["Consignee"]),
                        contentqty = Convert.ToInt32(dr["contentqty"]),
                        netweight = Convert.ToDecimal(dr["netweight"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        ReferenceNo = Convert.ToString(dr["ReferenceNo"]),
                        MovementType = Convert.ToString(dr["MovementType"]),
                        movementdate = dr["movementdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["movementdate"]),
                        transferdate = dr["transferdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["transferdate"]),
                        vaultindate = dr["vaultindate"] == DBNull.Value ? (DateTime?)null :  Convert.ToDateTime(dr["vaultindate"]),
                        FromBranch = Convert.ToString(dr["FromBranch"]),
                        ToBranch = Convert.ToString(dr["ToBranch"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        invoicevalue = Convert.ToString(dr["invoicevalue"]),
                        VehicleNo = Convert.ToString(dr["VOTruckNumber"]),
                        AWBNO = Convert.ToString(dr["VOAWBNumber"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }

        public Dictionary<string, string> InsertUpdateDOTDetail(DOTDetail_Model dotDetail, DataTable dotDocument, DataTable pendingDOT_Detail)
        {
            var result = new Dictionary<string, string>();
            try
            {
                SqlParameter DetailTable = new SqlParameter("@udt_InsertDOTDetail_DOT", pendingDOT_Detail);
                SqlParameter DocumentTable = new SqlParameter("@udt_InsertDOTDocument_DOT", dotDocument);
                SqlParameter dotnumber = new SqlParameter("@dotnumber", dotDetail.DOTNumber);
                SqlParameter transportationCost = new SqlParameter("@transportationCost", dotDetail.TransportationCost);
                SqlParameter holidayCharge = new SqlParameter("@holidayCharge", dotDetail.HolidayCharge);
                SqlParameter consignee_guid = new SqlParameter("@consignee_guid", dotDetail.ConsigneeGuid);
                SqlParameter liablityCharge = new SqlParameter("@liablityCharge", dotDetail.LiabilityCharge);
                SqlParameter HandlingChage = new SqlParameter("@handlingcharge", dotDetail.handlingcharge);
                SqlParameter windowchg = new SqlParameter("@Windowcharge", dotDetail.Windowcharge);
                SqlParameter additionalDelivery = new SqlParameter("@AdditionalDelivery", dotDetail.AdditionalDelivery);
                SqlParameter localdelcharg = new SqlParameter("@localdelcharg", dotDetail.localdelcharg);
                SqlParameter remark = new SqlParameter("@remark", dotDetail.Remarks);
                SqlParameter addedby = new SqlParameter("@addedby", dotDetail.AddedBy);
                SqlParameter dotDate = new SqlParameter("@dot_date", dotDetail.DOTDate);
                SqlParameter isapproved = new SqlParameter("@isapproved", dotDetail.IsApproved);
                SqlParameter dot_headerid = new SqlParameter("@dot_headerid", dotDetail.DOT_HeaderGuid);
                SqlParameter AddEditApprove = new SqlParameter("@AddEditApprove", dotDetail.AddEditApprove);
                SqlParameter InvoiceTotalValue = new SqlParameter("@TotalInvoiceValue", dotDetail.Total_invoicevalue);
                SqlParameter Liabpercentage = new SqlParameter("@LiabilityPercentage", dotDetail.LiabilityPercentage);
                SqlParameter RetStatus = new SqlParameter("@RetStatus", SqlDbType.VarChar, 25);
                SqlParameter RetMessage = new SqlParameter("@RetMessage", SqlDbType.VarChar, 100);
                RetStatus.Direction = ParameterDirection.Output;
                RetMessage.Direction = ParameterDirection.Output;
                SqlParameter[] param = { dot_headerid, dotnumber, dotDate, consignee_guid, transportationCost, liablityCharge, holidayCharge, remark, addedby, isapproved, DetailTable, DocumentTable, AddEditApprove, InvoiceTotalValue, Liabpercentage, HandlingChage, windowchg, additionalDelivery, localdelcharg, RetStatus, RetMessage };

                result = _dbConn.GetExecuteScalarForEOD("usp_InsertUpdateDOTDetail_DOT", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }
        public Dictionary<string, string> CancelDOTDetail(CancelDOTDetail_Model dotDetail)
        {
            var result = new Dictionary<string, string>();
            try
            {

                SqlParameter remarks = new SqlParameter("@remarks", dotDetail.remarks);
                SqlParameter cancelledby = new SqlParameter("@cancelledby", dotDetail.CancelledBy);
                SqlParameter dot_headerid = new SqlParameter("@dot_headerid", dotDetail.DOT_HeaderId);
                SqlParameter RetStatus = new SqlParameter("@RetStatus", SqlDbType.VarChar, 25);
                SqlParameter RetMessage = new SqlParameter("@RetMessage", SqlDbType.VarChar, 1000);
                RetStatus.Direction = ParameterDirection.Output;
                RetMessage.Direction = ParameterDirection.Output;
                SqlParameter[] param = { dot_headerid, cancelledby, remarks, RetStatus, RetMessage };

                result = _dbConn.GetExecuteScalarForEOD("usp_CancelDOT_DOT", param);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        public List<DOTNumberMainListModel> SearchDOTMainList(DOTMainListSearchModel obj)
        {

            List<DOTNumberMainListModel> listcommodity = new List<DOTNumberMainListModel>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@dotnumber", obj.DOTNumber),
                    new SqlParameter("@Consignee_Guid", obj.ConsigneeGuid),
                    new SqlParameter("@dotFromDate", obj.DOTDateFrom),
                    new SqlParameter("@dotToDate", obj.DOTDateTo),
                    new SqlParameter("@movementfromdate", obj.MovementDateFrom),
                    new SqlParameter("@movementtodate", obj.MovementDateTo),
                    new SqlParameter("@branchids", obj.BranchId)
                };
                ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetDOTDetailMainListing_DOT", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new DOTNumberMainListModel
                    {
                        DOT_HeaderGuid = (System.Guid)(dr["DOT_HeaderGuid"]),
                        DOTNumber = Convert.ToString(dr["DOTNumber"]),
                        Quantity = Convert.ToInt32(dr["contentqty"]),
                        Weight = Convert.ToDecimal(dr["netweight"]),
                        MovementDate = dr["movementdate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["movementdate"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        ShipperName = Convert.ToString(dr["Shipper"]),
                        ConsigneeName = Convert.ToString(dr["Consignee"]),
                        FromBranch = Convert.ToString(dr["FromBranch"]),
                        ToBranch = Convert.ToString(dr["ToBranch"]),
                        MovementType = Convert.ToString(dr["MovementType"]),
                        Status = Convert.ToString(dr["status"]),
                        TotalCharge = Convert.ToDecimal(dr["totalcharge"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
        }
        public DataSet GetDOTDetailByDOTHeaderId(string DOT_HeaderGuid)
        {
            SqlParameter sparam = new SqlParameter("@DOT_HeaderGuid", DOT_HeaderGuid);
            SqlParameter[] param = { sparam };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetDOTDetailForOpenDetail_DOT", param);
            return ds;
        }
		/* AnithaByval - Release Transfer */
        public List<ShipmentForReleaseROTransfer> getInBoundBoundShipmentForOutBound_ReleaseTransfer(string branchid)
        {
            List<ShipmentForReleaseROTransfer> lst = new List<ShipmentForReleaseROTransfer>();
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@branchids", branchid)

                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetShipmentForTransfer_ReleaseTransfer", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {

                    var Release_Available_Qty = Convert.ToInt32(dr["Release_Available_Qty"]);
                    var Release_Available_Weight = Convert.ToDecimal(dr["Release_Available_Weight"]);
                    //if (AvailableQty != 0 && AvailableWeight != 0)
                    //{
                    lst.Add(new ShipmentForReleaseROTransfer
                    {
                        shipmentid = dr["shipmentid"] != DBNull.Value ? (System.Guid)(dr["shipmentid"]) : Guid.Empty,
                        mawbno = Convert.ToString(dr["mawbno"]),
                        Invoiceno = dr["Invoiceno"] != DBNull.Value ? Convert.ToString(dr["Invoiceno"]) : "",
                        Shipper = Convert.ToString(dr["Shipper"]),
                        Consignee = Convert.ToString(dr["Consignee"]),
                        Release_Available_Qty = Convert.ToInt32(dr["Release_Available_Qty"]),
                        Release_Available_Weight = Convert.ToDecimal(dr["Release_Available_Weight"]),
                        contentqty = Convert.ToInt32(dr["contentqty"]),
                        netweight = Convert.ToDecimal(dr["netweight"]),
                        branchname = Convert.ToString(dr["branchname"]),
                        Commodity = Convert.ToString(dr["Commodity"]),
                        vaultindate = Convert.ToDateTime(dr["vaultindate"]),
                        branchid = Convert.ToInt32(dr["branchid"]),
                        branchname_guid = (System.Guid)(dr["branchname_guid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        hawbno = Convert.ToString(dr["hawbno"]),
                        IsPackingListMandatoryInRO = dr["IsPackingListMandatoryInRO"] != DBNull.Value ? (System.Boolean)(dr["IsPackingListMandatoryInRO"]) : false
                        //vaultindate = dr["vaultindate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["vaultindate"], System.Globalization.CultureInfo.GetCultureInfo("hi-IN").DateTimeFormat)
                    });
                }
                //}
            }
            catch (Exception ex)
            {

            }
            return lst;
        }
        public Dictionary<string, string> Insert_Update_ReleaseTransferShipment(Guid RTshipment_Guid, Guid original_shipment_Guid, Guid parent_shipment_Guid, int transfer_from_branchid, Guid transfer_from_vault_Guid, Guid transfer_to_vault_Guid, Guid carrier_Guid, int vehicleid, DateTime transferdate, int transferQty, Decimal transferWt, Guid transfer_weight_type_Guid, String SelectedModeTransfers, String typeofVehical, String vehicalNo, int statusid, String remarks, DataTable RTDataTable )
        {

            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try

            {
                SqlParameter RTtable = new SqlParameter("@udt_VaultTransferReleaseOrder_ReleaseTransfer", RTDataTable);
                RTtable.SqlDbType = SqlDbType.Structured;
                RTtable.TypeName = "[dbo].[udt_VaultTransferReleaseOrder_ReleaseTransfer]";
                SqlParameter Shipmentid_Guid_oup = new SqlParameter("@Shipmentid_Guid", SqlDbType.UniqueIdentifier);
                Shipmentid_Guid_oup.Direction = ParameterDirection.Output;
                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter RTshipment_Guid1 = new SqlParameter("@Shipmentid_Guid_Edit", RTshipment_Guid);
                SqlParameter parent_shipment_Guid1 = new SqlParameter("@parent_shipment_Guid", parent_shipment_Guid);
                SqlParameter original_shipment_Guid1 = new SqlParameter("@original_shipment_Guid", original_shipment_Guid);
                SqlParameter transfer_from_vault_Guid1 = new SqlParameter("@transfer_from_vault_Guid", transfer_from_vault_Guid);
                SqlParameter transfer_to_vault_Guid1 = new SqlParameter("@transfer_to_vault_Guid", transfer_to_vault_Guid);
                SqlParameter transfer_from_branchid1 = new SqlParameter("@transfer_from_branchid", transfer_from_branchid);
                SqlParameter carrier_Guid1 = new SqlParameter("@carrier_Guid", carrier_Guid);
                SqlParameter transferQty1 = new SqlParameter("@transfer_qty", transferQty);
                SqlParameter transferWt1 = new SqlParameter("@transfer_weight", transferWt);
                SqlParameter transfer_weight_type_Guid1 = new SqlParameter("@transfer_weight_type_Guid", transfer_weight_type_Guid);
                SqlParameter vehicleid1 = new SqlParameter("@vehicleid", vehicleid);
                SqlParameter SelectedModeTransfers1 = new SqlParameter("@SelectedModeTransfers", SelectedModeTransfers);
                SqlParameter vehicalNo1 = new SqlParameter("@vehicalNo", vehicalNo);
                SqlParameter typeofVehical1 = new SqlParameter("@typeofVehical", typeofVehical);
                SqlParameter transferdate1 = new SqlParameter("@transferdate", transferdate);
                SqlParameter statusid1 = new SqlParameter("@statusid", statusid);
                SqlParameter remarks1 = new SqlParameter("@remarks", remarks);
                SqlParameter createdby = new SqlParameter("@createdby", username);

                SqlParameter[] param = { RTshipment_Guid1, original_shipment_Guid1, parent_shipment_Guid1, transfer_from_vault_Guid1, transfer_to_vault_Guid1, transfer_from_branchid1, carrier_Guid1, transferQty1, transferWt1,transfer_weight_type_Guid1,vehicleid1,SelectedModeTransfers1,vehicalNo1,typeofVehical1,transferdate1, statusid1, remarks1,createdby,RTtable,
                    Shipmentid_Guid_oup,retStatus1,retMessage1
            };
                result = _dbConn.GetExecuteScalarForUDT_retStatus_retMsg_ShipmentId("usp_InsertReleaseVaultTransfer_CommonButton_ReleaseTransfer", param);
            }

            catch (Exception)
            {
                throw;
            }
            return result;

        }

        public DataSet GetReleaseDetailForRT(string shipmentid_Guid, string shipmentid_Guid_New, string AddEdit)
        {

            //List<ShipmentModel.VaultTransfer.ReleaseDetail_ReleaseTransfer> listdo = new List<ShipmentModel.VaultTransfer.ReleaseDetail_ReleaseTransfer>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid_guid",shipmentid_Guid),
                    new SqlParameter ("@shipmentid_guid_new",shipmentid_Guid_New),
                    new SqlParameter ("@ADD_EDIT",AddEdit)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetReleaseDetail_ReleaseTransfer", param);
                return ds;
                //dt = ds.Tables[0];


                //foreach (DataRow dr in dt.Rows)
                //{
                //    listdo.Add(new ShipmentModel.VaultTransfer.ReleaseDetail_ReleaseTransfer
                //    {
                //        ReleaseOrderId_Guid = (System.Guid)(dr["ReleaseOrderId_Guid"]),
                //        releaseorderdate = Convert.ToString(dr["releaseorderdate"]),
                //        available_qty = Convert.ToString(dr["available_qty"]),
                //        available_weight = Convert.ToString(dr["available_weight"]),
                //        releaseqty = Convert.ToString(dr["releaseqty"]),
                //        releaseweight = Convert.ToString(dr["releaseweight"]),
                //        roreferenceno = Convert.ToString(dr["roreferenceno"]),
                //        shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"])
                //    });
                //}
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public List<ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer> GetInvoiceDetailsForRT(string shipmentid_Guid, string releaseid_Guid, string shipmentIdGuid_new)
        {

            List<ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer> listdo = new List<ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer>();
            try
            {
                SqlParameter[] param = {
         
                   // new SqlParameter("@branchids", branch),
                    new SqlParameter ("@shipmentid",shipmentid_Guid),
                    new SqlParameter ("@releaseId",releaseid_Guid),
                    new SqlParameter ("@shipmentid_new", shipmentIdGuid_new)
                };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetReleaseInvoiceDetail_ReleaseTransfer", param);
                dt = ds.Tables[0];


                foreach (DataRow dr in dt.Rows)
                {
                    listdo.Add(new ShipmentModel.VaultTransfer.ReleaseInvoiceDetail_ReleaseTransfer
                    {
                        //shipmentid_Guid = (System.Guid)(dr["shipmentid_Guid"]),
                        //  shipmentid_Guid=(System.Guid)(dr["shipmentid"])

                        ////ShipperName = Convert.ToString(dr["ShipperName"]),
                        ro_guid = (System.Guid)(dr["ro_guid"]),
                        shipmentid = (System.Guid)(dr["shipmentid"]),
                        hawbid_Guid = (System.Guid)(dr["hawbid_Guid"]),
                        shipmentInvoceid = (System.Guid)(dr["shipmentInvoceid"]),
                        IBInvoiceNumber = Convert.ToString(dr["IBInvoiceNumber"]),
                        invoiceno = Convert.ToString(dr["invoiceno"]),
                        invoicedate = Convert.ToString(dr["invoicedate"]),
                        shipment_available_qty = Convert.ToString(dr["shipment_available_qty"]),
                        shipment_available_weight = Convert.ToString(dr["shipment_available_weight"]),
                        CommodityName = Convert.ToString(dr["CommodityName"]),
                        shipmentInvocecommodityid = (System.Guid)(dr["shipmentInvocecommodityid"]),
                        ROQTY = Convert.ToString(dr["ROQTY"]),
                        ROWT = Convert.ToString(dr["ROWT"]),
                        mawbno = Convert.ToString(dr["mawbno"]),
                        referenceno = Convert.ToString(dr["referenceno"]),
                        selectedQtyForDO = Convert.ToInt32(dr["selectedQtyForDO"]),
                        selectedWeightForDO = Convert.ToDecimal(dr["selectedWeightForDO"]),
                        finnessid = Convert.ToString(dr["finnessid"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listdo;
        }
        public DataSet getVaultTransferPackingListData(string from_shipmentid, string to_shipmentid, string AddEdit, DataTable RT)
        {
            try
            {
                SqlParameter[] param = {
                    new SqlParameter("@from_shipment_Guid", from_shipmentid),
                    new SqlParameter("@to_shipmentid_guid", to_shipmentid),
                    new SqlParameter("@udt_VaultTransferReleaseOrder_ReleaseTransfer", RT),
                    new SqlParameter("@AddEdit", AddEdit)
            };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetPackingList_AddEdit_ReleaseTransfer", param);

            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }
        public Dictionary<string, string> InsetRTPackingListData(DataTable RTDataTable, int UserId, Guid RTshipment_Guid)
        {

            var result = new Dictionary<string, string>();
            int username = Convert.ToInt16(SessionParam.UserID);
            try

            {
                SqlParameter RTtable = new SqlParameter("@udt_InsertPackingList_ReleaseTransfer", RTDataTable);
                RTtable.SqlDbType = SqlDbType.Structured;
                RTtable.TypeName = "[dbo].[udt_InsertPackingList_ReleaseTransfer]";
                SqlParameter Shipmentid_Guid_to = new SqlParameter("@shipmentid_guid_to", RTshipment_Guid);
                SqlParameter AddedBy = new SqlParameter("@addedby", UserId);
                SqlParameter retStatus1 = new SqlParameter("@retStatus", SqlDbType.VarChar, 25);
                retStatus1.Direction = ParameterDirection.Output;
                SqlParameter retMessage1 = new SqlParameter("@retMessage", SqlDbType.VarChar, 1000);
                retMessage1.Direction = ParameterDirection.Output;

                SqlParameter[] param = { RTtable, Shipmentid_Guid_to, AddedBy,  retStatus1, retMessage1};
                result = _dbConn.GetExecuteScalarForEOD("usp_InsertPackingList_ReleaseTransfer", param);
            }

            catch (Exception)
            {
                throw;
            }
            return result;

        }
        public DataSet GetReleaseTransferDetailForEdit(string shipmentid_Guid, string parent_shipmentid_Guid)
        {
            SqlParameter param1 = new SqlParameter("@shipmentid_Guid", shipmentid_Guid);
            SqlParameter param2 = new SqlParameter("@parent_shipmentid_Guid", parent_shipmentid_Guid);
            SqlParameter[] param = { param1, param2 };
            var ds = _dbConn.GetStoreProcedureScalarResult("usp_GetOpenDetail_ReleaseTransfer", param);
            return ds;
        }
        /* AnithaByval - Release Transfer */
    }
}
