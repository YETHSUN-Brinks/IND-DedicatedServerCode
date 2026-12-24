using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DealInGridData
    {
        public Guid DealInId { get; set; }
        public Guid ETFShipmentID { get; set; }
        public string MutualFund_Name { get; set; }
        public string branchname { get; set; }
        public string Commodity { get; set; }
        public string AuthorizePartyName { get; set; }
        public int qty { get; set; }
        public decimal weight { get; set; }
        public DateTime dealindate { get; set; }
        public string referencenumber { get; set; }
        public string statusname { get; set; }
        public string Custodian_Name { get; set; }
        public int isDeleteAllowed { get; set; }
        public int isCancelledAllowed { get; set; }
        public string isRejectAllowed { get; set; }
        public string isApproveAllowed { get; set; }
        public string Subcommodity { get; set; }
        public string PalletAssignedStatus { get; set; }
    }
}
