using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class UploadVaultTransferOrder
    {       
        public Guid Transfer_from_shipment_Guid { get; set; }       
        public Guid Transfer_from_hawb_Guid { get; set; }
        public Guid Transfer_to_shipment_Guid { get; set; }
        public Guid Transfer_to_hawb_Guid { get; set; }
        public Guid Transfer_From_Packinglistid_Guid { get; set; }
        public string barno { get; set; }
        public string boxmark { get; set; }
    }
}
