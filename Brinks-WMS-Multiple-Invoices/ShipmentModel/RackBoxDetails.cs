using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class RackBoxDetails
    {
        public string rackNo { get; set; }
        public string RackStatus { get; set; }
        public int NoOfPallets { get; set; }
        public int NoOfBars { get; set; }
        public int RemainingPallet { get; set; }
        public decimal Weight { get; set; }
        public DateTime RackAddedOn { get; set; }
    }
}
