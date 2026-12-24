using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
   public class ReleaseManagementSearch
    {        
        public Guid ConsigneeGuid { get; set; }
        public Guid ShipperGuid { get; set; }
        public string Branchid { get; set; }
        public string Mawbno { get; set; }
        public int ShipmentStatusId { get; set; }
        public int ReleaseOrderStatusId { get; set; }
        public int DeliveryOrderStatusId { get; set; }
        public int DeliveryOutStatusId { get; set; }
        public int VaultTransferStatusId { get; set; }
        public int OwnsershipTransferStatusId { get; set; }
        public string TransactionFromDate { get; set; }
        public string TransactionToDate { get; set; }
    }
}
