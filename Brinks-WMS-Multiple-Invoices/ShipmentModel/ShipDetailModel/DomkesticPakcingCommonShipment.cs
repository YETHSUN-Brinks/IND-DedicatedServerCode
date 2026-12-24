using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.ShipDetailModel
{
    public class DomesticPakcingCommonShipment
    {
        public Guid packinglistid { get; set; }

        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        [Required]
        public string barno { get; set; }
        [Required]
        public decimal weight { get; set; }
        [Required]
        public string weight_Unit { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        [Required]
        public string brand { get; set; }
        public string containerno { get; set; }
        [Required]
        public string boxmark { get; set; }
        [Required]
        public string fineness { get; set; }
        public int statusid { get; set; }

        public string action { get; set; }
        public Guid bar_type_Guid { get; set; }
        public Guid shipment_invoice_commodity_id { get; set; }
        public Guid shipment_invoice_id { get; set; }
        public Guid shipment_commodity_id { get; set; }
        public decimal InKgs { get; set; }
        public decimal InOz { get; set; }
    }

}
