using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShipmentModel
{
    public class DomesticMultipleInvoiceviewmodel
    {
        public Guid shipmentinvoiceid { get; set; }
        public string commodityQtyType { get; set; }
        public string invoiceno { get; set; }
        [DataType(DataType.Date)]
        [Required]
        public DateTime invoicedate { get; set; }
        public string invoicedate1 { get; set; }
        public decimal invoicevalue { get; set; }
        public Guid commoditytypied { get; set; }
        public decimal netweight { get; set; }
        public int contentqty { get; set; }
        public int noofqty { get; set; }
        public string hsncode { get; set; }
        public Guid DeliveryCity { get; set; }
        public string DelCity { get; set; }
        public string Typeofdelivery { get; set; }
        public string modeoftransport_domestic { get; set; }
        public string vehicleno { get; set; }
        public Guid delivery_customer_guid { get; set; }
        public string delivery_customer_name { get; set; }
        public string delivery_Address { get; set; }
        public string delivery_customer_gstnno { get; set; }
        public string Delivery_Destination_VaultIn_Branchid { get; set; }
        public string Transitbranch { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public string action { get; set; }
    }
    public class ShipmentRichemontMultipleInvoiceviewmodel
    {
        public Guid shipmentinvoiceid { get; set; }
        public string commodityQtyType { get; set; }
        public string invoiceno { get; set; }

        [DataType(DataType.Date)]
        [Required]
        public DateTime invoicedate { get; set; }

        public string invoicedate1 { get; set; }
        public decimal invoicevalue { get; set; }
        public Guid commoditytypied { get; set; }
        public string commodity { get; set; }
        public decimal netweight { get; set; }
        public int contentqty { get; set; }
        public int noofqty { get; set; }
        public string hsncode { get; set; }
        public string Typeofdelivery { get; set; }
        public string modeoftransport_domestic { get; set; }
        public string vehicleno { get; set; }
        public string branchid { get; set; }

        public string DelCity { get; set; }
        public Guid DeliveryCity { get; set; }

        public Guid delivery_customer_guid { get; set; }
        public string delivery_customer_name { get; set; }
        public string customername { get; set; }
        public string delivery_Address { get; set; }
        public string delivery_customer_gstnno { get; set; }
        public string Delivery_Destination_VaultIn_Branchid { get; set; }
        public string Transitbranch { get; set; }
        public string Brand { get; set; }
        public string VaultInBranch { get; set; }
        public string DeliveryBranch { get; set; }
        public string DeliveryBranchId { get; set; }
        public string VaultInBranchId { get; set; }
        public string MergeBoxNo { get; set; }
        public Guid shipmentInvocecommodityid { get; set; }
        public string action { get; set; }
    }
}
