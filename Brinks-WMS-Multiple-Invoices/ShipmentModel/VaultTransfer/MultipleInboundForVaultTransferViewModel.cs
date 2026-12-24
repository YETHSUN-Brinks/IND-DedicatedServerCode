using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class MultipleInboundForVaultTransferViewModel
    {
        public Guid outbound_inbound_invoice_mapping_guid { get; set; }
        public Guid OutboundShipmentGuid { get; set; }
        public Guid ShipmentGuid { get; set; }

        public Guid commoditytypeid { get; set; }
        public Guid IOMapping { get; set; }
        public Guid finnessid_commodity { get; set; }


        public Guid ShipmentInvoiceGuid { get; set; }
        public string IBInvoiceNumber { get; set; }
        public string InvoiceNumber { get; set; }

        public Guid ShipmentInvoiceCommodityGuid { get; set; }

        public string CommodityName { get; set; }
        public int AvailableQuantity { get; set; }

        public decimal AvailableWeight { get; set; }

        public int NetQuantity { get; set; }

        public decimal NetWeight { get; set; }
        public Guid netweight_UOM_Guid { get; set; }

        public int SelectedQuantity { get; set; }

        [RegularExpression(@"^(0|-?\d{0,16}(\.\d{0,4})?)$", ErrorMessage = "Invalid Target Price; Maximum Four Decimal Points.")]
        public decimal SelectedWeight { get; set; }

        public string Action { get; set; }

        public Guid OutBoundInvoiceId { get; set; }
        public Guid OutBoundInvoiceCommodityId { get; set; }
        public string MawbNo { get; set; }
        public string Finness { get; set; }
    }
}
