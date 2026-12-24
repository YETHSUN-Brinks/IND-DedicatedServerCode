using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class OTInvoiceViewModel
    {
        public Guid InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string GrossWeight { get; set; }
        public string NetWeight { get; set; }
        public Guid shipmentId { get; set; }
        public string hawbid_Guid { get; set; }
        public string OT_guid { get; set; }
        public string InvoiceDate { get; set; }
        public Guid shipmentid_Guid { get; set; }
        public string AvailableQty { get; set; }
        public string AvailableWeight { get; set; }
        public int OTQty { get; set; }
        [RegularExpression(@"^(0|-?\d{0,16}(\.\d{0,4})?)$", ErrorMessage = "Invalid Target Price; Maximum Four Decimal Points.")]
        public decimal OTWeight { get; set; }
        public string CommodityName { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
    }
}
