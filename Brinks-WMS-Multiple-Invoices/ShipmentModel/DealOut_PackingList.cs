using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DealOut_PackingList
    {
        public string ETFShipmentID { get; set; }
        public string rackid { get; set; }
        public string PalletId { get; set; }
        public string ETFPackingListID { get; set; }
        public string brandname { get; set; }
        public string mawbno { get; set; }
        public string invoiceno { get; set; }
        public string barno { get; set; }
        public string Rackno { get; set; }
        public string boxnumber { get; set; }

        public bool isProblematic { get; set; }
        public string Problem { get; set; }
        public string Message { get; set; }
        public decimal weight { get; set; }

    }
    public class DealOut_SilverPackingList
    {
        public string ETFShipmentID { get; set; }
        public string rackid { get; set; }
        public string PalletId { get; set; }
        public string ETFPackingListID { get; set; }
        public string brandname { get; set; }
        public string mawbno { get; set; }
        public string invoiceno { get; set; }
        public string barno { get; set; }
        public string Rackno { get; set; }
        public string boxnumber { get; set; }

        public bool isProblematic { get; set; }
        public string Problem { get; set; }
        public string Message { get; set; }
        public decimal weight { get; set; }

    }
}
