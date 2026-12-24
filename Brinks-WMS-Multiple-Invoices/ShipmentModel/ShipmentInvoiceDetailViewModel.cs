using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    
   public  class ShipmentInvoiceDetailViewModel
    {
     public Guid   shipmentinvoiceid { get; set; }
        public Guid  shipmentInvocecommodityid { get; set; }


        public Guid shipmentid { get; set; }
        public string IBInvoice { get; set; }
        public string Invoice { get; set; }

        public DateTime InvoiceDate { get; set; }


        public float InvoiceValue { get; set; }

        public Guid CommodityType { get; set; }

        public int quantity { get; set; }

        public decimal weight { get; set; }

        public Guid InvoiceValue_Unit { get; set; }

        public Guid CommodityWT_Unit { get; set; }

        public string action { get; set; }

        public string CommodityTypeDisplay { get; set; }

        public string InvoiceDateDisplay { get; set; }
      
             public Guid commoditytypeid { get; set; }
        public Guid finnessid { get; set; }
    }
}
