using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class OwnerShipSearch
    {
        public int StatusId { get; set; }
        public Guid ConsigneeGuid { get; set; }
        public Guid ShipperGuid { get; set; }
        public string Branchid { get; set; }
        public string Mawbno { get; set; }
    }
}
