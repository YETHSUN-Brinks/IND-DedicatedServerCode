using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class VaultTransferSearch
    {
        public int StatusId { get; set; }
        public Guid ConsigneeGuid { get; set; }
        public Guid ShipperGuid { get; set; }
        public string Branchid { get; set; }
        public string Mawbno { get; set; }
        public string VaultFromDate { get; set; }
        public string VaultToDate { get; set; }
    }
}
