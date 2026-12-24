using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
  public class InvoiceUDT
    {
        public   Guid InvoiceId { get; set; }

       public string shipment_available_qty { get; set; }

       public  string shipment_available_weight { get; set; }

       public string ROQty { get; set; }

       public string ROWeight { get; set; }

        public Guid shipmentInvocecommodityid { get; set; }
    }



    public class InvoiceUDTForDO
    {
        
        public Guid InvoiceId { get; set; }
        public Guid shipmentid_Guid { get; set; }

        public string available_qty { get; set; }

        public string available_weight { get; set; }

        public string DOQty { get; set; }

        public string DOWeight { get; set; }

        public Guid shipmentInvocecommodityid { get; set; }
    }

    public class InvoiceUDTForOT
    {
        public Guid InvoiceId { get; set; }
        public string shipment_available_qty { get; set; }
        public string shipment_available_weight { get; set; }
        public int OTQty { get; set; }
        public decimal OTWeight { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
    }


}