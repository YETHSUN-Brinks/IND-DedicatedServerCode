using ShipmentDAL;
using ShipmentDAL.Repository;
using System;
using System.Collections.Generic;
using ShipmentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShipmentModel.Finance;

namespace ShipmentBAL
{
    public class FinanceDataInfo
    {
        public DataAccess _dbConn;
        public FinanceRepository _Data;
        public FinanceDataInfo()
        {
            _dbConn = new DataAccess();
            _Data = new FinanceRepository(_dbConn);
        }
        #region REVENUE
        public List<RevenueDetails> GetRevenueDetails(Guid ShipmentGuid)
        {
            var result = _Data.GetRevenueDetails(ShipmentGuid);
            return result;
        }
        #endregion REVENUE


        #region BATCH
        public List<BatchDetails> GetBatchDetails(Guid BatchGuid)
        {
            var result = _Data.GetBatchDetails(BatchGuid);
            return result;
        }
        public List<BatchDetails> getGrdBatchEdit1_Read(string shipmentId)
        {
            var result = _Data.getGrdBatchEdit1_Read(shipmentId);
            return result;
        }
        public List<BatchDetails> getGrdBatchEdit2_Read(string shipmentId)
        {
            var result = _Data.getGrdBatchEdit2_Read(shipmentId);
            return result;
        }
        #endregion BATCH

        #region INVOICE
        public List<InvoiceDetails> GetInvoices()
        {
            var result = _Data.GetInvoices();
            return result;
        }
        public List<InvoiceDetails> GetInvoiceDetails()
        {
            var result = _Data.GetInvoiceDetails();
            return result;
        }
        #endregion INVOICE
        #region RULES
        public List<RuleDetails> getGrdRulesCreation_Read(string shipmentId)
        {
            var result = _Data.getGrdRulesCreation_Read(shipmentId);
            return result;
        }
        #endregion RULES
    }
}
