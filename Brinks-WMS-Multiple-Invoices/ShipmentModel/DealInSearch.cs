using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DealInSearch
    {
        public Guid custodianid { get; set; }
        public Guid mutualfunid { get; set; }
        public Guid authorizePartyID { get; set; }
        public Guid commodityID { get; set; }
        public int branchid { get; set; }
        public int statusid { get; set; }
        public string FromDate { get; set; }
        public string Todate { get; set; }
        public string Action { get; set; }
        public string assignePalletStatus { get; set; }
    }
}
