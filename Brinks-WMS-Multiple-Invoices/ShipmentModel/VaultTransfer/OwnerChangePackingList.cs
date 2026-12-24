using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class OwnerChangePackingList
    {
        public string Barname { get; set; }
        public Guid From_packinglistid { get; set; }
        public Guid To_packinglistid { get; set; }
        public Guid From_shipmentid_Guid { get; set; }
        public Guid TO_shipmentid_Guid { get; set; }
        public Guid From_hawbid_Guid { get; set; }
        public Guid TO_hawbid_Guid { get; set; }

        //public Guid hawbid_Guid { get; set; }
        public string barno { get; set; }
        public decimal weight { get; set; }
        public Guid weight_UOM_Guid { get; set; }
        public string brand { get; set; }
        public string boxmark { get; set; }
        public string fineness { get; set; }
        public int statusid { get; set; }
        public string action { get; set; }
        public string dbStatus { get; set; }
        public string Code { get; set; }
        public Guid bar_type_Guid { get; set; }

        /// <summary>
        /// ///////Note when add new column then also remove it from controller of save packing list
        /// </summary>
        public string invoiceno { get; set; }
        public string CommodityName { get; set; }
        public Guid shipment_invoice_commodity_id { get; set; }
        public Guid shipment_invoice_id { get; set; }
    }
}
