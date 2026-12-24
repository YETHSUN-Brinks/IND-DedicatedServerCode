using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel.VaultTransfer
{
    public class ShipmentForVaultTransfer
    {
        public Guid shipmentid_Guid { get; set; }
        public Guid hawbid_Guid { get; set; }
        public Guid branchname_guid { get; set; }
        public Guid ShipperGroupGuid { get; set; }
        public string mawbno { get; set; }
        public string OBInvoice { get; set; }
        public string ShipperName { get; set; }
        public string ConsigneeName { get; set; }
        public DateTime executiondate { get; set; }
        public string Commodity { get; set; }
        [Display(Name = "Available Qty")]
        public int AvailableQty { get; set; }
        [Display(Name = "Available WT")]
        public decimal AvailableWeight { get; set; }
        [Display(Name = "Net Qty")]
        public int NetQty { get; set; }
        [Display(Name = "Net WT")]
        public decimal NetWeight { get; set; }
        public string branchname { get; set; }
        public int branchid { get; set; }
        public string hawbno { get; set; }
        public string netweighttype { get; set; }
        public Guid netweight_UOM_Guid { get; set; }
        public string CommodityType { get; set; }
        public string brinksref_no { get; set; }
        public Guid shipper_customer_Guid { get; set; }
        public Guid shipmenttypeid { get; set; }
        public Guid pickup_customer_Guid { get; set; }
        public Guid pickup_site_Guid { get; set; }
        public Guid delivery_customer_guid { get; set; }
        public Guid delivery_site_Guid { get; set; }
        public Guid origin_site_Guid { get; set; }
        public Guid destination_site_Guid { get; set; }
        public Guid servicetype_Guid { get; set; }
        public Guid modeoftransportid { get; set; }
        public decimal other_expenses { get; set; }
        public Guid commoditygroup_Guid { get; set; }
        public Guid shipmentcontroller_Guid { get; set; }
        public Guid LiabilityCurrency_Guid { get; set; }
        public Guid InvoiceCurrency_Guid { get; set; }
        public Guid grossweight_UOM_Guid { get; set; }
        public DateTime StatusDate { get; set; }
        public string shipmentCode { get; set; }
    }
}
