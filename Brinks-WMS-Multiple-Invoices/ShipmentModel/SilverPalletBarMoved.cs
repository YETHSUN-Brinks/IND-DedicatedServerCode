using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class SilverPalletBarMoved
    {
        public Guid ETFPackingListID { get; set; }
        public string barno { get; set; }
        public double weight { get; set; }
        public string brandname { get; set; }
        public string palletno
        { get; set; }
        public Guid palletid { get; set; }
    }
}
