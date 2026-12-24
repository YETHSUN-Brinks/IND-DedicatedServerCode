using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class RackModelcs
    {
        public Guid ETFShipmentID { get; set; }
        public Guid rackid { get; set; }
        public string binno { get; set; }
        public int noofpallet { get; set; }
        public int noofbars { get; set; }
        public decimal weight { get; set; }
        public string MF { get; set; }
        public string Custodian { get; set; }
    }

}
