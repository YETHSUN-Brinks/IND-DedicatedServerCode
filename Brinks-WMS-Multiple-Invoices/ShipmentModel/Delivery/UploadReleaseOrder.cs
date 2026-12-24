using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.Delivery
{
    public class UploadReleaseOrder
    {
        
        public Guid releaseOrder_Guid { get; set; }       
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid packinglistid_Guid { get; set; }
        public string barno { get; set; }
        public string boxmark { get; set; }
        public string invoicenumber { get; set; }
        public string commoditytype { get; set; }
    }
    public class UploadDeliveryOrder
    {

        public Guid DeleaseOrder_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid packinglistid_Guid { get; set; }
        public string barno { get; set; }
        public string boxmark { get; set; }
        public string invoicenumber { get; set; }
        public string commoditytype { get; set; }
        public string referenceno { get; set; }
        public string ROdate { get; set; }
        public Guid releaseorder_Guid { get; set; }
    }
}
