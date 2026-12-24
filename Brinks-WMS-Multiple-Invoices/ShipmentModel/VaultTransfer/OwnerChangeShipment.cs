using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class OwnerChangeShipment
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid parent_shipment_Guid { get; set; }
        public Guid original_Shipment_Guid { get; set; }
        public Guid shipper_customer_Guid { get; set; }
        public Guid consignee_customer_Guid { get; set; }
       
        public Guid hawbid_Guid { get; set; }
        public string mawbno { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public DateTime? executiondate { get; set; }
        public string Commodity { get; set; }
        [Display(Name = "Available Qty")]
        public int AvailableQty { get; set; }
        [Display(Name = "Available WT")]
        public decimal AvailableWeight { get; set; }
        [Display(Name = "Net Qty")]
        public int NetQty { get; set; }
        [Display(Name = "Net WT")]
        public decimal NetWeight { get; set; }
        public string branchname { get; set; }
        public string statusname { get; set; }
        public string statusid { get; set; }
        public int branchid { get; set; }
        public string hawbno { get; set; }
    }
}
