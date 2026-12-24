using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class VaultTransferROData
    {
        public Guid RO_Guid { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public Guid transfer_Guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "REF #")]
        public string referenceno { get; set; }
        [Display(Name = "Net Qty")]
        public int releaseqty { get; set; }
        [Display(Name = "Net Wt")]
        public decimal releaseweight { get; set; }
        [Display(Name = "Available Qty")]
        public int available_qty { get; set; }
        [Display(Name = "Available Wt")]
        public decimal available_weight { get; set; }
        [Display(Name = "Transfer Qty")]
        public int transfer_qty { get; set; }
        [Display(Name = "Transfer Qty")]
        public decimal transfer_weight { get; set; }
    }
    public class VaultTransferShipData
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid transfer_Guid { get; set; }
        [Display(Name = "MAWB #")]
        public string mawbno { get; set; }
        [Display(Name = "Net Qty")]
        public int shipment_net_qty { get; set; }
        [Display(Name = "Net Wt")]
        public decimal shipment_net_weight { get; set; }
        [Display(Name = "Available Qty")]
        public int shipment_available_qty { get; set; }
        [Display(Name = "Available Wt")]
        public decimal shipment_available_weight { get; set; }
        [Display(Name = "Transfer Qty")]
        public int transfer_qty { get; set; }
        [Display(Name = "Transfer Qty")]
        public decimal transfer_weight { get; set; }
    }
}
