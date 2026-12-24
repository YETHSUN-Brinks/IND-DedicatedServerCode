using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
   public class ReleaseOrderPackingList
    {
        public Guid ROPackingList_Guid { get; set; }
        public Guid ReleaseOrder_Guid { get; set; }
        public Guid packinglistid_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public decimal weight { get; set; }
        public int statusid { get; set; }
        public Guid bar_type_Guid { get; set; }
       

        public Guid shipment_invoice_commodity_id { get; set; }
        public Guid shipment_invoice_id { get; set; }
    }
}
