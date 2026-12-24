using ShipmentDAL;
using ShipmentDAL.Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentBAL
{
    public class InventoryDataInfo
    {
        public DataAccess _dbConn;
        public InventoryRepository _inventory;
        public InventoryDataInfo()
        {
            _dbConn = new DataAccess();
            _inventory = new InventoryRepository(_dbConn);
        }
        public List<ShipmentModel.ShipDetailModel.CommodityGroupView> GetCommodityGroup()
        {
            var result = _inventory.GetNewCommodityGroup();
            return result;
        }

        public List<ShipmentModel.ShipDetailModel.CommodityTypeViewModel> GetNewCommodityType(string commoditygroup_Guid)
        {
            var result = _inventory.GetNewCommodityType(commoditygroup_Guid);
            return result;
        }

        public List<ShipmentModel.VaultTransfer.TblBranch> GetBranch(string branchId)
        {
            var result = _inventory.GetBranch(branchId);
            return result;
        }

        public List<ShipmentModel.Inventry> GetInventorySearchData(ShipmentModel.InventorySearch obj)
        {
            var result = _inventory.GetInventorySearchData(obj);
            return result;
        }

        public List<ShipmentModel.Inventry> GetEODSearchData(ShipmentModel.EODSearch obj)
        {
            var result = _inventory.GetEODSearchData(obj);
            return result;
        }
    }
}
