using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
   public class VaultCommonData
    {
        public VaultTransferShipmentHeader header { get; set; }
        public List<VaultTransferPackingList> pckList { get; set; }
        public List<VaultTransferROData> rodata { get; set; }
        public List<Delivery.ReleaseOrderPackingList> pckList1 { get; set; }
    }
}
