using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ETFSilverPalletAllocationBars
    {
        public Guid ETFpackinglistid { get; set; }
        public string BarNo { get; set; }
        public string palletno { get; set; }
        public Guid palletid { get; set; }
    }
}
