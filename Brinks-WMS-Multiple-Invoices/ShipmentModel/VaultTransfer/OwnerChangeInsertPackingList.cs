using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
   public class OwnerChangeInsertPackingList
    {
        
        public Guid From_packinglistid { get; set; }
        public Guid To_packinglistid { get; set; }
        public Guid From_shipmentid_Guid { get; set; }
        public Guid TO_shipmentid_Guid { get; set; }
        public Guid From_hawbid_Guid { get; set; }
        public Guid TO_hawbid_Guid { get; set; }


        public string barno { get; set; }
        public decimal weight { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public int statusid { get; set; }
        public string action { get; set; }
        public string dbStatus { get; set; }
    }
}
