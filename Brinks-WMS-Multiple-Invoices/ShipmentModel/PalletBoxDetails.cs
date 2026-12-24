using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class PalletBoxDetails
    {
        public string rackNo { get; set; }
        public string BoxNo { get; set; }
        public string BoxStatus { get; set; }
        public int NoOfBars { get; set; }
        public int RemainingBars { get; set; }
        public decimal Weight { get; set; }
        public DateTime BoxAddedOn { get; set; }
    }
}
