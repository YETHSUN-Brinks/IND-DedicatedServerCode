using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
   public class OwnershipShipmentHeader
    {
        public Guid parent_shipment_Guid { get; set; }
        public Guid original_shipment_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public int transfer_from_branchid { get; set; }
        public int transfer_to_branchid { get; set; }
        public Guid transfer_from_customerid { get; set; }
        public Guid transfer_to_customerid { get; set; }
        public Guid carrier_Guid { get; set; }
        public int transfer_qty { get; set; }
        public float transfer_weight { get; set; }
        public Guid transfer_weight_type_Guid { get; set; }
        public int vehicleid { get; set; }
        public DateTime transferdate { get; set; }
        public string selectedtransferdate { get; set; }
        public int statusid { get; set; }
        [DataType(DataType.MultilineText)]
        public string remarks { get; set; }
        public int createdby { get; set; }
        public string branchid { get; set; }
        public Guid OC_Guid { get; set; }
        public Guid ToHawb_Guid { get; set; }
        public Guid from_shipmentid_Guid { get; set; }
        public Guid from_Hawb_Guid { get; set; }
        public int IsApproved { get; set; }
        public List<OTInvoiceViewModel> invoiceList { get; set; }
    }
}
