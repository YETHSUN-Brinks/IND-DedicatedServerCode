using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class MultipleShipmentForVaultTransferViewModel
    {

        public Guid outbound_inbound_invoice_mapping_guid { get; set; }
        public Guid OutboundShipmentGuid { get; set; }
        public Guid ShipmentGuid { get; set; }

        public Guid commoditytypeid { get; set; }
        public Guid IOMapping { get; set; }

        

        public Guid ShipmentInvoiceGuid { get; set; }
        public string InvoiceNumber { get; set; }

        public Guid ShipmentInvoiceCommodityGuid { get; set; }

        public string CommodityName { get; set; }
        public int AvailableQuantity { get; set; }
    
        public decimal AvailableWeight { get; set; }

        public int NetQuantity { get; set; }
        
        public decimal NetWeight { get; set; }
        
        public int SelectedQuantity { get; set; }

        public decimal SelectedWeight { get; set; }
     
        public string Action { get; set; }

        public Guid OutBoundInvoiceId { get; set; }
        public Guid OutBoundInvoiceCommodityId { get; set; }
        public string MawbNo { get; set; }
    }
}
