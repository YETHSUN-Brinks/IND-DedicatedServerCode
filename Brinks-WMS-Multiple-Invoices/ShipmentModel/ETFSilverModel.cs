using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class ETFSilverModel
    {
        public string IsThisNewPallet { get; set; }
        public string Action { get; set; }
        public string isAllBarsAssignedToPallet { get; set; }
        public Guid PalletId { get; set; }
    }
}
