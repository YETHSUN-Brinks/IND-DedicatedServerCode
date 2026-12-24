using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
   public class VaultTransferListModel
    {
        public string shipmentid { get; set; }
        public string hawbid { get; set; }
        public string vaulttransferid { get; set; }
        [Display(Name = "Shipper Name")]
        public string shippername { get; set; }
        [Display(Name = "MAWB#")]
        public string mawbno { get; set; }
        public string status { get; set; }
        public string TransferFromVault { get; set; }
        public string TransferToVault { get; set; }
        public int TransferQty { get; set; }
        public decimal TransferWeight{ get; set; }
        public DateTime TransferDate { get; set; }
        public int statusid { get; set; }
        [Display(Name = "Invoice No.")]
        public string invoiceno { get; set; }
        public Boolean isReleasedTransferedShipment { get; set; }
        public string parent_shipmentId { get; set; }
    }
}
