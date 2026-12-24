using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class PalletBoxModel
    {
        public Guid ETFShipmentID { get; set; }
        public Guid rackid { get; set; }
        public Guid palletid { get; set; }
        public string RackNo { get; set; }
        public string palletno { get; set; }
        public int noofbars { get; set; }
        public decimal weight { get; set; }
        public string MF { get; set; }
        public string Custodian { get; set; }
    }
}
