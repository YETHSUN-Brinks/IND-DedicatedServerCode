using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class OwnerShipCommonData
    {
        public OwnershipShipmentHeader header { get; set; }
        public List<OwnerChangePackingList> pckList { get; set; }
    }
}
