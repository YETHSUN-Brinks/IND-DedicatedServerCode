using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
   public class MultipleInvoiceVaultTransferViewModel
    {
        public Guid shipmentinvoiceid { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public Guid shipmentid { get; set; }
        public string InboundInvoice { get; set; }
        public string Invoice { get; set; }
        [DataType(DataType.Date)]
        [Required]
        public DateTime InvoiceDate { get; set; }
        [Required]
        public decimal InvoiceValue { get; set; }
        [Required]
        public Guid CommodityType { get; set; }
        [Required]
        public int quantity { get; set; }
        [Required]
        public decimal weight { get; set; }
        public string InvoiceValue_Unit { get; set; }
        public string CommodityWT_Unit { get; set; }

        public string action { get; set; }
        public string CommodityTypeDisplay { get; set; }
        public string InvoiceDateDisplay { get; set; }
        public Guid finnessid { get; set; }
        public string ROReferenceNo { get; set; }
    }
}
