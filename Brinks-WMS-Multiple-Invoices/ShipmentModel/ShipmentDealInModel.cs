using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ShipmentDealInModel
    {
        public Guid DealId { get; set; }
        public DateTime DealDate { get; set; }
        public string RefNo { get; set; }
        public int DealQty { get; set; }
        public decimal DealWeight { get; set; }
        public int RemainingQty { get; set; }
        public decimal RemainingWeight { get; set; }
        // public List<ListEtf> etfList { get; set; }
        public int isInternalVaultIn { get; set; }
    }
}
