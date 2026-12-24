using ShipmentModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentDAL.Repository
{
    public class InventoryRepository
    {
        public DataSet ds;
        public DataTable dt;
        public SqlDataReader dr;
        public DataAccess _dbConn;

        public InventoryRepository(DataAccess _dbConn)
        {
            this._dbConn = _dbConn;
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetNewCommodityGroup()
        {
            List<ShipmentModel.ShipDetailModel.CommodityGroupView> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityGroupView>();
            try
            {
                SqlParameter[] param = { new SqlParameter() };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodityGroup");
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityGroupView
                    {
                        guid = (System.Guid)(dr["guid"]),
                        name = Convert.ToString(dr["name"])
                    });
                }
            }
            catch (Exception ex)
            {

            }
            return listcommodity;
        }

        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            // string Guid = "CC80278D-DD37-4372-8BF5-0D0B2CDF90E7";
            List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> listcommodity = new List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel>();
            try
            {

                SqlParameter[] param = { new SqlParameter("@commoditygroup_Guid", commoditygroup_Guid) };
                ds = _dbConn.GetStoreProcedureScalarResult("usp_GetCommodity", param);
                dt = ds.Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    listcommodity.Add(new ShipmentModel.ShipDetailModel.CommodityTypeViewModel
                    {
                        guid = (System.Guid)(dr["guid"]),
                        description = Convert.ToString(dr["description"])
                    });
                }
            }
            catch (Exception ex)
            {

            }

            return listcommodity;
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

        public List<ShipmentModel.Inventry> GetInventorySearchData(InventorySearch obj)
        {
            List<Inventry> lstReleaseManagement = new List<Inventry>();

            SqlParameter[] param = {
                new SqlParameter("@mawbno", obj.Mawbno),
                new SqlParameter("@branchid", obj.Branchid),
                new SqlParameter("@shipper_guid", obj.ShipperGuid),
                new SqlParameter("@consignee_Guid", obj.ConsigneeGuid),
                new SqlParameter("@deliveryto_guid", obj.DeliveryToGuid),
                new SqlParameter("@commodityGroup_Guid", obj.CommoditygrpId),
                new SqlParameter("@commodityType_Guid", obj.CommodityTypegrpId),
                new SqlParameter("@isShowZeroOnHand", obj.ZeroHand),
                new SqlParameter("@fromdate", obj.TransactionFromDate),
                new SqlParameter("@todate", obj.TransactionToDate)

                //new SqlParameter("@ownershipchange_status_id", obj.OwnsershipTransferStatusId)
            };
            ds = _dbConn.GetStoreProcedureResult_Dataset("usp_GetInventorySearchData", param);

            dt = ds.Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                lstReleaseManagement.Add(new Inventry
                {
                    shipmentid = (System.Guid)(dr["shipmentid"]),
                    hawbid = (System.Guid)(dr["hawbid"]),                   
                    mawbno = Convert.ToString(dr["mawbno"]),
                    executiondate = Convert.ToString(dr["executiondate"]),
                    ShipperName = Convert.ToString(dr["ShipperName"]),
                    ConsigneeName = Convert.ToString(dr["ConsigneeName"]),
                    branchname = Convert.ToString(dr["branchname"]),
                    commodity = Convert.ToString(dr["commodity"]),
                    commoditytype = Convert.ToString(dr["commoditytype"]),
                    qty = dr["qty"] != DBNull.Value ? Convert.ToDecimal(dr["qty"]) : 0,
                    NetWeight = Convert.ToString(dr["NetWeight"]),
                    GrossWeight = Convert.ToString(dr["GrossWeight"]),
                    Reserve_Qty = dr["Reserve_Qty"] != DBNull.Value ? Convert.ToDecimal(dr["Reserve_Qty"]) : 0,
                    Reserve_Weight = Convert.ToString(dr["Reserve_Weight"]),
                    InHand_Qty = dr["InHand_Qty"] != DBNull.Value ? Convert.ToDecimal(dr["InHand_Qty"]) : 0,                   
                    InHand_Weight = Convert.ToString(dr["InHand_Weight"])

                });
            }
            return lstReleaseManagement;
        }


        public List<ShipmentModel.Inventry> GetEODSearchData(EODSearch obj)
        {
            List<Inventry> lstReleaseManagement1 = new List<Inventry>();

            SqlParameter[] param = {
                new SqlParameter("@eoddate", obj.eoddate),
                new SqlParameter("@branchids", obj.branchids),
            
                //new SqlParameter("@ownershipchange_status_id", obj.OwnsershipTransferStatusId)
            };
            ds = _dbConn.GetStoreProcedureResult_Dataset("usp_getEODData_EOD", param);

            dt = ds.Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                lstReleaseManagement1.Add(new Inventry
                {

                    headerid = Convert.ToString(dr["headerid"]),
                    BranchName = Convert.ToString(dr["branchname"]),
                    EOD_Date = Convert.ToString(dr["eoddate"]),
                    EodGenerated_on = Convert.ToString(dr["generatedon"]),
                    EodGenerated_By = Convert.ToString(dr["generatedby"]),


                });
            }
            return lstReleaseManagement1;
        }
    }
}
